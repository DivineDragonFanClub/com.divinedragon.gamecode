using UnityEngine;

namespace RootMotion.FinalIK
{
	public class AimIK : IK
	{
		public IKSolverAim solver = new IKSolverAim();
		protected override void OpenUserManual()
{}
		protected override void OpenScriptReference()
{}
		public override IKSolver GetIKSolver()
		{
			return solver;
		}

		public AimIK()
		{
		}
	}
}
