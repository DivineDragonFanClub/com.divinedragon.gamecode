using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverFullBody : IKSolver
	{
		public int iterations;
		public FBIKChain[] chain;
		public IKEffector[] effectors;
		public IKMappingSpine spineMapping;
		public IKMappingBone[] boneMappings;
		public IKMappingLimb[] limbMappings;
		public bool FABRIKPass;
		public UpdateDelegate OnPreRead;
		public UpdateDelegate OnPreSolve;
		public IterationDelegate OnPreIteration;
		public IterationDelegate OnPostIteration;
		public UpdateDelegate OnPreBend;
		public UpdateDelegate OnPostSolve;
		public UpdateDelegate OnStoreDefaultLocalState;
		public UpdateDelegate OnFixTransforms;
		public IKEffector GetEffector(Transform t)
		{
			for (int i = 0; i < effectors.Length; i++)
			{
				if (effectors[i].bone == t)
				{
					return effectors[i];
				}
			}

			return null;
		}

		public int GetChainIndex(Transform transform)
		{
			for (int i = 0; i < chain.Length; i++)
			{
				for (int j = 0; j < chain[i].nodes.Length; j++)
				{
					if (chain[i].nodes[j].transform == transform)
					{
						return i;
					}
				}
			}

			return -1;
		}

		public Node GetNode(int chainIndex, int nodeIndex)
		{
			return chain[chainIndex].nodes[nodeIndex];
		}

		public void GetChainAndNodeIndexes(Transform transform, out int chainIndex, out int nodeIndex)
		{
			chainIndex = GetChainIndex(transform);
			if (chainIndex == -1)
			{
				nodeIndex = -1;
			}
			else
			{
				nodeIndex = chain[chainIndex].GetNodeIndex(transform);
			}
		}

		public override Point[] GetPoints()
{return default;}
		public override Point GetPoint(Transform transform)
		{
			for (int i = 0; i < chain.Length; i++)
			{
				for (int j = 0; j < chain[i].nodes.Length; j++)
				{
					if (chain[i].nodes[j].transform == transform)
					{
						return chain[i].nodes[j];
					}
				}
			}

			return null;
		}

		public override bool IsValid(ref string message)
		{
			if (chain == null)
			{
				message = "FBIK chain is null, can't initiate solver.";
				return false;
			}

			if (chain.Length == 0)
			{
				message = "FBIK chain length is 0, can't initiate solver.";
				return false;
			}

			for (int i = 0; i < chain.Length; i++)
			{
				if (!chain[i].IsValid(ref message))
				{
					return false;
				}
			}

			for (int j = 0; j < effectors.Length; j++)
			{
				if (!effectors[j].IsValid(this, ref message))
				{
					return false;
				}
			}

			if (!spineMapping.IsValid(this, ref message))
			{
				return false;
			}

			for (int k = 0; k < limbMappings.Length; k++)
			{
				if (!limbMappings[k].IsValid(this, ref message))
				{
					return false;
				}
			}

			for (int l = 0; l < boneMappings.Length; l++)
			{
				if (!boneMappings[l].IsValid(this, ref message))
				{
					return false;
				}
			}

			return true;
		}

		public override void StoreDefaultLocalState()
		{
			spineMapping.StoreDefaultLocalState();
			for (int i = 0; i < limbMappings.Length; i++)
			{
				limbMappings[i].StoreDefaultLocalState();
			}

			for (int j = 0; j < boneMappings.Length; j++)
			{
				boneMappings[j].StoreDefaultLocalState();
			}

			if (OnStoreDefaultLocalState != null)
			{
				OnStoreDefaultLocalState();
			}
		}

		public override void FixTransforms()
		{
			if (!initiated || IKPositionWeight <= 0f)
			{
				return;
			}

			spineMapping.FixTransforms();
			for (int i = 0; i < limbMappings.Length; i++)
			{
				limbMappings[i].FixTransforms();
			}

			for (int j = 0; j < boneMappings.Length; j++)
			{
				boneMappings[j].FixTransforms();
			}

			if (OnFixTransforms != null)
			{
				OnFixTransforms();
			}
		}

		protected override void OnInitiate()
		{
			for (int i = 0; i < chain.Length; i++)
			{
				chain[i].Initiate(this);
			}

			for (int j = 0; j < effectors.Length; j++)
			{
				effectors[j].Initiate(this);
			}

			spineMapping.Initiate(this);
			for (int k = 0; k < boneMappings.Length; k++)
			{
				boneMappings[k].Initiate(this);
			}

			for (int l = 0; l < limbMappings.Length; l++)
			{
				limbMappings[l].Initiate(this);
			}
		}

		protected override void OnUpdate()
		{
			if (IKPositionWeight <= 0f)
			{
				for (int i = 0; i < effectors.Length; i++)
				{
					effectors[i].positionOffset = Vector3.zero;
				}
			}
			else
			{
				if (chain.Length == 0)
				{
					return;
				}

				IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
				if (OnPreRead != null)
				{
					OnPreRead();
				}

				ReadPose();
				if (OnPreSolve != null)
				{
					OnPreSolve();
				}

				Solve();
				if (OnPostSolve != null)
				{
					OnPostSolve();
				}

				WritePose();
				for (int j = 0; j < effectors.Length; j++)
				{
					effectors[j].OnPostWrite();
				}
			}
		}

		protected virtual void ReadPose()
		{
			for (int i = 0; i < chain.Length; i++)
			{
				if (chain[i].bendConstraint.initiated)
				{
					chain[i].bendConstraint.LimitBend(IKPositionWeight, GetEffector(chain[i].nodes[2].transform).positionWeight);
				}
			}

			for (int j = 0; j < effectors.Length; j++)
			{
				effectors[j].ResetOffset(this);
			}

			for (int k = 0; k < effectors.Length; k++)
			{
				effectors[k].OnPreSolve(this);
			}

			for (int l = 0; l < chain.Length; l++)
			{
				chain[l].ReadPose(this, iterations > 0);
			}

			if (iterations > 0)
			{
				spineMapping.ReadPose();
				for (int m = 0; m < boneMappings.Length; m++)
				{
					boneMappings[m].ReadPose();
				}
			}

			for (int n = 0; n < limbMappings.Length; n++)
			{
				limbMappings[n].ReadPose();
			}
		}

		protected virtual void Solve()
		{
			if (iterations > 0)
			{
				int i = 0;
				while (true)
				{
					if (!FABRIKPass)
					{
						if (i > 0)
						{
							break;
						}
					}
					else if (i >= iterations)
					{
						break;
					}

					if (OnPreIteration != null)
					{
						OnPreIteration(i);
					}

					for (int j = 0; j < effectors.Length; j++)
					{
						if (effectors[j].isEndEffector)
						{
							effectors[j].Update(this);
						}
					}

					if (FABRIKPass)
					{
						chain[0].Push(this);
						if (FABRIKPass)
						{
							chain[0].Reach(this);
						}

						for (int k = 0; k < effectors.Length; k++)
						{
							if (!effectors[k].isEndEffector)
							{
								effectors[k].Update(this);
							}
						}
					}

					chain[0].SolveTrigonometric(this, false);
					if (FABRIKPass)
					{
						chain[0].Stage1(this);
						for (int l = 0; l < effectors.Length; l++)
						{
							if (!effectors[l].isEndEffector)
							{
								effectors[l].Update(this);
							}
						}

						chain[0].Stage2(this, chain[0].nodes[0].solverPosition);
					}

					if (OnPostIteration != null)
					{
						OnPostIteration(i);
					}

					i++;
				}
			}

			if (OnPreBend != null)
			{
				OnPreBend();
			}

			for (int m = 0; m < effectors.Length; m++)
			{
				if (effectors[m].isEndEffector)
				{
					effectors[m].Update(this);
				}
			}

			ApplyBendConstraints();
		}

		protected virtual void ApplyBendConstraints()
		{
			chain[0].SolveTrigonometric(this, true);
		}

		protected virtual void WritePose()
		{
			if (IKPositionWeight <= 0f)
			{
				return;
			}

			if (iterations > 0)
			{
				spineMapping.WritePose(this);
				for (int i = 0; i < boneMappings.Length; i++)
				{
					boneMappings[i].WritePose(IKPositionWeight);
				}
			}

			for (int i = 0; i < limbMappings.Length; i++)
			{
				limbMappings[i].WritePose(this, iterations > 0);
			}
		}

		public IKSolverFullBody()
		{
			iterations = 4;
			chain = new FBIKChain[0];
			effectors = new IKEffector[0];
			spineMapping = new IKMappingSpine();
			boneMappings = new IKMappingBone[0];
			limbMappings = new IKMappingLimb[0];
			FABRIKPass = true;
			IKPositionWeight = 1f;
			firstInitiation = true;
		}
	}
}
