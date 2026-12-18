using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraManager : SingletonMonoBehaviour<CameraManager>
	{
		private CameraSwitch Switch;
		private CameraPositionData PosData;
		private CameraSituationConverter Selector;
		private float m_LastUnusedTime;
		private bool m_IsTemporaryCamera;
		private float m_LastChangeTime;
		public float TransitionProgress
		{
			get
			{
				if (Switch == null)
				{
					return 0f;
				}

				if (Switch.CurrentCamera == CameraPosition.NoSpecific)
				{
					return 0f;
				}

				if (Switch.CurrentCamera == CameraPosition.Transition)
				{
					return ((BaseTransitionCameraController)Switch[CameraPosition.Transition]).Progress;
				}

				return 1f;
			}

			set
			{
				if (Switch == null || Switch.CurrentCamera != CameraPosition.Transition)
				{
					return;
				}

				BaseTransitionCameraController transition = (BaseTransitionCameraController)Switch[CameraPosition.Transition];
				transition.Progress = Mathf.Clamp01(value);
			}
		}

		public bool IsPositionCrossed
		{
			get
			{
				return PosData.IsReverse;
			}
		}

		public bool IsTargeting(int side)
		{
			foreach (int target in Switch[Switch.CurrentCamera].GetCameraTargets())
			{
				if (Side.ToMaster(target) == Side.ToMaster(side))
				{
					return true;
				}
			}

			return false;
		}

		private void Start()
		{
			Switch = GetComponent<CameraSwitch>();
			PosData = GetComponent<CameraPositionData>();
		}

		private void LateUpdate()
		{
			if (Switch == null || Switch.CurrentCamera == CameraPosition.NoSpecific)
			{
				return;
			}

			BaseTransitionCameraController transition = (BaseTransitionCameraController)Switch[CameraPosition.Transition];
			if (transition != null && Switch.CurrentCamera == CameraPosition.Transition && !transition.IsUsable)
			{
				// Ghidra 0x71025B7350 reads transition+0xB0 (TargetCamera) then +0x70 (Positions): hand over to the
				// transition's target. The decomp used the transition's own Positions, so it never left VCam_Transition.
				Switch.SwitchCamera(transition.TargetCamera.Positions[0]);
				return;
			}

			if (CombatViewer.Instance != null && CombatViewer.Instance.Settings.CameraStyle == (CameraSituationConverter.CameraLocateStyle)0)
			{
				return;
			}

			if (Selector == null)
			{
				return;
			}

			if (transition != null && Switch.CurrentCamera == CameraPosition.Transition && !Switch[transition.TargetCamera.Positions[0]].IsUsable)
			{
				CameraPosition pos = Selector.GetCameraPosition(CameraSituation.Unusable);
				if ((uint)(pos + 1) < 2u)
				{
					return;
				}

				transition.ChangeTaget(Switch[pos]);
				return;
			}

			if (CombatTimespace.Time - m_LastUnusedTime >= 0.3f && (!Switch[Switch.CurrentCamera].IsUsable || m_IsTemporaryCamera))
			{
				CameraPosition current = Switch.CurrentCamera;
				m_IsTemporaryCamera = false;
				UpdateSituation(CameraSituation.Unusable, true);
				if (Switch.CurrentCamera != current)
				{
					m_LastUnusedTime = CombatTimespace.Time;
				}
			}
		}

		public void BeginCamera(CombatRecord record, bool transition = true)
		{
			Vector3 direction = Vector3.zero;
			Camera mapCamera = MapCamera.GetCamera();
			if (mapCamera != null)
			{
				mapCamera.enabled = false;
			}

			Switch.MainCamera.enabled = true;
			PosData.Initialize(record);
			Selector = CameraSituationConverter.SetupConverter(record, Switch, PosData);
			CameraPosition pos = Selector.GetCameraPosition(CameraSituation.CombatBegin);
			int remain = 5;
			do
			{
				BaseCameraController controller = Switch[pos];
				if (controller != null)
				{
					controller.CheckUsable(false);
					float limit = GameParam.GetFloat("ｺﾝﾊﾞｯﾄ開始時ｶﾒﾗ回転角度");
					bool tooWide = false;
					if (limit < 180f && mapCamera != null)
					{
						direction = controller.transform.forward;
						FXZ forward = direction;
						direction = controller.Follow.position - controller.LookAt.position;
						FXZ toTarget = direction;
						float angle = Vector3.Angle(forward, toTarget);
						tooWide = limit <= angle;
					}

					if (!tooWide && controller.IsUsable)
					{
						break;
					}
				}

				pos = Selector.GetCameraPosition(CameraSituation.Unusable);
				remain--;
			}
			while (remain != 0);
			if (pos == CameraPosition.NoSpecific)
			{
				pos = CameraPosition.FullFigurePlayer;
				m_IsTemporaryCamera = true;
			}

			if (transition)
			{
				BeginTransition(pos);
			}
			else
			{
				ViewMode.SetMode(ViewMode.Mode.Combat);
				Switch.SwitchCamera(pos);
			}
		}

		public void BeginCamera(Character[] chara, bool transition)
		{
			Camera mapCamera = MapCamera.GetCamera();
			if (mapCamera != null)
			{
				mapCamera.enabled = false;
			}

			Switch.MainCamera.enabled = true;
			PosData.Initialize(chara);
			Selector = CameraSituationConverter.SetupConverter(null, Switch, PosData);
			CameraPosition nextCamera = Selector.GetCameraPosition(CameraSituation.CombatBegin);
			if (transition)
			{
				BeginTransition(nextCamera);
				return;
			}

			ViewMode.SetMode(ViewMode.Mode.Combat);
			Switch.SwitchCamera(nextCamera);
		}

		public void EndCamera(bool transition, ViewMode.Mode cameraMode = ViewMode.Mode.None)
		{
			if (transition)
			{
				BaseTransitionCameraController transitionCamera = (BaseTransitionCameraController)Switch[CameraPosition.Transition];
				if (transitionCamera != null)
				{
					transitionCamera.ReturnTransition(Switch[Switch.CurrentCamera]);
				}

				Switch.SwitchCamera(CameraPosition.Transition);
				Kaneko.Coroutine(ReverseCamera);
				return;
			}

			ReverseMainCamera();
			if (cameraMode != ViewMode.Mode.None)
			{
				ViewMode.SetMode(Camera.main, cameraMode);
				Fade.FadeIn(Fade.Layer.Combat, 0.25f);
				CombatWorld world = CombatWorld.Instance;
				if (world != null && world.Record.FinishStyle == FinishStyle.LastBossKilled)
				{
					Fade.FadeOut(Fade.Layer.System, Color.white, 0f);
				}
			}
		}

		private IEnumerator ReverseCamera()
		{
			while (TransitionProgress > 0f)
			{
				yield return null;
			}

			ReverseMainCamera();
		}

		private void ReverseMainCamera()
		{
			Camera mapCamera = MapCamera.GetCamera();
			Switch.MainCamera.enabled = false;
			if (mapCamera != null)
			{
				mapCamera.enabled = true;
			}

			Switch.CurrentCamera = CameraPosition.NoSpecific;
		}

		public void UpdateSituation(CameraSituation changeStyle, bool changeForce = false)
		{
			PosData.UpdateImpl();
			CameraPosition pos = Selector.GetCameraPosition(changeStyle);
			if (pos == CameraPosition.NoSpecific)
			{
				return;
			}

			if (!changeForce)
			{
				if (pos == Switch.CurrentCamera)
				{
					return;
				}

				if (!changeStyle.IsInterrupt() && !changeStyle.IsDead() && changeStyle != CameraSituation.CombatEnd)
				{
					if (CombatWorld.Instance != null && CombatWorld.Instance.Record != null && CombatWorld.Instance.Record.CurrentPhase.detail.Any(Phase.Detail.ChainAtk))
					{
						goto Switching;
					}

					if (CombatTimespace.Time - m_LastChangeTime < 0.5f)
					{
						int? side;
						if (changeStyle == CameraSituation.EnterDamage)
						{
							side = CombatWorld.Instance?.Record?.CurrentPhase?.DamageSide;
						}
						else
						{
							if (changeStyle != CameraSituation.EnterAttack)
							{
								return;
							}

							side = CombatWorld.Instance?.Record?.CurrentPhase?.AttackSide;
						}

						if (!side.HasValue)
						{
							return;
						}

						if (side.GetValueOrDefault() < 0)
						{
							return;
						}

						if (IsTargeting(side.GetValueOrDefault()))
						{
							return;
						}
					}
				}
			}

			Switching:
				Switch[pos].CheckUsable(false);
			if (Switch[pos].IsUsable || (pos = Selector.GetCameraPosition(CameraSituation.Unusable)) != CameraPosition.NoSpecific)
			{
				float time = CombatTimespace.Time;
				if ((changeStyle & CameraSituation.FinInterrupt) != 0)
				{
					time = 0f;
				}

				m_LastChangeTime = time;
				if (PosData.BasePosition != null)
				{
					PosData.UpdateImpl();
				}

				Switch.SwitchCamera(pos);
			}
		}

		public void UpdateSituation(AnimationEvent ev, int callSide)
		{
			CameraPosition pos = Selector.GetCameraPosition(CameraSituation.SignalStart, ev.stringParameter);
			BaseCameraController controller = Switch[pos];
			if (pos == CameraPosition.NoSpecific || controller == null)
			{
				return;
			}

			if (Side.IsEnemySide(callSide))
			{
				Switch[pos].SetInverse(true, (ev.intParameter & 8) == 0);
			}

			if (pos != Switch.CurrentCamera)
			{
				Switch.SwitchCamera(pos, true);
			}
		}

		public void SwitchCamera(CameraPosition pos)
		{
			Switch.SwitchCamera(pos);
		}

		public void StartShake(float magnitude, Vector3 sourcePos, bool isCritical = false)
		{
			BaseCameraController controller = Switch[Switch.CurrentCamera];
			if (controller == null || !controller.IsShakable)
			{
				return;
			}

			VCamShaker shaker = controller.VCam.GetCinemachineComponent<VCamShaker>();
			if (shaker == null)
			{
				shaker = controller.VCam.AddCinemachineComponent<VCamShaker>();
			}

			float distance = controller.DistanceToCamera(sourcePos);
			shaker.StartShake(PosData.ShakeSetting, magnitude, distance, isCritical);
		}

		public void ArmorShake(float magnitude, Vector3 sourcePos)
		{
			BaseCameraController controller = Switch[Switch.CurrentCamera];
			if (controller == null || !controller.IsShakable)
			{
				return;
			}

			VCamShaker shaker = controller.VCam.GetCinemachineComponent<VCamShaker>();
			if (shaker == null)
			{
				shaker = controller.VCam.AddCinemachineComponent<VCamShaker>();
			}

			float distance = controller.DistanceToCamera(sourcePos);
			shaker.ArmorShake(PosData.ShakeSetting, magnitude, distance);
		}

		public void Stabilize()
		{
			PosData.UpdateImpl();
			Switch[Switch.CurrentCamera].Stabilize();
		}

		private void BeginTransition(CameraPosition cameraPos)
		{
			BaseCameraController next = Switch[cameraPos];
			BaseTransitionCameraController transition = (BaseTransitionCameraController)Switch[CameraPosition.Transition];
			transition.StartTransition(next);
			transition.MoveQuick = true;
			transition.UpdatePosition();
			Switch.CurrentCamera = CameraPosition.Transition;
		}

		public CameraManager()
		{
		}
	}
}
