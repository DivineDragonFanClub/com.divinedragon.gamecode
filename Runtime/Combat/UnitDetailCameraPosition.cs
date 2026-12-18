using System;

namespace Combat
{
	[Serializable]
	public class UnitDetailCameraPosition
	{
		public enum CenterType
		{
			MasterOnly,
			EmblemHeight,
			EmblemCenter,
			Midpoint,
			MasterTarget
		}

		public CameraPositionData.TargetJoint Target;
		public float Distance;
		public float LookatHeightFix;
		public float FollowHeightFix;
		public float CameraFov;
		public float SideSlipSize;
		public CenterType Center;
		public UnitDetailCameraPosition()
		{
		}
	}
}
