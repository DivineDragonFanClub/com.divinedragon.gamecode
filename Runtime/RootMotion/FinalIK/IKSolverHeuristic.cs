using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverHeuristic : IKSolver
	{
		public Transform target;
		public float tolerance;
		public int maxIterations;
		public bool useRotationLimits;
		public bool XY;
		public Bone[] bones;
		protected Vector3 lastLocalDirection;
		protected float chainLength;
		protected virtual int minBones
		{
			get
			{
				return 2;
			}
		}

		protected virtual bool boneLengthCanBeZero
		{
			get
			{
				return true;
			}
		}

		protected virtual bool allowCommonParent
		{
			get
			{
				return false;
			}
		}

		protected virtual Vector3 localDirection
		{
			get
			{
				return bones[0].transform.InverseTransformDirection(bones[bones.Length - 1].transform.position - bones[0].transform.position);
			}
		}

		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < bones.Length; i++)
			{
				bones[i].StoreDefaultLocalState();
			}
		}

		public override void FixTransforms()
		{
			if (!initiated)
			{
				return;
			}

			if (IKPositionWeight <= 0f)
			{
				return;
			}

			for (int i = 0; i < bones.Length; i++)
			{
				bones[i].FixTransform();
			}
		}

		public override bool IsValid(ref string message)
		{
			if (bones.Length == 0)
			{
				message = "IK chain has no Bones.";
				return false;
			}

			if (bones.Length < minBones)
			{
				message = "IK chain has less than " + minBones + " Bones.";
				return false;
			}

			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i].transform == null)
				{
					message = "One of the Bones is null.";
					return false;
				}
			}

			Transform transform = ContainsDuplicateBone(bones);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the Bones.";
				return false;
			}

			if (!allowCommonParent && !HierarchyIsValid(bones))
			{
				message = "Invalid bone hierarchy detected. IK requires for it's bones to be parented to each other in descending order.";
				return false;
			}

			if (!boneLengthCanBeZero)
			{
				for (int j = 0; j < bones.Length - 1; j++)
				{
					if ((bones[j].transform.position - bones[j + 1].transform.position).magnitude == 0f)
					{
						message = "Bone " + j + " length is zero.";
						return false;
					}
				}
			}

			return true;
		}

		public override Point[] GetPoints()
{return default;}
		public override Point GetPoint(Transform transform)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i].transform == transform)
				{
					return bones[i];
				}
			}

			return null;
		}

		protected override void OnInitiate()
		{
		}

		protected override void OnUpdate()
		{
		}

		public IKSolverHeuristic()
		{
			maxIterations = 4;
			useRotationLimits = true;
			bones = new Bone[0];
		}
	}
}
