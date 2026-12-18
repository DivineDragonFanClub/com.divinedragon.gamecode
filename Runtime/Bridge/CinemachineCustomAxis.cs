using App;

namespace Bridge
{
	public class CinemachineCustomAxis : App.CinemachineCustomAxis
	{
		public CinemachineCustomAxis()
		{
			Fov_Top = 30f;
			Fov_Middle = 40f;
			Fov_Bottom = 40f;
			Allowance = 0.25f;
		}
	}
}
