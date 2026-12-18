using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerChainAttack : BaseCameraController
	{
		public float Distance;
		public float EnemyDistance;
		public float Height;
		public float Back;
		private bool IsEnemyAtk { get; set; }
		private bool IsInverse { get; set; }

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			int side = IsEnemyAtk ? 1 : 0;
			Vector3 center = PosData.GetCenter(side);
			CameraPositionData posData = PosData;
			float inverseSign = IsInverse ? -1f : 1f;
			Vector3 position = center + posData.BattleNormalVector * Distance * inverseSign;
			int enemySide = Side.ToEnemy(Side.ToMaster(side));
			Vector3 enemyCenter = posData.GetCenter(enemySide);
			Quaternion rotation = Quaternion.Euler(0f, IsEnemyAtk ? -90f : 90f, 0f);
			Vector3 toPosition = position - enemyCenter;
			FXZ toPositionXZ = toPosition;
			Vector3 direction = rotation * (Vector3)toPositionXZ.normalized;
			Vector3 enemyPosition = enemyCenter + EnemyDistance * direction * (IsInverse ? -1f : 1f);
			Vector3 toEnemy = enemyPosition - position;
			FXZ toEnemyXZ = toEnemy;
			FXZ backXZ = toEnemyXZ.normalized * Back;
			position = position - backXZ;
			return (position + Vector3.up * Height, enemyPosition + Vector3.down * Height * (EnemyDistance / Distance));
		}

		public override (bool, bool) GetInverse()
		{
			return (IsEnemyAtk, IsInverse);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			IsEnemyAtk = invSide;
			IsInverse = invCamera;
		}

		public override void CheckUsable(bool isRoutine)
		{
			if (!IsActiveVCam)
			{
				UpdatePosition(false);
			}

			if (CheckCollision())
			{
				IsUsable = false;
				return;
			}

			if (CheckObstacle(0, true, 0f, false))
			{
				IsUsable = false;
				return;
			}

			IsUsable = true;
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		public CameraControllerChainAttack()
		{
		}
	}
}
