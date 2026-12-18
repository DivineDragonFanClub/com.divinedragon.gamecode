using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKEffector
	{
		public Transform bone;
		public Transform target;
		public float positionWeight;
		public float rotationWeight;
		public Vector3 position;
		public Quaternion rotation;
		public Vector3 positionOffset;
		public bool isEndEffector { get; private set; }

		public bool effectChildNodes;
		public float maintainRelativePositionWeight;
		public Transform[] childBones;
		public Transform planeBone1;
		public Transform planeBone2;
		public Transform planeBone3;
		public Quaternion planeRotationOffset;
		private float posW;
		private float rotW;
		private Vector3[] localPositions;
		private bool usePlaneNodes;
		private Quaternion animatedPlaneRotation;
		private Vector3 animatedPosition;
		private bool firstUpdate;
		private int chainIndex;
		private int nodeIndex;
		private int plane1ChainIndex;
		private int plane1NodeIndex;
		private int plane2ChainIndex;
		private int plane2NodeIndex;
		private int plane3ChainIndex;
		private int plane3NodeIndex;
		private int[] childChainIndexes;
		private int[] childNodeIndexes;
		public IKSolver.Node GetNode(IKSolverFullBody solver)
		{
			return solver.chain[chainIndex].nodes[nodeIndex];
		}

		public IKEffector()
		{
			position = Vector3.zero;
			rotation = Quaternion.identity;
			effectChildNodes = true;
			childBones = new Transform[0];
			planeRotationOffset = Quaternion.identity;
			localPositions = new Vector3[0];
			animatedPlaneRotation = Quaternion.identity;
			chainIndex = -1;
			nodeIndex = -1;
			plane3NodeIndex = -1;
			plane1NodeIndex = -1;
			plane2ChainIndex = -1;
			plane2NodeIndex = -1;
			plane3ChainIndex = -1;
			childChainIndexes = new int[0];
			childNodeIndexes = new int[0];
		}

		public bool IsValid(IKSolver solver, ref string message)
		{
			if (bone == null)
			{
				message = "IK Effector bone is null.";
				return false;
			}

			if (solver.GetPoint(bone) == null)
			{
				message = "IK Effector is referencing to a bone '" + bone.name + "' that does not excist in the Node Chain.";
				return false;
			}

			foreach (Transform childBone in childBones)
			{
				if (childBone == null)
				{
					message = "IK Effector contains a null reference.";
					return false;
				}
			}

			foreach (Transform childBone2 in childBones)
			{
				if (solver.GetPoint(childBone2) == null)
				{
					message = "IK Effector is referencing to a bone '" + childBone2.name + "' that does not excist in the Node Chain.";
					return false;
				}
			}

			if (planeBone1 != null && solver.GetPoint(planeBone1) == null)
			{
				message = "IK Effector is referencing to a bone '" + planeBone1.name + "' that does not excist in the Node Chain.";
				return false;
			}

			if (planeBone2 != null && solver.GetPoint(planeBone2) == null)
			{
				message = "IK Effector is referencing to a bone '" + planeBone2.name + "' that does not excist in the Node Chain.";
				return false;
			}

			if (planeBone3 != null && solver.GetPoint(planeBone3) == null)
			{
				message = "IK Effector is referencing to a bone '" + planeBone3.name + "' that does not excist in the Node Chain.";
				return false;
			}

			return true;
		}

		public void Initiate(IKSolverFullBody solver)
		{
			position = bone.position;
			rotation = bone.rotation;
			animatedPlaneRotation = Quaternion.identity;
			solver.GetChainAndNodeIndexes(bone, out chainIndex, out nodeIndex);
			childChainIndexes = new int[childBones.Length];
			childNodeIndexes = new int[childBones.Length];
			for (int i = 0; i < childBones.Length; i++)
			{
				solver.GetChainAndNodeIndexes(childBones[i], out childChainIndexes[i], out childNodeIndexes[i]);
			}

			localPositions = new Vector3[childBones.Length];
			usePlaneNodes = false;
			if (planeBone1 != null)
			{
				solver.GetChainAndNodeIndexes(planeBone1, out plane1ChainIndex, out plane1NodeIndex);
				if (planeBone2 != null)
				{
					solver.GetChainAndNodeIndexes(planeBone2, out plane2ChainIndex, out plane2NodeIndex);
					if (planeBone3 != null)
					{
						solver.GetChainAndNodeIndexes(planeBone3, out plane3ChainIndex, out plane3NodeIndex);
						usePlaneNodes = true;
					}
				}

				isEndEffector = true;
			}
			else
			{
				isEndEffector = false;
			}
		}

		public void ResetOffset(IKSolverFullBody solver)
		{
			IKSolver.Node node = solver.GetNode(chainIndex, nodeIndex);
			node.offset = Vector3.zero;
			for (int i = 0; i < childChainIndexes.Length; i++)
			{
				IKSolver.Node childNode = solver.GetNode(childChainIndexes[i], childNodeIndexes[i]);
				childNode.offset = Vector3.zero;
			}
		}

		public void SetToTarget()
		{
			if (!(target == null))
			{
				position = target.position;
				rotation = target.rotation;
			}
		}

		public void OnPreSolve(IKSolverFullBody solver)
		{
			positionWeight = Mathf.Clamp(positionWeight, 0f, 1f);
			rotationWeight = Mathf.Clamp(rotationWeight, 0f, 1f);
			maintainRelativePositionWeight = Mathf.Clamp(maintainRelativePositionWeight, 0f, 1f);
			posW = positionWeight * solver.IKPositionWeight;
			rotW = rotationWeight * solver.IKPositionWeight;
			solver.GetNode(chainIndex, nodeIndex).effectorPositionWeight = posW;
			solver.GetNode(chainIndex, nodeIndex).effectorRotationWeight = rotW;
			solver.GetNode(chainIndex, nodeIndex).solverRotation = rotation;
			if (float.IsInfinity(positionOffset.x) || float.IsInfinity(positionOffset.y) || float.IsInfinity(positionOffset.z))
			{
			}

			if (float.IsNaN(positionOffset.x) || float.IsNaN(positionOffset.y) || float.IsNaN(positionOffset.z))
			{
			}

			float sqrMagnitude = positionOffset.sqrMagnitude;
			if (float.IsInfinity(position.x) || float.IsInfinity(position.y) || float.IsInfinity(position.z))
			{
			}

			solver.GetNode(chainIndex, nodeIndex).offset += positionOffset * solver.IKPositionWeight;
			if (effectChildNodes && solver.iterations > 0)
			{
				for (int i = 0; i < childBones.Length; i++)
				{
					localPositions[i] = childBones[i].transform.position - bone.transform.position;
					solver.GetNode(childChainIndexes[i], childNodeIndexes[i]).offset += positionOffset * solver.IKPositionWeight;
				}
			}

			if (usePlaneNodes && maintainRelativePositionWeight > 0f)
			{
				Vector3 forward = planeBone2.position - planeBone1.position;
				Vector3 upwards = planeBone3.position - planeBone1.position;
				animatedPlaneRotation = Quaternion.LookRotation(forward, upwards);
			}

			firstUpdate = true;
		}

		public void OnPostWrite()
		{
			positionOffset = Vector3.zero;
		}

		private Quaternion GetPlaneRotation(IKSolverFullBody solver)
		{
			Vector3 solverPosition = solver.GetNode(plane1ChainIndex, plane1NodeIndex).solverPosition;
			Vector3 solverPosition2 = solver.GetNode(plane2ChainIndex, plane2NodeIndex).solverPosition;
			Vector3 solverPosition3 = solver.GetNode(plane3ChainIndex, plane3NodeIndex).solverPosition;
			Vector3 vector = solverPosition2 - solverPosition;
			if (vector == Vector3.zero)
			{
				Warning.Log("Make sure you are not placing 2 or more FBBIK effectors of the same chain to exactly the same position.", bone);
				return Quaternion.identity;
			}

			Vector3 upwards = solverPosition3 - solverPosition;
			return Quaternion.LookRotation(vector, upwards);
		}

		public void Update(IKSolverFullBody solver)
		{
			if (firstUpdate)
			{
				Vector3 bonePosition = bone.position;
				Vector3 nodeOffset = solver.GetNode(chainIndex, nodeIndex).offset;
				firstUpdate = false;
				animatedPosition.x = bonePosition.x + nodeOffset.x;
				animatedPosition.y = bonePosition.y + nodeOffset.y;
				animatedPosition.z = bonePosition.z + nodeOffset.z;
			}

			IKSolver.Node node = solver.GetNode(chainIndex, nodeIndex);
			Vector3 solverPosition = GetPosition(solver, out planeRotationOffset);
			float targetX = position.x;
			float targetY = position.y;
			float targetZ = position.z;
			float t = Mathf.Clamp01(posW);
			node.solverPosition.x = solverPosition.x + (targetX - solverPosition.x) * t;
			node.solverPosition.y = solverPosition.y + (targetY - solverPosition.y) * t;
			node.solverPosition.z = solverPosition.z + (targetZ - solverPosition.z) * t;
			if (effectChildNodes && childBones.Length > 0)
			{
				for (int i = 0; i < childBones.Length; i++)
				{
					IKSolver.Node childNode = solver.GetNode(childChainIndexes[i], childNodeIndexes[i]);
					Vector3 from = solver.GetNode(childChainIndexes[i], childNodeIndexes[i]).solverPosition;
					Vector3 nodePosition = solver.GetNode(chainIndex, nodeIndex).solverPosition;
					Vector3 localPosition = localPositions[i];
					float childT = Mathf.Clamp01(posW);
					childNode.solverPosition.x = from.x + (nodePosition.x + localPosition.x - from.x) * childT;
					childNode.solverPosition.y = from.y + (nodePosition.y + localPosition.y - from.y) * childT;
					childNode.solverPosition.z = from.z + (nodePosition.z + localPosition.z - from.z) * childT;
				}
			}
		}

		private Vector3 GetPosition(IKSolverFullBody solver, out Quaternion planeRotationOffset)
		{
			planeRotationOffset = Quaternion.identity;
			if (!isEndEffector)
			{
				return solver.GetNode(chainIndex, nodeIndex).solverPosition;
			}

			if (maintainRelativePositionWeight <= 0f)
			{
				return animatedPosition;
			}

			Vector3 position = bone.position;
			Vector3 position2 = planeBone1.position;
			planeRotationOffset = GetPlaneRotation(solver) * Quaternion.Inverse(animatedPlaneRotation);
			Vector3 solverPosition = solver.GetNode(plane1ChainIndex, plane1NodeIndex).solverPosition;
			Vector3 vector = position - position2;
			Vector3 vector2 = planeRotationOffset * vector;
			planeRotationOffset = Quaternion.Lerp(Quaternion.identity, planeRotationOffset, maintainRelativePositionWeight);
			Vector3 position3 = animatedPosition;
			IKSolver.Node node = solver.GetNode(chainIndex, nodeIndex);
			float weight = Mathf.Clamp01(maintainRelativePositionWeight);
			position3.x += (solverPosition.x + vector2.x + node.offset.x - position3.x) * weight;
			position3.y += (solverPosition.y + vector2.y + node.offset.y - position3.y) * weight;
			position3.z += (solverPosition.z + vector2.z + node.offset.z - position3.z) * weight;
			return position3;
		}
	}
}
