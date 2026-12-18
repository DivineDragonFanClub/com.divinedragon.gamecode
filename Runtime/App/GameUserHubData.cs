using UnityEngine;

namespace App
{
	public class GameUserHubData
	{
		public static int CameraSpeedMin { get; }
		public static int CameraSpeedMax { get; }
		public Vector3 LastPosition { get; set; }
		public float LastDirY { get; set; }
		public int CameraSpeed { get; set; }
		public bool IsMinimapRotate { get; set; }
		public float CameraZoomParam { get; set; }
		public int MapMode { get; set; }

		private const int Version = 4;
		public GameUserHubData()
		{
			LastPosition = Vector3.zero;
			LastDirY = 0f;
			CameraSpeed = 50;
			IsMinimapRotate = false;
			CameraZoomParam = 1f;
			MapMode = 1;
		}

		static GameUserHubData()
		{
			CameraSpeedMin = 0;
			CameraSpeedMax = 100;
		}
	}
}
