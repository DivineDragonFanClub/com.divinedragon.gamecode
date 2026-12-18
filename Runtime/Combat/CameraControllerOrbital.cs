using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerOrbital : BaseCameraController
	{
		public CameraPositionData.TargetJoint Target;
		public float Distance;
		public float StartDegree;
		public float RotateSpeed;
		public float CameraHeight;
		public float FOVWalk;
		public float FOVRide;
		private float m_Rotate;
		private FXZ m_LookAt;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			m_Rotate += RotateSpeed;
			Vector3 jointPos = PosData.GetJointPos(0, Target);
			Vector3 height = (jointPos.y + CameraHeight) * Vector3.up;
			Vector3 lookAt = height + m_LookAt;
			Quaternion rotation = Quaternion.Euler(0f, m_Rotate, 0f);
			Vector3 offset = rotation * Vector3.forward;
			return (lookAt + offset * Distance, lookAt);
		}

		public override void Activate()
		{
			if (!(Switch[Switch.CurrentCamera] == this))
			{
				PosData.UpdateImpl();
				Character character = PosData.CharaArray[0];
				float angle = Vector3.SignedAngle(Vector3.forward, character.transform.forward, Vector3.up);
				m_Rotate = angle;
				if (!PosData.IsReverse)
				{
					m_Rotate = angle + StartDegree;
				}
				else
				{
					m_Rotate = angle - StartDegree;
					RotateSpeed = -RotateSpeed;
				}

				VCam.m_Lens.FieldOfView = character.Builder.Appearance.IsRide ? FOVRide : FOVWalk;
				Vector3 center = PosData.GetCenter(0);
				m_LookAt = center;
			}
		}

		public override int[] GetCameraTargets()
		{
			return new int[1];
		}

		public CameraControllerOrbital()
		{
		}
	}
}
