using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverAim : IKSolverHeuristic
	{
		public Transform transform;
		public Vector3 axis;
		public Vector3 poleAxis;
		public Vector3 polePosition;
		public float poleWeight;
		public Transform poleTarget;
		public float clampWeight;
		public int clampSmoothing;
		public IterationDelegate OnPreIteration;
		private float step;
		private Vector3 clampedIKPosition;
		private RotationLimit transformLimit;
		private Transform lastTransform;
		public Vector3 transformAxis
		{
			get
			{
				return transform.rotation * axis;
			}
		}

		public Vector3 transformPoleAxis
		{
			get
			{
				return transform.rotation * poleAxis;
			}
		}

		protected override int minBones
		{
			get
			{
				return 1;
			}
		}

		protected override Vector3 localDirection
		{
			get
			{
				return bones[0].transform.InverseTransformDirection(bones[bones.Length - 1].transform.forward);
			}
		}

		public float GetAngle()
		{
			return Vector3.Angle(transformAxis, IKPosition - transform.position);
		}

		protected override void OnInitiate()
		{
			if ((firstInitiation || !Application.isPlaying) && transform != null)
			{
				Vector3 position = transform.position;
				Vector3 vector = transform.rotation * axis;
				IKPosition.x = position.x + vector.x * 3f;
				IKPosition.y = position.y + vector.y * 3f;
				IKPosition.z = position.z + vector.z * 3f;
				position = transform.position;
				vector = transform.rotation * poleAxis;
				polePosition = new Vector3(position.x + vector.x * 3f, position.y + vector.y * 3f, position.z + vector.z * 3f);
			}

			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i].rotationLimit != null)
				{
					bones[i].rotationLimit.Disable();
				}
			}

			step = 1f / (float)bones.Length;
			if (Application.isPlaying)
			{
				axis = axis.normalized;
			}
		}

		protected override void OnUpdate()
		{
			if (axis == Vector3.zero)
			{
				Warning.Log("IKSolverAim axis is Vector3.zero.", root, true);
				return;
			}

			if (poleAxis == Vector3.zero && poleWeight > 0f)
			{
				Warning.Log("IKSolverAim poleAxis is Vector3.zero.", root, true);
				return;
			}

			if (target != null)
			{
				IKPosition = target.position;
			}

			if (poleTarget != null)
			{
				polePosition = poleTarget.position;
			}

			if (XY)
			{
				IKPosition.z = bones[0].transform.position.z;
			}

			if (IKPositionWeight <= 0f)
			{
				return;
			}

			IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
			if (transform != lastTransform)
			{
				transformLimit = transform.GetComponent<RotationLimit>();
				if (transformLimit != null)
				{
					transformLimit.enabled = false;
				}

				lastTransform = transform;
			}

			if (transformLimit != null)
			{
				transformLimit.Apply();
			}

			if (transform == null)
			{
				Warning.Log("Aim Transform unassigned in Aim IK solver. Please Assign a Transform (lineal descendant to the last bone in the spine) that you want to be aimed at IKPosition", root, true);
				return;
			}

			clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
			clampedIKPosition = GetClampedIKPosition();
			Vector3 vector = clampedIKPosition - transform.position;
			vector = Vector3.Slerp(transformAxis * vector.magnitude, vector, IKPositionWeight);
			clampedIKPosition = transform.position + vector;
			for (int i = 0; i < maxIterations; i++)
			{
				if (i != 0 && tolerance > 0f && GetAngle() < tolerance)
				{
					break;
				}

				lastLocalDirection = localDirection;
				if (OnPreIteration != null)
				{
					OnPreIteration(i);
				}

				Solve();
			}

			lastLocalDirection = localDirection;
		}

		private void Solve()
		{
			for (int i = 0; i < bones.Length - 1; i++)
			{
				RotateToTarget(clampedIKPosition, bones[i], step * (float)(i + 1) * IKPositionWeight * bones[i].weight);
			}

			RotateToTarget(clampedIKPosition, bones[bones.Length - 1], IKPositionWeight * bones[bones.Length - 1].weight);
		}

		private Vector3 GetClampedIKPosition()
		{
			if (clampWeight <= 0f)
			{
				return IKPosition;
			}

			if (clampWeight >= 1f)
			{
				return transform.position + transformAxis * (IKPosition - transform.position).magnitude;
			}

			float num = Vector3.Angle(transformAxis, IKPosition - transform.position) / -180f + 1f;
			float num2 = ((clampWeight > 0f) ? Mathf.Clamp(1f - (clampWeight - num) / (1f - num), 0f, 1f) : 1f);
			float num3 = ((clampWeight > 0f) ? Mathf.Clamp(num / clampWeight, 0f, 1f) : 1f);
			for (int i = 0; i < clampSmoothing; i++)
			{
				num3 = Mathf.Sin(num3 * 3.1415927f * 0.5f);
			}

			return transform.position + Vector3.Slerp(transformAxis * 10f, IKPosition - transform.position, num2 * num3);
		}

		private void RotateToTarget(Vector3 targetPosition, Bone bone, float weight)
		{
			if (XY)
			{
				if (weight >= 0f)
				{
					Vector3 vector = transformAxis;
					Vector3 vector2 = targetPosition - transform.position;
					float current = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
					float target = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
					bone.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, target), Vector3.back) * bone.transform.rotation;
				}
			}
			else
			{
				if (weight >= 0f)
				{
					Quaternion quaternion = Quaternion.FromToRotation(transformAxis, targetPosition - transform.position);
					if (weight < 1f)
					{
						quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, weight);
					}

					bone.transform.rotation = quaternion * bone.transform.rotation;
				}

				if (poleWeight > 0f)
				{
					Vector3 normal = polePosition - transform.position;
					Vector3 tangent = transformAxis;
					Vector3.OrthoNormalize(ref tangent, ref normal);
					Quaternion quaternion2 = Quaternion.FromToRotation(transformPoleAxis, normal);
					bone.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion2, poleWeight * weight) * bone.transform.rotation;
				}
			}

			if (useRotationLimits && bone.rotationLimit != null)
			{
				bone.rotationLimit.Apply();
			}
		}

		public IKSolverAim()
		{
			axis = Vector3.forward;
			poleAxis = Vector3.up;
			clampWeight = 0.1f;
			clampSmoothing = 2;
			maxIterations = 4;
			useRotationLimits = true;
			bones = new Bone[0];
			IKPositionWeight = 1f;
			firstInitiation = true;
		}
	}
}
