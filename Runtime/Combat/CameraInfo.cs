using System;

namespace Combat
{
	[Serializable]
	public struct CameraInfo
	{
		public CameraPosition Position;
		public BaseCameraController Component;
	}
}
