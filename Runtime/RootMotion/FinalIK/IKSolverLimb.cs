using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverLimb : IKSolverTrigonometric
	{
		[Serializable]
		public enum BendModifier
		{
			Animation,
			Target,
			Parent,
			Arm,
			Goal
		}

		[Serializable]
		public struct AxisDirection
		{
			public Vector3 direction;
			public Vector3 axis;
			public float dot;
			public AxisDirection(Vector3 direction, Vector3 axis)
			{
				this.direction = direction.normalized;
				this.axis = axis.normalized;
				dot = 0f;
			}
		}

		public AvatarIKGoal goal;
		public BendModifier bendModifier;
		public float maintainRotationWeight;
		public float bendModifierWeight;
		public Transform bendGoal;
		private bool maintainBendFor1Frame;
		private bool maintainRotationFor1Frame;
		private Quaternion defaultRootRotation;
		private Quaternion parentDefaultRotation;
		private Quaternion bone3RotationBeforeSolve;
		private Quaternion maintainRotation;
		private Quaternion bone3DefaultRotation;
		private Vector3 _bendNormal;
		private Vector3 animationNormal;
		private AxisDirection[] axisDirectionsLeft;
		private AxisDirection[] axisDirectionsRight;
		private AxisDirection[] axisDirections
		{
			get
			{
				if (goal != AvatarIKGoal.LeftHand)
				{
					return axisDirectionsRight;
				}

				return axisDirectionsLeft;
			}
		}

		public void MaintainBend()
		{
			if (initiated)
			{
				animationNormal = bone1.GetBendNormalFromCurrentRotation();
				maintainBendFor1Frame = true;
			}
		}

		protected override void OnInitiateVirtual()
		{
			defaultRootRotation = root.rotation;
			if (bone1.transform.parent != null)
			{
				parentDefaultRotation = Quaternion.Inverse(defaultRootRotation) * bone1.transform.parent.rotation;
			}

			if (bone3.rotationLimit != null)
			{
				bone3.rotationLimit.Disable();
			}

			bone3DefaultRotation = bone3.transform.rotation;
			Vector3 normal = Vector3.Cross(bone2.transform.position - bone1.transform.position, bone3.transform.position - bone2.transform.position);
			if (normal != Vector3.zero)
			{
				bendNormal = normal;
			}

			animationNormal = bendNormal;
			StoreAxisDirections(ref axisDirectionsLeft);
			StoreAxisDirections(ref axisDirectionsRight);
		}

		protected override void OnUpdateVirtual()
		{
			float weight;
			if (IKPositionWeight > 0f)
			{
				bendModifierWeight = Mathf.Clamp(bendModifierWeight, 0f, 1f);
				maintainRotationWeight = Mathf.Clamp(maintainRotationWeight, 0f, 1f);
				_bendNormal = bendNormal;
				bendNormal = GetModifiedBendNormal();
				weight = maintainRotationWeight * IKPositionWeight;
			}
			else
			{
				weight = maintainRotationWeight * IKPositionWeight;
			}

			if (weight <= 0f)
			{
				return;
			}

			bone3RotationBeforeSolve = maintainRotationFor1Frame ? maintainRotation : bone3.transform.rotation;
			maintainRotationFor1Frame = false;
		}

		protected override void OnPostSolveVirtual()
		{
			if (IKPositionWeight > 0f)
			{
				bendNormal = _bendNormal;
			}

			if (IKPositionWeight * maintainRotationWeight > 0f)
			{
				Transform transform = bone3.transform;
				transform.rotation = Quaternion.Slerp(transform.rotation, bone3RotationBeforeSolve, maintainRotationWeight * IKPositionWeight);
			}
		}

		public IKSolverLimb()
		{
			bendModifierWeight = 1f;
			axisDirectionsLeft = new AxisDirection[4];
			axisDirectionsRight = new AxisDirection[4];
		}

		private void StoreAxisDirections(ref AxisDirection[] axisDirections)
		{
			axisDirections[0] = new AxisDirection(Vector3.zero, new Vector3(-1f, 0f, 0f));
			axisDirections[1] = new AxisDirection(new Vector3(0.5f, 0f, -0.2f), new Vector3(-0.5f, -1f, 1f));
			axisDirections[2] = new AxisDirection(new Vector3(-0.5f, -1f, -0.2f), new Vector3(0f, 0.5f, -1f));
			axisDirections[3] = new AxisDirection(new Vector3(-0.5f, -0.5f, 1f), new Vector3(-1f, -1f, -1f));
		}

		private Vector3 GetModifiedBendNormal()
		{
			float weight = bendModifierWeight;
			if (weight <= 0f)
			{
				return bendNormal;
			}

			switch (bendModifier)
			{
				case BendModifier.Animation:
					if (!maintainBendFor1Frame)
					{
						MaintainBend();
					}

					maintainBendFor1Frame = false;
					float lerp = Mathf.Clamp01(weight);
					return new Vector3(bendNormal.x + (animationNormal.x - bendNormal.x) * lerp, bendNormal.y + (animationNormal.y - bendNormal.y) * lerp, bendNormal.z + (animationNormal.z - bendNormal.z) * lerp);
				case BendModifier.Target:
				{
					Quaternion targetRotation = IKRotation * Quaternion.Inverse(bone3DefaultRotation);
					return Quaternion.Slerp(Quaternion.identity, targetRotation, weight) * bendNormal;
				}

				case BendModifier.Parent:
				{
					if (bone1.transform.parent == null)
					{
						break;
					}

					Quaternion parentRotation = bone1.transform.parent.rotation * Quaternion.Inverse(parentDefaultRotation);
					Quaternion identity = Quaternion.identity;
					Quaternion relativeRotation = parentRotation * Quaternion.Inverse(defaultRootRotation);
					return Quaternion.Slerp(identity, relativeRotation, weight) * bendNormal;
				}

				case BendModifier.Arm:
				{
					if (bone1.transform.parent == null)
					{
						break;
					}

					if (goal <= AvatarIKGoal.RightFoot)
					{
						Warning.Log("Trying to use the 'Arm' bend modifier on a leg.", root, true);
						break;
					}

					Vector3 direction = (IKPosition - bone1.transform.position).normalized;
					Quaternion parentRotation = bone1.transform.parent.rotation * Quaternion.Inverse(parentDefaultRotation);
					Vector3 localDirection = Quaternion.Inverse(parentRotation) * direction;
					float x = (goal == AvatarIKGoal.LeftHand) ? (0f - localDirection.x) : localDirection.x;
					for (int i = 1; i < axisDirections.Length; i++)
					{
						axisDirections[i].dot = Mathf.Clamp(x * axisDirections[i].direction.x + localDirection.y * axisDirections[i].direction.y + localDirection.z * axisDirections[i].direction.z, 0f, 1f);
						axisDirections[i].dot = Interp.Float(axisDirections[i].dot, InterpolationMode.InOutQuintic);
					}

					Vector3 armNormal = axisDirections[0].axis;
					for (int j = 1; j < axisDirections.Length; j++)
					{
						armNormal = Vector3.Slerp(armNormal, axisDirections[j].axis, axisDirections[j].dot);
					}

					if (goal == AvatarIKGoal.LeftHand)
					{
						armNormal.y = 0f - armNormal.y;
						armNormal.z = 0f - armNormal.z;
					}

					Quaternion armRotation = bone1.transform.parent.rotation * Quaternion.Inverse(parentDefaultRotation);
					Vector3 result = armRotation * armNormal;
					if (weight < 1f)
					{
						float t = Mathf.Clamp01(weight);
						result = new Vector3(bendNormal.x + (result.x - bendNormal.x) * t, bendNormal.y + (result.y - bendNormal.y) * t, bendNormal.z + (result.z - bendNormal.z) * t);
					}

					return result;
				}

				case BendModifier.Goal:
				{
					if (bendGoal == null)
					{
						Warning.Log("Trying to use the 'Goal' Bend Modifier, but the Bend Goal is unassigned.", root, true);
						break;
					}

					Vector3 cross = Vector3.Cross(bendGoal.position - bone1.transform.position, IKPosition - bone1.transform.position);
					if (cross == Vector3.zero)
					{
						break;
					}

					if (weight < 1f)
					{
						float t = Mathf.Clamp01(weight);
						cross = new Vector3(bendNormal.x + (cross.x - bendNormal.x) * t, bendNormal.y + (cross.y - bendNormal.y) * t, bendNormal.z + (cross.z - bendNormal.z) * t);
					}

					return cross;
				}
			}

			return bendNormal;
		}
	}
}
