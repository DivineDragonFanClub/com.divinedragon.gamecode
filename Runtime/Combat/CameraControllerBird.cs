using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerBird : BaseCameraController
	{
		[Header("プレイヤーとカメラの相対座標(歩兵)")]
		public Vector3 CameraPosWalk;
		[Header("プレイヤーとカメラの相対座標(騎馬)")]
		public Vector3 CameraPosHorse;
		[Header("プレイヤーとカメラの相対座標(飛行)")]
		public Vector3 CameraPosFly;
		private float m_Time;
		private int m_TargetSide;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			Vector3 offset = CameraPosWalk;
			if ((object)PosData != null && PosData.CharaArray != null)
			{
				if (PosData.CharaArray[m_TargetSide] != null)
				{
					if (PosData.CharaArray[m_TargetSide].Builder.IsFlying)
					{
						offset = CameraPosFly;
					}
					else if (PosData.CharaArray[m_TargetSide].Builder.Appearance.IsRide)
					{
						offset = CameraPosHorse;
					}
				}
			}

			Vector3 center = PosData.GetCenter(m_TargetSide);
			Vector3 normal = PosData.BattleNormalVector;
			Vector3 up = Vector3.up;
			Vector3 battleVector = PosData.BattleVector;
			float sign = Side.IsEnemySide(m_TargetSide) ? -1f : 1f;
			Vector3 target = PosData.GetCenter(Side.ToEnemy(m_TargetSide)) + Vector3.down;
			float distance = PosData.BattleDistance;
			if (distance < 2f)
			{
				Vector3 vector = PosData.BattleVector;
				float sign2 = Side.IsEnemySide(m_TargetSide) ? -1f : 1f;
				target += (2f - distance) * vector * sign2;
			}

			Vector3 position = center + offset.x * normal + offset.y * up + offset.z * battleVector * sign;
			return (position, target);
		}

		private Vector3 GetVec(Vector3 baseVec)
		{
			Vector3 normal = PosData.BattleNormalVector;
			Vector3 up = Vector3.up;
			Vector3 battleVector = PosData.BattleVector;
			float sign = Side.IsEnemySide(m_TargetSide) ? -1f : 1f;
			return baseVec.x * normal + baseVec.y * up + baseVec.z * battleVector * sign;
		}

		public override void CheckUsable(bool isRoutine)
		{
			IsUsable = true;
			bool blocked;
			if (!IsActiveVCam)
			{
				Stabilize();
				MoveQuick = true;
				UpdatePosition(false);
				blocked = CheckCollision();
			}
			else
			{
				if (CombatWorld.IsRunning && CombatWorld.Instance.Skip.IsWaiting)
				{
					if (CombatTimespace.Time - m_Time > 3f)
					{
						IsUsable = false;
						return;
					}
				}
				else
				{
					m_Time = CombatTimespace.Time + 1.5f;
				}

				blocked = CheckCollision();
			}

			if (blocked || CheckObstacle(0, true, 0f, false))
			{
				IsUsable = false;
			}
		}

		public override void Activate()
		{
			m_Time = CombatTimespace.Time;
		}

		public override (bool, bool) GetInverse()
		{
			return (m_TargetSide == 1, false);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			m_TargetSide = invSide ? 1 : 0;
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		public CameraControllerBird()
		{
		}
	}
}
