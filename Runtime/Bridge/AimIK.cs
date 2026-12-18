using RootMotion.FinalIK;

namespace Bridge
{
	public class AimIK : RootMotion.FinalIK.AimIK
	{
		public AimIK()
		{
			solver = new IKSolverAim();
		}
	}
}
