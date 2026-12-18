using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKConstraintBend
	{
		public Transform bone1;
		public Transform bone2;
		public Transform bone3;
		public Transform bendGoal;
		public Vector3 direction;
		public Quaternion rotationOffset;
		public float weight;
		public Vector3 defaultLocalDirection;
		public Vector3 defaultChildDirection;
		[NonSerialized]
		public float clampF;
		private int chainIndex1;
		private int nodeIndex1;
		private int chainIndex2;
		private int nodeIndex2;
		private int chainIndex3;
		private int nodeIndex3;
		public bool initiated { get; private set; }

		private bool limbOrientationsSet;

		public IKConstraintBend()
		{
			direction = Vector3.right;
			clampF = 0.505f;
		}

		public void SetBones(Transform bone1, Transform bone2, Transform bone3)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
		}

		public void Initiate(IKSolverFullBody solver)
		{
			solver.GetChainAndNodeIndexes(bone1, out chainIndex1, out nodeIndex1);
			solver.GetChainAndNodeIndexes(bone2, out chainIndex2, out nodeIndex2);
			solver.GetChainAndNodeIndexes(bone3, out chainIndex3, out nodeIndex3);
			Vector3 tangent = bone2.position - bone1.position;
			Vector3 normal = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			normal = solver.GetNode(chainIndex2, nodeIndex2).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			direction = tangent;
			if (!limbOrientationsSet)
			{
				defaultLocalDirection = Quaternion.Inverse(bone1.rotation) * direction;
				Vector3 childDirection = bone3.position - bone1.position;
				Vector3 cross = Vector3.Cross(childDirection.normalized, direction);
				defaultChildDirection = Quaternion.Inverse(bone3.rotation) * cross;
			}

			initiated = true;
		}

		public void LimitBend(float solverWeight, float positionWeight)
		{
			if (!initiated)
			{
				return;
			}

			Vector3 normalDirection = bone1.rotation * -defaultLocalDirection;
			Vector3 childDirection = bone3.position - bone2.position;
			bool changed = false;
			Vector3 clamped = V3Tools.ClampDirection(childDirection, normalDirection, clampF * solverWeight, 0, out changed);
			Quaternion rotation = bone3.rotation;
			if (changed)
			{
				bone2.rotation = Quaternion.FromToRotation(childDirection, clamped) * bone2.rotation;
			}

			if (positionWeight > 0f)
			{
				Vector3 upper = bone2.position - bone1.position;
				Vector3 lower = bone3.position - bone2.position;
				Vector3.OrthoNormalize(ref upper, ref lower);
				Quaternion toNormal = Quaternion.FromToRotation(lower, normalDirection);
				bone2.rotation = Quaternion.Lerp(bone2.rotation, toNormal * bone2.rotation, solverWeight * positionWeight);
			}
			else if (!changed)
			{
				return;
			}

			bone3.rotation = rotation;
		}

		public Vector3 GetDir(IKSolverFullBody solver)
		{
			if (!initiated)
			{
				return Vector3.zero;
			}

			float num = weight * solver.IKPositionWeight;
			if (bendGoal != null)
			{
				Vector3 goalDirection = bendGoal.position - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				if (goalDirection != Vector3.zero)
				{
					direction = goalDirection;
				}
			}

			if (num >= 1f)
			{
				return direction.normalized;
			}

			Vector3 toDirection = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Quaternion rotation = Quaternion.FromToRotation(bone3.position - bone1.position, toDirection);
			Vector3 result = rotation * (bone2.position - bone1.position);
			// Ghidra fix: IKConstraintBend.GetDir @ 0x7102a77bb0: reads Node+0x5C (effectorRotationWeight), not effectorPositionWeight
			if (solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight > 0f)
			{
				Vector3 childDirection = solver.GetNode(chainIndex3, nodeIndex3).solverRotation * defaultChildDirection;
				Vector3 cross = -Vector3.Cross(toDirection, childDirection);
				result = Vector3.Lerp(result, cross, Mathf.Clamp01(solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight));
			}

			if (rotationOffset != Quaternion.identity)
			{
				Quaternion offset = Quaternion.FromToRotation(rotationOffset * toDirection, toDirection) * rotationOffset;
				result = offset * result;
			}

			if (num > 0f)
			{
				result = Vector3.Lerp(result, direction.normalized, Mathf.Clamp01(num));
			}

			return result;
		}
	}
}
