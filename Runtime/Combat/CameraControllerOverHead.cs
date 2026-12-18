using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerOverHead : BaseCameraController
	{
		private const float VDegree = 80f;
		private const float HDegree = 90f;
		private float m_Time;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			Vector3[] basePosition = PosData.BasePosition;
			Vector3 center = (basePosition[0] + basePosition[1]) * 0.5f;
			Quaternion rotation = Quaternion.Euler(0f, -HDegree, 0f);
			Vector3 offset = rotation * (Vector3.up * 5.6712804f - PosData.BattleVector);
			CameraBoundingBox boundingBox = new CameraBoundingBox(center + offset, center, 0f);
			boundingBox.Append(PosData.BasePosition[0], 1f);
			boundingBox.Append(PosData.BasePosition[1], 1f);
			boundingBox.CreateBox();
			float distance = boundingBox.GetNearestDistance(VCam.m_Lens.FieldOfView);
			Vector3 direction = offset.normalized;
			Vector3 position = center + direction * distance * 1.5f;
			Vector3 lookAt = (PosData.GetCenter(0) + PosData.GetCenter(1)) * 0.5f;
			return (position, lookAt);
		}

		public override void CheckUsable(bool isRoutine)
		{
			bool blocked;
			if (!IsActiveVCam)
			{
				IsUsable = true;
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

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		public CameraControllerOverHead()
		{
		}
	}
}
