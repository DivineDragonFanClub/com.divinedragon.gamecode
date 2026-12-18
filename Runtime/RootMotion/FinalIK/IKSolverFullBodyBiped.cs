using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverFullBodyBiped : IKSolverFullBody
	{
		public Transform rootNode;
		public float spineStiffness;
		public float pullBodyVertical;
		public float pullBodyHorizontal;
		public Vector3 pullBodyOffset { get; private set; }

		private Vector3 offset;

		public IKEffector leftFootEffector
		{
			get
			{
				return effectors[7];
			}
		}

		public IKEffector rightFootEffector
		{
			get
			{
				return effectors[8];
			}
		}

		public IKMappingLimb leftLegMapping
		{
			get
			{
				return limbMappings[2];
			}
		}

		public IKMappingLimb rightLegMapping
		{
			get
			{
				return limbMappings[3];
			}
		}

		public IKEffector GetEffector(FullBodyBipedEffector effector)
		{
			switch (effector)
			{
				case FullBodyBipedEffector.Body:
					return effectors[0];
				case FullBodyBipedEffector.LeftShoulder:
					return effectors[1];
				case FullBodyBipedEffector.RightShoulder:
					return effectors[2];
				case FullBodyBipedEffector.LeftThigh:
					return effectors[3];
				case FullBodyBipedEffector.RightThigh:
					return effectors[4];
				case FullBodyBipedEffector.LeftHand:
					return effectors[5];
				case FullBodyBipedEffector.RightHand:
					return effectors[6];
				case FullBodyBipedEffector.LeftFoot:
					return effectors[7];
				case FullBodyBipedEffector.RightFoot:
					return effectors[8];
				default:
					return null;
			}
		}

		public override bool IsValid(ref string message)
		{
			if (!base.IsValid(ref message))
			{
				return false;
			}

			if (rootNode == null)
			{
				message = "Root Node bone is null. FBBIK will not initiate.";
			}
			else if (chain.Length == 5 && chain[0].nodes.Length == 1 && chain[1].nodes.Length == 3 && chain[2].nodes.Length == 3 && chain[3].nodes.Length == 3 && chain[4].nodes.Length == 3 && effectors.Length == 9 && limbMappings.Length == 4)
			{
				return true;
			}
			else
			{
				message = "Invalid FBBIK setup. Please right-click on the component header and select 'Reinitiate'.";
			}

			return false;
		}

		protected override void ReadPose()
		{
			for (int i = 0; i < effectors.Length; i++)
			{
				effectors[i].SetToTarget();
			}

			PullBody();
			float s = Mathf.Clamp(1f - spineStiffness, 0f, 1f);
			chain[0].childConstraints[0].pushElasticity = s;
			chain[0].childConstraints[1].pushElasticity = s;
			for (int i = 0; i < chain.Length; i++)
			{
				IKConstraintBend bendConstraint = chain[i].bendConstraint;
				if (bendConstraint.initiated)
				{
					bendConstraint.LimitBend(IKPositionWeight, GetEffector(chain[i].nodes[2].transform).positionWeight);
				}
			}

			for (int i = 0; i < effectors.Length; i++)
			{
				effectors[i].ResetOffset(this);
			}

			for (int i = 0; i < effectors.Length; i++)
			{
				effectors[i].OnPreSolve(this);
			}

			for (int i = 0; i < chain.Length; i++)
			{
				chain[i].ReadPose(this, iterations > 0);
			}

			if (iterations > 0)
			{
				spineMapping.ReadPose();
				for (int i = 0; i < boneMappings.Length; i++)
				{
					boneMappings[i].ReadPose();
				}
			}

			for (int i = 0; i < limbMappings.Length; i++)
			{
				limbMappings[i].ReadPose();
			}
		}

		private void PullBody()
		{
			if (iterations > 0 && (pullBodyVertical != 0f || pullBodyHorizontal != 0f))
			{
				Vector3 bodyOffset = GetBodyOffset();
				Vector3 up = root.up;
				Vector3 verticalOffset = V3Tools.ExtractVertical(bodyOffset, up, pullBodyVertical);
				Vector3 horizontalOffset = V3Tools.ExtractHorizontal(bodyOffset, root.up, pullBodyHorizontal);
				Vector3 offsetSum = verticalOffset + horizontalOffset;
				pullBodyOffset = offsetSum;
				effectors[0].positionOffset += offsetSum;
			}
		}

		private Vector3 GetBodyOffset()
		{
			Vector3 result = Vector3.zero;
			IKEffector effector = effectors[5];
			FBIKChain arm = chain[1];
			Vector3 pull = GetHandBodyPull(effector, arm, Vector3.zero);
			float weight = UnityEngine.Mathf.Clamp(effectors[5].positionWeight, 0f, 1f);
			result += pull * weight;
			pull = GetHandBodyPull(effectors[6], chain[2], result);
			weight = UnityEngine.Mathf.Clamp(effectors[6].positionWeight, 0f, 1f);
			return result + pull * weight;
		}

		private Vector3 GetHandBodyPull(IKEffector effector, FBIKChain arm, Vector3 offset)
		{
			Vector3 firstBonePosition = arm.nodes[0].transform.position;
			Vector3 vector = effector.position - (offset + firstBonePosition);
			float length = arm.nodes[0].length + arm.nodes[1].length;
			float magnitude = vector.magnitude;
			if (length <= magnitude)
			{
				float excess = magnitude - length;
				return new Vector3(excess * (vector.x / magnitude), excess * (vector.y / magnitude), excess * (vector.z / magnitude));
			}

			return Vector3.zero;
		}

		protected override void ApplyBendConstraints()
		{
			if (iterations > 0)
			{
				chain[1].bendConstraint.rotationOffset = effectors[5].planeRotationOffset;
				chain[2].bendConstraint.rotationOffset = effectors[6].planeRotationOffset;
				chain[3].bendConstraint.rotationOffset = effectors[7].planeRotationOffset;
				chain[4].bendConstraint.rotationOffset = effectors[8].planeRotationOffset;
			}
			else
			{
				offset = Vector3.Lerp(effectors[0].positionOffset, effectors[0].position - (effectors[0].bone.position + effectors[0].positionOffset), effectors[0].positionWeight);
				for (int i = 0; i < 5; i++)
				{
					effectors[i].GetNode(this).solverPosition += offset;
				}
			}

			chain[0].SolveTrigonometric(this, true);
		}

		protected override void WritePose()
		{
			if (iterations == 0)
			{
				spineMapping.spineBones[0].position += offset;
			}

			base.WritePose();
		}

		public IKSolverFullBodyBiped()
		{
			spineStiffness = 0.5f;
			pullBodyVertical = 0.5f;
		}
	}
}
