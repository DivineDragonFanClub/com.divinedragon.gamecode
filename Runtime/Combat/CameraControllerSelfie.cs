using System;
using Cinemachine;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerSelfie : BaseCameraController
	{
		public bool IsSideInverse { get; set; }
		public bool IsCameraInverse { get; set; }

		public int TargetSide
		{
			get
			{
				return IsSideInverse ? 1 : 0;
			}
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			CharacterJoint[] jointList = PosData.JointList;
			if (jointList == null || jointList.Length <= TargetSide)
			{
				return (Vector3.zero, Vector3.zero);
			}

			MoveQuick = true;
			CharacterJoint joint = PosData.JointList[TargetSide];
			if (joint == null)
			{
				return (Follow.position, LookAt.position);
			}

			Transform camFollow = joint.camFollow_loc;
			Transform camLookAt = joint.camLookAt_loc;
			Vector3 followPos = camFollow.position;
			Vector3 lookAtPos = camLookAt.position;
			if (IsCameraInverse)
			{
				Quaternion rotation = Quaternion.LookRotation(-PosData.BattleVector);
				Matrix4x4 matrix = Matrix4x4.Rotate(rotation);
				Matrix4x4 inverse = matrix.inverse;
				Vector3 followLocal = inverse.MultiplyPoint3x4(camFollow.position - joint.transform.position);
				Vector3 lookAtLocal = inverse.MultiplyPoint3x4(camLookAt.position - joint.transform.position);
				_ = joint.c_trans;
				followLocal.x = -followLocal.x;
				followPos = joint.transform.position + matrix.MultiplyPoint3x4(followLocal);
				lookAtLocal.x = -lookAtLocal.x;
				lookAtPos = joint.transform.position + matrix.MultiplyPoint3x4(lookAtLocal);
			}

			Vector3 euler = camFollow.localRotation.eulerAngles;
			CinemachineVirtualCamera vcam = GetComponent<CinemachineVirtualCamera>();
			vcam.m_Lens.Dutch = IsCameraInverse ? euler.y : -euler.y;
			vcam.m_Lens.FieldOfView = euler.x;
			return (followPos, lookAtPos);
		}

		public override void Activate()
		{
			UpdatePosition(false);
		}

		public override void Deactivate()
		{
			IsSideInverse = false;
			IsCameraInverse = false;
		}

		public override (bool, bool) GetInverse()
		{
			return (IsSideInverse, IsCameraInverse);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			IsSideInverse = invSide;
			IsCameraInverse = invCamera;
		}

		public override int[] GetCameraTargets()
		{
			return new int[0];
		}

		public CameraControllerSelfie()
		{
		}
	}
}
