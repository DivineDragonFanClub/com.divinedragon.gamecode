using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKMappingLimb : IKMapping
	{

		public Transform parentBone;
		public Transform bone1;
		public Transform bone2;
		public Transform bone3;
		public float maintainRotationWeight;
		public float weight;
		[NonSerialized]
		public bool updatePlaneRotations;
		private BoneMap boneMapParent;
		private BoneMap boneMap1;
		private BoneMap boneMap2;
		private BoneMap boneMap3;
		public override bool IsValid(IKSolver solver, ref string message)
		{
			if (!BoneIsValid(bone1, solver, ref message))
			{
				return false;
			}

			if (!BoneIsValid(bone2, solver, ref message))
			{
				return false;
			}

			return BoneIsValid(bone3, solver, ref message);
		}

		public IKMappingLimb()
		{
			weight = 1f;
			updatePlaneRotations = true;
			boneMapParent = new BoneMap();
			boneMap1 = new BoneMap();
			boneMap2 = new BoneMap();
			boneMap3 = new BoneMap();
		}

		public void StoreDefaultLocalState()
		{
			if (parentBone != null)
			{
				boneMapParent.StoreDefaultLocalState();
			}

			boneMap1.StoreDefaultLocalState();
			boneMap2.StoreDefaultLocalState();
			boneMap3.StoreDefaultLocalState();
		}

		public void FixTransforms()
		{
			if (parentBone != null)
			{
				boneMapParent.FixTransform(false);
			}

			boneMap1.FixTransform(true);
			boneMap2.FixTransform(false);
			boneMap3.FixTransform(false);
		}

		public override void Initiate(IKSolverFullBody solver)
		{
			if (boneMapParent == null)
			{
				boneMapParent = new BoneMap();
			}

			if (boneMap1 == null)
			{
				boneMap1 = new BoneMap();
			}

			if (boneMap2 == null)
			{
				boneMap2 = new BoneMap();
			}

			if (boneMap3 == null)
			{
				boneMap3 = new BoneMap();
			}

			if (parentBone != null)
			{
				boneMapParent.Initiate(parentBone, solver);
			}

			boneMap1.Initiate(bone1, solver);
			boneMap2.Initiate(bone2, solver);
			boneMap3.Initiate(bone3, solver);
			boneMap1.SetPlane(solver, boneMap1.transform, boneMap2.transform, boneMap3.transform);
			boneMap2.SetPlane(solver, boneMap2.transform, boneMap3.transform, boneMap1.transform);
			if (parentBone != null)
			{
				boneMapParent.SetLocalSwingAxis(boneMap1);
			}
		}

		public void ReadPose()
		{
			boneMap1.UpdatePlane(updatePlaneRotations, true);
			boneMap2.UpdatePlane(updatePlaneRotations, false);
			weight = Mathf.Clamp(weight, 0f, 1f);
			boneMap3.MaintainRotation();
		}

		public void WritePose(IKSolverFullBody solver, bool fullBody)
		{
			if (!(weight > 0f))
			{
				return;
			}

			if (fullBody)
			{
				if (parentBone != null)
				{
					boneMapParent.Swing(solver.GetNode(boneMap1.chainIndex, boneMap1.nodeIndex).solverPosition, weight);
				}

				boneMap1.FixToNode(solver, weight);
			}

			boneMap1.RotateToPlane(solver, weight);
			boneMap2.RotateToPlane(solver, weight);
			boneMap3.RotateToMaintain(maintainRotationWeight * weight * solver.IKPositionWeight);
			boneMap3.RotateToEffector(solver, weight);
		}
	}
}
