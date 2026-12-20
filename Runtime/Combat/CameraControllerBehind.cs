using System;
using App;
using Cinemachine;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerBehind : BaseCameraController
	{
		[Header("ターゲットとカメラの距離 (ターゲットを中心とした半径Distanceの円の上にカメラを配置する)")]
		public float Distance;
		[Header("カメラ高度")]
		public float CameraHeight;
		[Header("見上げるエリアに入ったときの注視点")]
		public float CameraLookUp;
		[Header("画面内における戦闘距離(小さいほど角度がキツくなる)")]
		[Range(0f, 1f)]
		public float DistanceRate;
		[Header("プレイヤーを撮すか、敵側から撮すか")]
		public bool SidePlayer;
		[Header("カメラ上でのユニットのサイズ(手前)")]
		public float NearUnitSize;
		[Header("カメラ上でのユニットのサイズ(奥)")]
		public float FarUnitSize;
		[Header("手前キャラの頭がこれ以上高くなると、カメラを上向きにする")]
		public float CameraUpThreshold = 0.7f;
		private float m_BaseDegree;
		private float m_LastDegree;
		private float m_LastLookHeight;
		private bool m_DoCameraLookUp;
		private bool isValid;
		private bool m_IsInverse;
		private bool m_IsSideRev;
		private float WidthOnCamera { get; set; }

		private int NearSide
		{
			get
			{
				return (!m_IsSideRev != SidePlayer) ? 1 : 0;
			}
		}

		private void Start()
		{
			float degree = (m_IsSideRev == SidePlayer) ? (m_IsInverse ? -140f : -40f) : (m_IsInverse ? 120f : 60f);
			CinemachineVirtualCamera vcam = VCam;
			m_BaseDegree = degree;
			m_LastDegree = degree;
			float tan = Mathf.Tan(vcam.m_Lens.FieldOfView * 3.1415927f / 180f * 0.5f);
			isValid = true;
			WidthOnCamera = (tan + tan) * 16f / 9f;
		}

		private void Initilize()
		{
			float degree = (m_IsSideRev == SidePlayer) ? (m_IsInverse ? -140f : -40f) : (m_IsInverse ? 120f : 60f);
			CinemachineVirtualCamera vcam = VCam;
			m_BaseDegree = degree;
			m_LastDegree = degree;
			float tan = Mathf.Tan(vcam.m_Lens.FieldOfView * 3.1415927f / 180f * 0.5f);
			isValid = true;
			WidthOnCamera = (tan + tan) * 16f / 9f;
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			return GetPositionInfoImpl(2f);
		}

		internal (Vector3, Vector3) GetPositionInfoImpl(float delta)
		{
			Vector3 nearCenter = PosData.GetCenter(NearSide);
			Vector3 farCenter = PosData.GetCenter(Side.ToEnemy(NearSide));
			Vector3 basePos = nearCenter + Vector3.up * CameraHeight + Quaternion.Euler(0f, m_LastDegree, 0f) * PosData.BattleNormalVector * Distance;
			CameraBoundingBox box = new CameraBoundingBox(basePos, PosData.BattleCenter, 1f);
			box.Append(nearCenter, NearUnitSize);
			box.Append(farCenter, FarUnitSize);
			box.CreateBox();
			Vector3 lookPos = box.GetBoxCenter();
			float minDistance = box.GetNearestDistance(VCam.m_Lens.FieldOfView) + Mathf.Max(0f, CameraHeight);
			Vector3 offset = basePos - lookPos;
			if (offset.sqrMagnitude < minDistance * minDistance)
			{
				basePos = lookPos + offset.normalized * minDistance;
			}

			if (!PosData.IsReverse)
			{
				Vector3 nearInCamera = box.PosInCamera(nearCenter);
				Vector3 farInCamera = box.PosInCamera(farCenter);
				isValid = 0f < nearInCamera.z && 0f < farInCamera.z;
				if (!isValid)
				{
					float resetDegree = (m_IsSideRev == SidePlayer) ? (m_IsInverse ? -140f : -40f) : (m_IsInverse ? 120f : 60f);
					CinemachineVirtualCamera vcam = VCam;
					m_BaseDegree = resetDegree;
					m_LastDegree = resetDegree;
					float tan = Mathf.Tan(vcam.m_Lens.FieldOfView * 3.1415927f / 180f * 0.5f);
					isValid = true;
					WidthOnCamera = (tan + tan) * 16f / 9f;
				}
				else
				{
					nearInCamera = box.PosInCamera(nearCenter);
					farInCamera = box.PosInCamera(farCenter);
					float sign;
					if (m_IsSideRev == SidePlayer)
					{
						sign = m_IsInverse ? 1f : -1f;
					}
					else
					{
						sign = m_IsInverse ? -1f : 1f;
					}

					float baseDegree = m_BaseDegree;
					m_LastDegree += sign * (Mathf.Abs(farInCamera.x / farInCamera.z - nearInCamera.x / nearInCamera.z) / WidthOnCamera - DistanceRate) * delta;
					m_LastDegree = Mathf.Clamp(m_LastDegree, baseDegree + -30f, baseDegree + 30f);
				}
			}

			float lookUp = 0f;
			if (m_DoCameraLookUp)
			{
				lookUp = CameraLookUp;
			}

			float targetHeight = lookUp;
			bool isDive = false;
			if (CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Dive))
			{
				Phase phase = CombatWorld.Instance.Record.CurrentPhase;
				if (phase.IsFirstAttack)
				{
					isDive = phase.AttackSide == NearSide;
				}
			}

			Character[] charaArray = PosData.CharaArray;
			bool notReady = charaArray == null || ((object)charaArray[0] != null && !charaArray[0].IsSetupDone) || ((object)charaArray[1] != null && !charaArray[1].IsSetupDone);
			if (notReady)
			{
				if (isDive)
				{
					targetHeight = lookUp + 3.5f;
				}
				else
				{
					targetHeight = IsDragon() ? lookUp + 0.53f : lookUp;
				}
			}

			if (2f < delta)
			{
				if (0f < targetHeight && m_LastLookHeight == 0f)
				{
					m_LastLookHeight = targetHeight;
				}
			}
			else
			{
				Character chara = (PosData.CharaArray == null) ? null : PosData.CharaArray[NearSide];
				if (chara != null && chara.IsSetupDone)
				{
					if (!PosData.IsBeforeDragonChange[NearSide])
					{
						AnimatorStateInfo stateInfo = chara.GetAnimatorStateInfo();
						if (!RuntimeAnimUtil.IsDie(stateInfo.fullPathHash))
						{
							Transform joint = PosData.GetJoint(NearSide, CameraPositionData.TargetJoint.HeadLoc);
							if (joint != null)
							{
								targetHeight += Mathf.Max(0f, joint.position.y - basePos.y - CameraUpThreshold);
							}
						}
					}
				}

				float maxDelta = (!isDive || m_LastLookHeight <= targetHeight) ? 0.03f : 0.3f;
				if (CombatWorld.Instance.Skip.IsSkipping && Fade.IsFadeOut(Fade.Layer.Combat))
				{
					maxDelta = 100f;
				}

				m_LastLookHeight = Mathf.MoveTowards(m_LastLookHeight, targetHeight, maxDelta);
			}

			return (basePos, lookPos + Vector3.up * m_LastLookHeight);
		}

		public override void CheckUsable(bool isRoutine)
		{
			if (!IsActiveVCam)
			{
				Stabilize();
				MoveQuick = true;
				UpdatePosition(false);
			}

			bool isFortress = CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Fortress);
			if (!CheckCollision())
			{
				float noCheckRange = isFortress ? 3f : 0f;
				if (!CheckObstacle(0, true, noCheckRange, false))
				{
					IsUsable = isValid;
					return;
				}
			}

			IsUsable = false;
		}

		public override void Activate()
		{
			m_LastLookHeight = 0f;
			Stabilize();
		}

		public override void Stabilize()
		{
			Vector3 previous = GetPositionInfoImpl(5f).Item1;
			int count = 20;
			do
			{
				Vector3 current = GetPositionInfoImpl(5f).Item1;
				if ((previous - current).sqrMagnitude < 0.01f)
				{
					break;
				}

				count--;
				previous = current;
			}
			while (count != 0);
			base.Stabilize();
			MapBounding bounding;
			if (MapBoundingManager.TryGetIntercect(previous, out bounding))
			{
				m_DoCameraLookUp = App.Random.Combat.GetF01() < bounding.m_Ratio;
				if (m_DoCameraLookUp)
				{
					m_LastLookHeight = CameraLookUp;
				}
			}
			else
			{
				m_DoCameraLookUp = false;
			}
		}

		public override (bool, bool) GetInverse()
		{
			return (m_IsSideRev, m_IsInverse);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			if ((!m_IsSideRev == invSide) || (m_IsInverse != invCamera))
			{
				m_IsSideRev = invSide;
				m_IsInverse = invCamera;
				float degree = (SidePlayer == invSide) ? (invCamera ? -140f : -40f) : (invCamera ? 120f : 60f);
				CinemachineVirtualCamera vcam = VCam;
				m_BaseDegree = degree;
				m_LastDegree = degree;
				float tan = Mathf.Tan(vcam.m_Lens.FieldOfView * 3.1415927f / 180f * 0.5f);
				isValid = true;
				WidthOnCamera = (tan + tan) * 16f / 9f;
				Stabilize();
				MoveQuick = true;
			}
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		private bool IsDive()
		{
			if (CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Dive))
			{
				Phase phase = CombatWorld.Instance.Record.CurrentPhase;
				if (phase.IsFirstAttack)
				{
					return phase.AttackSide == NearSide;
				}
			}

			return false;
		}

		private bool IsDragon()
		{
			if (PosData.IsBeforeDragonChange[NearSide])
			{
				return false;
			}

			return CombatWorld.Instance.Characters[NearSide].Builder.Appearance.IsBigDragon;
		}

		public CameraControllerBehind()
		{
		}
	}
}
