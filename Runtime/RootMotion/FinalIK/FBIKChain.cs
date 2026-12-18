using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class FBIKChain
	{
		[Serializable]
		public class ChildConstraint
		{
			public float pushElasticity;
			public float pullElasticity;
			[SerializeField]
			private Transform bone1;
			[SerializeField]
			private Transform bone2;
			public float nominalDistance { get; private set; }
			public bool isRigid { get; private set; }

			private float crossFade;
			private float inverseCrossFade;
			private int chain1Index;
			private int chain2Index;

			public void Initiate(IKSolverFullBody solver)
			{
				chain1Index = solver.GetChainIndex(bone1);
				chain2Index = solver.GetChainIndex(bone2);
				OnPreSolve(solver);
			}

			public void OnPreSolve(IKSolverFullBody solver)
			{
				nominalDistance = Vector3.Distance(solver.chain[chain1Index].nodes[0].transform.position, solver.chain[chain2Index].nodes[0].transform.position);
				float crossFade = 0.5f;
				if (pushElasticity <= 0f)
				{
					isRigid = pullElasticity <= 0f;
					if (pullElasticity <= 0f)
					{
						crossFade = 1f - ((solver.chain[chain1Index].pull - solver.chain[chain2Index].pull) * 0.5f + 0.5f);
					}
				}
				else
				{
					isRigid = false;
				}

				this.crossFade = crossFade;
				inverseCrossFade = 1f - crossFade;
			}

			public void Solve(IKSolverFullBody solver)
			{
				if (pushElasticity >= 1f && pullElasticity >= 1f)
				{
					return;
				}

				Vector3 offset = solver.chain[chain2Index].nodes[0].solverPosition - solver.chain[chain1Index].nodes[0].solverPosition;
				float distance = offset.magnitude;
				if (distance == 0f)
				{
					return;
				}

				float nominalDistance = this.nominalDistance;
				if (distance == nominalDistance)
				{
					return;
				}

				float force = 1f;
				if (!isRigid)
				{
					float elasticity = ((distance > nominalDistance) ? pullElasticity : pushElasticity);
					force = 1f - elasticity;
				}

				force *= 1f - nominalDistance / distance;
				Vector3 offset1 = offset * force * crossFade;
				Vector3 offset2 = offset * force * inverseCrossFade;
				solver.chain[chain1Index].nodes[0].solverPosition += offset1;
				solver.chain[chain2Index].nodes[0].solverPosition -= offset2;
			}
		}

		[Serializable]
		public enum Smoothing
		{
			None,
			Exponential,
			Cubic
		}

		public float pin;
		public float pull;
		public float push;
		public float pushParent;
		public float reach;
		public Smoothing reachSmoothing;
		public Smoothing pushSmoothing;
		public IKSolver.Node[] nodes;
		public int[] children;
		public ChildConstraint[] childConstraints;
		public IKConstraintBend bendConstraint;
		private float rootLength;
		private bool initiated;
		private float length;
		private float distance;
		private IKSolver.Point p;
		private float reachForce;
		private float pullParentSum;
		private float[] crossFades;
		private float sqrMag1;
		private float sqrMag2;
		private float sqrMagDif;
		private const float maxLimbLength = 0.99999f;
		public FBIKChain()
		{
			pull = 1f;
			reach = 0.1f;
			reachSmoothing = Smoothing.Exponential;
			pushSmoothing = Smoothing.Exponential;
			nodes = new IKSolver.Node[0];
			children = new int[0];
			childConstraints = new ChildConstraint[0];
			bendConstraint = new IKConstraintBend();
		}

		public int GetNodeIndex(Transform boneTransform)
		{
			for (int i = 0; i < nodes.Length; i++)
			{
				if (nodes[i].transform == boneTransform)
				{
					return i;
				}
			}

			return -1;
		}

		public bool IsValid(ref string message)
		{
			if (nodes.Length == 0)
			{
				message = "FBIK chain contains no nodes.";
				return false;
			}

			for (int i = 0; i < nodes.Length; i++)
			{
				if (nodes[i].transform == null)
				{
					message = "Node transform is null in FBIK chain.";
					return false;
				}
			}

			return true;
		}

		public void Initiate(IKSolverFullBody solver)
		{
			initiated = false;
			foreach (IKSolver.Node node in nodes)
			{
				node.solverPosition = node.transform.position;
			}

			CalculateBoneLengths(solver);
			foreach (ChildConstraint childConstraint in childConstraints)
			{
				childConstraint.Initiate(solver);
			}

			if (nodes.Length == 3)
			{
				bendConstraint.SetBones(nodes[0].transform, nodes[1].transform, nodes[2].transform);
				bendConstraint.Initiate(solver);
			}

			crossFades = new float[children.Length];
			initiated = true;
		}

		public void ReadPose(IKSolverFullBody solver, bool fullBody)
		{
			if (!initiated)
			{
				return;
			}

			for (int i = 0; i < nodes.Length; i++)
			{
				nodes[i].solverPosition = nodes[i].transform.position + nodes[i].offset;
			}

			CalculateBoneLengths(solver);
			if (!fullBody)
			{
				return;
			}

			for (int i = 0; i < childConstraints.Length; i++)
			{
				childConstraints[i].OnPreSolve(solver);
			}

			if (children.Length != 0)
			{
				// Ghidra fix: FBIKChain.ReadPose @ 0x7102d44bd0: reads Node+0x58 (effectorPositionWeight), not length
				float sum = nodes[nodes.Length - 1].effectorPositionWeight;
				for (int i = 0; i < children.Length; i++)
				{
					sum += solver.chain[children[i]].nodes[0].effectorPositionWeight * solver.chain[children[i]].pull;
				}

				sum = Mathf.Clamp(sum, 1f, float.PositiveInfinity);
				for (int i = 0; i < children.Length; i++)
				{
					// Ghidra fix: FBIKChain.ReadPose @ 0x7102d44bd0: crossFade uses Node+0x58 (effectorPositionWeight), not length
					crossFades[i] = (solver.chain[children[i]].nodes[0].effectorPositionWeight * solver.chain[children[i]].pull) / sum;
				}
			}

			pullParentSum = 0f;
			float pullSum = 0f;
			for (int i = 0; i < children.Length; i++)
			{
				pullSum += solver.chain[children[i]].pull;
				pullParentSum = pullSum;
			}

			pullSum = Mathf.Clamp(pullSum, 1f, float.PositiveInfinity);
			pullParentSum = pullSum;
			// Ghidra fix: FBIKChain.ReadPose @ 0x7102d44bd0: reachForce uses nodes[2]+0x58 (effectorPositionWeight), not length
			reachForce = ((nodes.Length == 3) ? (reach * Mathf.Clamp(nodes[2].effectorPositionWeight, 0f, 1f)) : 0f);
			if (push > 0f && nodes.Length > 1)
			{
				distance = Vector3.Distance(nodes[0].transform.position, nodes[nodes.Length - 1].transform.position);
			}
		}

		private void CalculateBoneLengths(IKSolverFullBody solver)
		{
			length = 0f;
			for (int i = 0; i < nodes.Length - 1; i++)
			{
				nodes[i].length = Vector3.Distance(nodes[i].transform.position, nodes[i + 1].transform.position);
				length += nodes[i].length;
				if (nodes[i].length == 0f)
				{
					Warning.Log("Bone " + nodes[i].transform.name + " - " + nodes[i + 1].transform.name + " length is zero, can not solve.", nodes[i].transform);
					return;
				}
			}

			for (int i = 0; i < children.Length; i++)
			{
				solver.chain[children[i]].rootLength = (solver.chain[children[i]].nodes[0].transform.position - nodes[nodes.Length - 1].transform.position).magnitude;
				if (solver.chain[children[i]].rootLength == 0f)
				{
					return;
				}
			}

			if (nodes.Length == 3)
			{
				sqrMag1 = nodes[0].length * nodes[0].length;
				sqrMag2 = nodes[1].length * nodes[1].length;
				sqrMagDif = sqrMag1 - sqrMag2;
			}
		}

		public void Reach(IKSolverFullBody solver)
		{
			if (!initiated)
			{
				return;
			}

			foreach (int child in children)
			{
				solver.chain[child].Reach(solver);
			}

			if (reachForce <= 0f)
			{
				return;
			}

			Vector3 dir = nodes[2].solverPosition - nodes[0].solverPosition;
			if (dir == Vector3.zero)
			{
				return;
			}

			float mag = dir.magnitude;
			float reachAmount = Mathf.Clamp(mag / length, 1f - reachForce, reachForce + 1f);
			reachAmount = Mathf.Clamp(reachAmount - 1f + reachForce, -1f, 1f);
			if (reachSmoothing == Smoothing.Cubic)
			{
				reachAmount = reachAmount * reachAmount * reachAmount;
			}
			else if (reachSmoothing == Smoothing.Exponential)
			{
				reachAmount = reachAmount * reachAmount;
			}

			reachAmount = Mathf.Clamp(reachAmount, 0f, mag);
			Vector3 move = dir / mag * length * reachAmount;
			// Ghidra fix: FBIKChain.Reach @ 0x7102d44f60: scales by 1 - nodes[0]+0x58 (effectorPositionWeight), not length
			nodes[0].solverPosition += move * (1f - nodes[0].effectorPositionWeight);
			nodes[2].solverPosition += move;
		}

		public Vector3 Push(IKSolverFullBody solver)
		{
			Vector3 sum = Vector3.zero;
			for (int i = 0; i < children.Length; i++)
			{
				Vector3 childPush = solver.chain[children[i]].Push(solver);
				float pushParent = solver.chain[children[i]].pushParent;
				sum += childPush * pushParent;
			}

			nodes[nodes.Length - 1].solverPosition += sum;
			if (nodes.Length > 1 && push > 0f)
			{
				Vector3 dir = nodes[2].solverPosition - nodes[0].solverPosition;
				float magnitude = dir.magnitude;
				if (magnitude != 0f)
				{
					magnitude = 1f - magnitude / distance;
					if (magnitude > 0f)
					{
						float smooth = magnitude;
						if (pushSmoothing == Smoothing.Exponential)
						{
							smooth = magnitude * magnitude;
						}

						float factor = magnitude * magnitude * magnitude;
						if (pushSmoothing != Smoothing.Cubic)
						{
							factor = smooth;
						}

						Vector3 pushVector = new Vector3(factor * -dir.x * push, factor * -dir.y * push, factor * -dir.z * push);
						nodes[0].solverPosition += pushVector;
						return pushVector;
					}
				}
			}

			return Vector3.zero;
		}

		public void SolveTrigonometric(IKSolverFullBody solver, bool calculateBendDirection = false)
		{
			if (!initiated)
			{
				return;
			}

			for (int i = 0; i < children.Length; i++)
			{
				solver.chain[children[i]].SolveTrigonometric(solver, calculateBendDirection);
			}

			if (nodes.Length != 3)
			{
				return;
			}

			Vector3 direction = nodes[2].solverPosition - nodes[0].solverPosition;
			float magnitude = direction.magnitude;
			if (magnitude == 0f)
			{
				return;
			}

			float directionMagnitude = Mathf.Clamp(magnitude, 0f, length * 0.99999f);
			Vector3 bendDirection = calculateBendDirection && bendConstraint.initiated ? bendConstraint.GetDir(solver) : nodes[1].solverPosition - nodes[0].solverPosition;
			direction = direction / magnitude * directionMagnitude;
			nodes[1].solverPosition = nodes[0].solverPosition + GetDirToBendPoint(direction, bendDirection, directionMagnitude);
		}

		public void Stage1(IKSolverFullBody solver)
		{
			for (int i = 0; i < children.Length; i++)
			{
				solver.chain[children[i]].Stage1(solver);
			}

			Vector3 position = nodes[nodes.Length - 1].solverPosition;
			if (children.Length == 0)
			{
				ForwardReach(nodes[nodes.Length - 1].solverPosition);
				return;
			}

			for (int i = 0; i < childConstraints.Length; i++)
			{
				childConstraints[i].Solve(solver);
			}

			for (int i = 0; i < children.Length; i++)
			{
				FBIKChain chain = solver.chain[children[i]];
				Vector3 chainPosition = chain.nodes[0].solverPosition;
				if (chain.rootLength > 0f)
				{
					Vector3 direction = (nodes[nodes.Length - 1].solverPosition - chainPosition).normalized;
					chainPosition += direction * chain.rootLength;
				}

				if (pullParentSum > 0f)
				{
					position += (chainPosition - nodes[nodes.Length - 1].solverPosition) * (chain.pull / pullParentSum);
				}
			}

			Vector3 target = nodes[nodes.Length - 1].solverPosition;
			float pinFactor = Mathf.Clamp01(pin);
			position = new Vector3(position.x + (target.x - position.x) * pinFactor, position.y + (target.y - position.y) * pinFactor, position.z + (target.z - position.z) * pinFactor);
			ForwardReach(position);
		}

		public void Stage2(IKSolverFullBody solver, Vector3 position)
		{
			BackwardReach(position);
			int num = Mathf.Clamp(solver.iterations, 2, 4);
			if (childConstraints.Length != 0 && 0 < num)
			{
				do
				{
					SolveConstraintSystems(solver);
					num--;
				}
				while (num != 0);
			}

			for (int i = 0; i < children.Length; i++)
			{
				solver.chain[children[i]].Stage2(solver, nodes[nodes.Length - 1].solverPosition);
			}
		}

		public void SolveConstraintSystems(IKSolverFullBody solver)
		{
			for (int i = 0; i < childConstraints.Length; i++)
			{
				childConstraints[i].Solve(solver);
			}

			for (int i = 0; i < children.Length; i++)
			{
				SolveLinearConstraint(nodes[nodes.Length - 1], solver.chain[children[i]].nodes[0], crossFades[i], solver.chain[children[i]].rootLength);
			}
		}

		private Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
		{
			return pos2 + (pos1 - pos2).normalized * length;
		}

		protected Vector3 GetDirToBendPoint(Vector3 direction, Vector3 bendDirection, float directionMagnitude)
		{
			float y = ((directionMagnitude * directionMagnitude + sqrMagDif) * 0.5f) / directionMagnitude;
			float x = (float)Math.Sqrt(Mathf.Clamp(sqrMag1 - y * y, 0f, float.PositiveInfinity));
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}

			Quaternion rotation = Quaternion.LookRotation(direction, bendDirection);
			// Ghidra fix: FBIKChain.GetDirToBendPoint @ 0x7102d455f0: binary multiplies by (0, sqrt, along) i.e. new Vector3(0, x, y), not (x, y, 0)
			return rotation * new Vector3(0f, x, y);
		}

		private void SolveLinearConstraint(IKSolver.Node node1, IKSolver.Node node2, float crossFade, float distance)
		{
			Vector3 vector = node2.solverPosition - node1.solverPosition;
			float magnitude = vector.magnitude;
			if (magnitude != distance && magnitude != 0f)
			{
				float num = 1f - distance / magnitude;
				node1.solverPosition += vector * num * crossFade;
				node2.solverPosition -= vector * num * (1f - crossFade);
			}
		}

		public void ForwardReach(Vector3 position)
		{
			nodes[nodes.Length - 1].solverPosition = position;
			for (int i = nodes.Length - 2; i >= 0; i--)
			{
				nodes[i].solverPosition = SolveFABRIKJoint(nodes[i].solverPosition, nodes[i + 1].solverPosition, nodes[i].length);
			}
		}

		private void BackwardReach(Vector3 position)
		{
			if (rootLength > 0f)
			{
				position += (nodes[0].solverPosition - position).normalized * rootLength;
			}

			nodes[0].solverPosition = position;
			for (int i = 0; i < nodes.Length - 1; i++)
			{
				Vector3 direction = nodes[i + 1].solverPosition - nodes[i].solverPosition;
				nodes[i + 1].solverPosition = nodes[i].solverPosition + direction.normalized * nodes[i].length;
			}
		}
	}
}
