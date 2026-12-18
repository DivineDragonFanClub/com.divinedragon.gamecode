using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraSwitch : MonoBehaviour
	{
		public Camera MainCamera;
		public List<CameraInfo> VCameras;
		public Camera SourceCamera { get; set; }
		public CameraPosition CurrentCamera { get; set; }
		public CameraPosition CurrentInterruptCamera { get; set; }

		private int m_MaxPriprity;
		public bool IsInterrupting
		{
			get
			{
				return CurrentInterruptCamera != CameraPosition.NoSpecific;
			}
		}

		public BaseCameraController this[CameraPosition pos]
		{
			get
			{
				foreach (CameraInfo info in VCameras)
				{
					if (info.Position == pos)
					{
						return info.Component;
					}
				}

				return null;
			}
		}

		private void Start()
		{
			CameraPositionData posData = GetComponent<CameraPositionData>();
			CinemachineBrain brain = transform.parent.Find("MainCamera").GetComponent<CinemachineBrain>();
			foreach (CameraInfo info in VCameras)
			{
				BaseCameraController controller = info.Component;
				if (controller != null)
				{
					if (controller.Positions == null)
					{
						controller.Positions = new List<CameraPosition>();
					}

					controller.Positions.Add(info.Position);
					controller.PosData = posData;
					controller.Setup(this, brain);
				}
			}
		}

		private void Update()
		{
			foreach (CameraInfo info in VCameras)
			{
				info.Component.IsUpdated = false;
			}

			CinemachineBrain.SoloCamera = null;
		}

		private void LateUpdate()
		{
			MainCamera.ResetProjectionMatrix();
		}

		public void SwitchCamera(CameraPosition nextCamera, bool force = false)
		{
			if (CurrentCamera == CameraPosition.Transition)
			{
				BaseTransitionCameraController transition = (BaseTransitionCameraController)this[CameraPosition.Transition];
				if (transition.Phase > TransitonPhase.Change)
				{
					return;
				}

				if (transition.IsUsable)
				{
					transition.ChangeTaget(this[nextCamera]);
					if (nextCamera != CameraPosition.Selfie && !force)
					{
						return;
					}
				}
			}

			BaseCameraController next = this[nextCamera];
			if (next == null)
			{
				return;
			}

			this[CurrentCamera]?.Deactivate();
			if (CurrentCamera != CameraPosition.Transition)
			{
				next.Activate();
				next.MoveQuick = true;
				next.UpdatePosition(false);
				next.VCam.UpdateCameraState(Vector3.up, -1f);
			}

			next.VCam.m_Priority = m_MaxPriprity;
			m_MaxPriprity++;
			CurrentCamera = nextCamera;
			switch (nextCamera)
			{
				case CameraPosition.ChainAttack1:
				case CameraPosition.ChainAttack2:
				case CameraPosition.ChainAttack3:
				case CameraPosition.WinOrbital:
				case CameraPosition.Die:
				case CameraPosition.SkyDie:
				case CameraPosition.WinOrbitalBigDragon:
				case CameraPosition.DieBigDragon:
					CinemachineBrain.SoloCamera = this[nextCamera].VCam;
					break;
			}
		}

		internal void StartTransition(BaseCameraController nextCamera)
		{
			BaseTransitionCameraController transition = (BaseTransitionCameraController)this[CameraPosition.Transition];
			transition.StartTransition(nextCamera);
			transition.MoveQuick = true;
			transition.UpdatePosition(false);
			CurrentCamera = CameraPosition.Transition;
		}

		public CameraSwitch()
		{
			CurrentCamera = CameraPosition.NoSpecific;
			CurrentInterruptCamera = CameraPosition.NoSpecific;
			m_MaxPriprity = 2;
		}
	}
}
