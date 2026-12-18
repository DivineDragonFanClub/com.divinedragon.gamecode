using RootMotion.FinalIK;

namespace Bridge
{
	public class LookAtIK : RootMotion.FinalIK.LookAtIK
	{
		public LookAtIK()
		{
			solver = new IKSolverLookAt();
		}
	}
}
