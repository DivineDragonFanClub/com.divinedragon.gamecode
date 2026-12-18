using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverTrigonometric : IKSolver
	{
		[Serializable]
		public class TrigonometricBone : Bone
		{
			private Quaternion targetToLocalSpace;
			private Vector3 defaultLocalBendNormal;
			public void Initiate(Vector3 childPosition, Vector3 bendNormal)
			{
				Quaternion targetRotation = Quaternion.LookRotation(childPosition - transform.position, bendNormal);
				targetToLocalSpace = QuaTools.RotationToLocalSpace(transform.rotation, targetRotation);
				defaultLocalBendNormal = Quaternion.Inverse(transform.rotation) * bendNormal;
			}

			public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal)
			{
				return Quaternion.LookRotation(direction, bendNormal) * targetToLocalSpace;
			}

			public Vector3 GetBendNormalFromCurrentRotation()
			{
				return transform.rotation * defaultLocalBendNormal;
			}

			public TrigonometricBone()
			{
				axis = -Vector3.right;
				weight = 1f;
				solverRotation = Quaternion.identity;
			}
		}

		public Transform target;
		public float IKRotationWeight;
		public Quaternion IKRotation;
		public Vector3 bendNormal;
		public TrigonometricBone bone1;
		public TrigonometricBone bone2;
		public TrigonometricBone bone3;
		protected Vector3 weightIKPosition;
		protected bool directHierarchy;

		public void SetBendPlaneToCurrent()
		{
			if (initiated)
			{
				Vector3 normal = Vector3.Cross(bone2.transform.position - bone1.transform.position, bone3.transform.position - bone2.transform.position);
				if (normal != Vector3.zero)
				{
					bendNormal = normal;
				}
			}
		}

		public override Point[] GetPoints()
{return default;}
		public override Point GetPoint(Transform transform)
		{
			if (bone1.transform == transform)
			{
				return bone1;
			}

			if (bone2.transform == transform)
			{
				return bone2;
			}

			if (bone3.transform == transform)
			{
				return bone3;
			}

			return null;
		}

		public override void StoreDefaultLocalState()
		{
			bone1.StoreDefaultLocalState();
			bone2.StoreDefaultLocalState();
			bone3.defaultLocalPosition = bone3.transform.localPosition;
			bone3.defaultLocalRotation = bone3.transform.localRotation;
		}

		public override void FixTransforms()
		{
			if (initiated)
			{
				bone1.FixTransform();
				bone2.FixTransform();
				bone3.FixTransform();
			}
		}

		public override bool IsValid(ref string message)
		{
			if (bone1.transform == null || bone2.transform == null || bone3.transform == null)
			{
				message = "Please assign all Bones to the IK solver.";
				return false;
			}

			Transform duplicate = (Transform)Hierarchy.ContainsDuplicate(new Transform[3] { bone1.transform, bone2.transform, bone3.transform });
			if (duplicate != null)
			{
				message = duplicate.name + " is represented multiple times in the Bones.";
				return false;
			}

			if (bone1.transform.position == bone2.transform.position)
			{
				message = "first bone position is the same as second bone position.";
				return false;
			}

			if (bone2.transform.position == bone3.transform.position)
			{
				message = "second bone position is the same as third bone position.";
				return false;
			}

			return true;
		}

		protected override void OnInitiate()
		{
			if (bendNormal == Vector3.zero)
			{
				bendNormal = Vector3.right;
			}

			OnInitiateVirtual();
			IKPosition = bone3.transform.position;
			IKRotation = bone3.transform.rotation;
			bone1.Initiate(bone2.transform.position, bendNormal);
			bone2.Initiate(bone3.transform.position, bendNormal);
			SetBendPlaneToCurrent();
			directHierarchy = IsDirectHierarchy();
		}

		private bool IsDirectHierarchy()
		{
			if (bone3.transform.parent != bone2.transform)
			{
				return false;
			}

			if (bone2.transform.parent != bone1.transform)
			{
				return false;
			}

			return true;
		}

		protected override void OnUpdate()
		{
			IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
			IKRotationWeight = Mathf.Clamp(IKRotationWeight, 0f, 1f);
			if (target != null)
			{
				IKPosition = target.position;
				IKRotation = target.rotation;
			}

			OnUpdateVirtual();
			if (IKPositionWeight > 0f)
			{
				if (!directHierarchy)
				{
					bone1.Initiate(bone2.transform.position, bendNormal);
					bone2.Initiate(bone3.transform.position, bendNormal);
				}

				bone1.sqrMag = (bone2.transform.position - bone1.transform.position).sqrMagnitude;
				bone2.sqrMag = (bone3.transform.position - bone2.transform.position).sqrMagnitude;
				if (bendNormal == Vector3.zero && !Warning.logged)
				{
					Warning.Log("IKSolverTrigonometric Bend Normal is Vector3.zero.", root, true);
				}

				Vector3 position3 = bone3.transform.position;
				float t = Mathf.Clamp01(IKPositionWeight);
				weightIKPosition = new Vector3(position3.x + (IKPosition.x - position3.x) * t, position3.y + (IKPosition.y - position3.y) * t, position3.z + (IKPosition.z - position3.z) * t);
				Vector3 fromNormal = bone1.GetBendNormalFromCurrentRotation();
				t = Mathf.Clamp01(IKPositionWeight);
				Vector3 currentBendNormal = new Vector3(fromNormal.x + (bendNormal.x - fromNormal.x) * t, fromNormal.y + (bendNormal.y - fromNormal.y) * t, fromNormal.z + (bendNormal.z - fromNormal.z) * t);
				Vector3 position2 = bone2.transform.position;
				Vector3 position1 = bone1.transform.position;
				float fromX = position2.x - position1.x;
				float fromY = position2.y - position1.y;
				float fromZ = position2.z - position1.z;
				Vector3 toDirection = GetBendDirection(weightIKPosition, currentBendNormal);
				t = Mathf.Clamp01(IKPositionWeight);
				Vector3 bendDirection = new Vector3(fromX + (toDirection.x - fromX) * t, fromY + (toDirection.y - fromY) * t, fromZ + (toDirection.z - fromZ) * t);
				if (bendDirection == Vector3.zero)
				{
					bendDirection = bone2.transform.position - bone1.transform.position;
				}

				bone1.transform.rotation = bone1.GetRotation(bendDirection, currentBendNormal);
				bone2.transform.rotation = bone2.GetRotation(weightIKPosition - bone2.transform.position, bone2.GetBendNormalFromCurrentRotation());
			}

			if (IKRotationWeight > 0f)
			{
				bone3.transform.rotation = Quaternion.Slerp(bone3.transform.rotation, IKRotation, IKRotationWeight);
			}

			OnPostSolveVirtual();
		}

		protected virtual void OnInitiateVirtual()
		{
		}

		protected virtual void OnUpdateVirtual()
		{
		}

		protected virtual void OnPostSolveVirtual()
		{
		}

		protected Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal)
		{
			Vector3 direction = IKPosition - bone1.transform.position;
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}

			float sqrMagnitude = direction.sqrMagnitude;
			float magnitude = (float)Math.Sqrt(sqrMagnitude);
			float x = (sqrMagnitude + bone1.sqrMag - bone2.sqrMag) * 0.5f / magnitude;
			float y = (float)Math.Sqrt(Mathf.Clamp(bone1.sqrMag - x * x, 0f, float.PositiveInfinity));
			Vector3 bendDirection = Vector3.Cross(direction / magnitude, bendNormal);
			return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, y, x);
		}

		public IKSolverTrigonometric()
		{
			IKRotationWeight = 1f;
			IKRotation = Quaternion.identity;
			bendNormal = Vector3.right;
			bone1 = new TrigonometricBone();
			bone2 = new TrigonometricBone();
			bone3 = new TrigonometricBone();
			directHierarchy = true;
		}
	}
}
