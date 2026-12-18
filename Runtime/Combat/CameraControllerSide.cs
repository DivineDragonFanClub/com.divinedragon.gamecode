using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerSide : BaseCameraController
	{
		public AnimationCurve DistanceCurve;
		public float CameraHeight;
		public bool CameraHeighWithTarget;
		private float MaxDistance
		{
			get
			{
				return DistanceCurve.keys[DistanceCurve.keys.Length - 1].time;
			}
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			Vector3 center = (PosData.GetCenter(0) + PosData.GetCenter(1)) * 0.5f;
			float distance = DistanceCurve.Evaluate(PosData.BattleDistance);
			Vector3 position = center + PosData.BattleNormalVector * distance + Vector3.up * CameraHeight;
			if (CameraHeighWithTarget)
			{
				center += Vector3.up * CameraHeight;
			}

			return (position, center);
		}

		public override void CheckUsable(bool isRoutine)
		{
			if (!IsActiveVCam)
			{
				MoveQuick = true;
				UpdatePosition(false);
			}

			if (MaxDistance < PosData.BattleDistance)
			{
				if (CombatViewer.Instance == null || CombatViewer.Instance.Settings.CameraStyle != 0)
				{
					IsUsable = false;
					return;
				}
			}

			if (CheckCollision() || CheckObstacle(0, true, 1.5f, false))
			{
				IsUsable = false;
				return;
			}

			IsUsable = true;
		}

		public override int[] GetCameraTargets()
		{
			return new int[2]
			{
				0,
				1
			};
		}

		public CameraControllerSide()
		{
		}
	}
}
