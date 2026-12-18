using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerFreeCamera : BaseCameraController
	{
		private Vector3 CameraPosFromChara;
		private Vector3 LookDirection;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			MoveQuick = true;
			Vector3 position = PosData.BasePosition[0] + CameraPosFromChara;
			return new ValueTuple<Vector3, Vector3>(position, position + LookDirection);
		}

		public override void Activate()
		{
			VCam.m_Lens.FieldOfView = VCamBrain.GetComponent<Camera>().fieldOfView;
			Vector3 position = VCamBrain.transform.position;
			CameraPosFromChara = position - PosData.BasePosition[0];
			LookDirection = VCamBrain.transform.forward;
		}

		public override int[] GetCameraTargets()
		{
			return new int[1];
		}

		public CameraControllerFreeCamera()
		{
		}
	}
}
