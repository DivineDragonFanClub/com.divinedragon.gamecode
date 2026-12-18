using UnityEngine;

namespace RootMotion.FinalIK
{
	public class FullBodyBipedIK : IK
	{
		public BipedReferences references;
		public IKSolverFullBodyBiped solver;
		protected override void OpenUserManual()
{}
		protected override void OpenScriptReference()
{}
		public override IKSolver GetIKSolver()
		{
			return solver;
		}

		public FullBodyBipedIK()
		{
			references = new BipedReferences();
			solver = new IKSolverFullBodyBiped();
		}
	}
}
