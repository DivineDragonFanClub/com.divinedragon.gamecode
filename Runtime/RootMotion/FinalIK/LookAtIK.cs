namespace RootMotion.FinalIK
{
	public class LookAtIK : IK
	{
		public IKSolverLookAt solver;
		protected override void OpenUserManual()
{}
		protected override void OpenScriptReference()
{}
		public override IKSolver GetIKSolver()
		{
			return solver;
		}

		public LookAtIK()
		{
			solver = new IKSolverLookAt();
		}
	}
}
