namespace RootMotion.FinalIK
{
	public class LimbIK : IK
	{
		public IKSolverLimb solver = new IKSolverLimb();
		protected override void OpenUserManual()
{}
		protected override void OpenScriptReference()
{}
		public override IKSolver GetIKSolver()
		{
			return solver;
		}

		public LimbIK()
		{
		}
	}
}
