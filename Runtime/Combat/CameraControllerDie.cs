using System;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerDie : BaseCameraController
	{
		[Header("カメラ高度調整")]
		public float HeightFixer;
		[Header("死亡後の注視点高度")]
		public float LookDownMax;
		[Header("被写体との距離")]
		public float Distance;
		[Header("死亡直後のカメラの角度")]
		public float BaseDegree;
		[Header("死亡してからカメラを下げ始めるまでの時間")]
		public float StartCameraDownTime;
		[Header("死亡してからカメラ回転開始までの時間")]
		public float StartRotateTime;
		private bool m_IsBeforeDead = true;
		private float m_Degree;
		private float m_DeadTime;
		private float m_DeadHeight;
		private bool m_IsEnemy;
		private bool m_IsInverse;
		private bool m_IsStandingDie;
		private float m_LookDown;
		private bool m_IsEngageAtk;
		private readonly float LookDownTime = 1f;
		private Vector3 m_ForwardVec;
		private void Start()
		{
			m_Degree = BaseDegree;
			m_ForwardVec = Vector3.zero;
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			CombatWorld instance = CombatWorld.Instance;
			int side = m_IsEnemy ? 1 : 0;
			Vector3 jointPos = PosData.GetJointPos(side, m_IsStandingDie ? CameraPositionData.TargetJoint.Center : CameraPositionData.TargetJoint.LookAtLocHuman);
			float height;
			if (m_IsBeforeDead)
			{
				height = PosData.GetCenter(side).y;
				int hp = instance.Record.GameStatus[side].HP;
				m_IsBeforeDead = 0 < hp;
				if (hp < 1)
				{
					m_DeadTime = CombatTimespace.Time;
					m_ForwardVec = PosData.BattleVector;
					m_DeadHeight = height;
				}
			}
			else
			{
				height = m_DeadHeight;
				if (!m_IsStandingDie)
				{
					float elapsed = CombatTimespace.Time - m_DeadTime;
					if (elapsed < StartRotateTime && instance.Skip?.IsSkipping == true && Fade.IsFadeOut())
					{
						elapsed = StartRotateTime;
						m_DeadTime = CombatTimespace.Time - elapsed;
					}

					if (StartCameraDownTime < elapsed)
					{
						m_LookDown = Mathf.Clamp01((elapsed - StartCameraDownTime) / LookDownTime) * LookDownMax;
					}
				}
			}

			height += HeightFixer;
			Vector3 forward = m_ForwardVec;
			if (!(forward != Vector3.zero))
			{
				forward = PosData.BattleVector;
			}

			bool isEnemy = m_IsEnemy;
			float degree = isEnemy == m_IsInverse ? m_Degree : -m_Degree;
			Vector3 direction = new Vector3(isEnemy ? -forward.x : forward.x, isEnemy ? -forward.y : forward.y, isEnemy ? -forward.z : forward.z);
			direction = Quaternion.Euler(0f, degree, 0f) * direction;
			Vector3 up = Vector3.up;
			return (new Vector3(jointPos.x + direction.x * Distance, height + direction.y * Distance, jointPos.z + direction.z * Distance), new Vector3(jointPos.x + up.x * m_LookDown, height + up.y * m_LookDown, jointPos.z + up.z * m_LookDown));
		}

		public override (bool, bool) GetInverse()
		{
			return (m_IsEnemy, m_IsInverse);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			m_IsEnemy = invSide;
			m_IsInverse = invCamera;
		}

		public override void Activate()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return;
			}

			CombatRecord record = instance.Record;
			if (record)
			{
				m_IsEngageAtk = record.CombatStyle.Any(CombatStyle.EngageAttack);
			}

			m_IsStandingDie = instance.Record.LastPhase.detail.Any(Phase.Detail.StandingDie);
			CombatSkip skip = instance.Skip;
			if (!m_IsEngageAtk)
			{
				if (!skip)
				{
					return;
				}

				if (!skip.IsSkipping)
				{
					return;
				}
			}

			m_IsBeforeDead = false;
			m_DeadTime = CombatTimespace.Time - StartRotateTime;
			m_ForwardVec = PosData.BattleVector;
			m_DeadHeight = PosData.GetCenter(m_IsEnemy ? 1 : 0).y;
			if (!m_IsStandingDie)
			{
				m_LookDown = LookDownMax;
			}
		}

		public override int[] GetCameraTargets()
		{
			return new int[1]
			{
				m_IsEnemy ? 1 : 0
			};
		}

		public CameraControllerDie()
		{
		}
	}
}
