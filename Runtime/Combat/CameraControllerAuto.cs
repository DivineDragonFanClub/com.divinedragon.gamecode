using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerAuto : BaseCameraController
	{
		private struct CamRotate
		{
			public float startDegree;
			public float endDegree;
			public float speed;
			public float Get(float rate)
			{
				return Mathf.Lerp(startDegree, endDegree, rate);
			}
		}

		[Header("キャラ間の距離をカメラの距離に変換するためのカーブ")]
		public AnimationCurve DistanceCurve;
		public Vector2 VirticalMinMax;
		public Vector2 HorizontalMinMax;
		private float TimeLength { get; set; }
		private CamRotate Vertical { get; set; }
		private CamRotate Horizontal { get; set; }

		private float m_Time;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			if (CombatViewer.Instance != null)
			{
				if (TimeLength + 1f < m_Time)
				{
					Initialize();
				}
			}

			Vector3 center0 = PosData.GetCenter(0);
			Vector3 center1 = PosData.GetCenter(1);
			float distance = DistanceCurve.Evaluate(PosData.BattleDistance);
			float baseAngle = Vector3.SignedAngle(Vector3.forward, PosData.BattleNormalVector, Vector3.up);
			float rate = m_Time / TimeLength;
			float vertical = Vertical.Get(rate);
			float horizontal = Horizontal.Get(rate);
			Quaternion rotation = Quaternion.Euler(-vertical, baseAngle + horizontal, 0f);
			Vector3 dir = rotation * Vector3.forward;
			Vector3 followPos = (center0 + center1) * 0.5f + distance * dir;
			CameraBoundingBox box = new CameraBoundingBox(followPos, PosData.BattleCenter, 1f);
			box.Append(center0, 1.5f);
			box.Append(center1, 1.5f);
			box.CreateBox();
			Vector3 lookAtPos = box.GetBoxCenter();
			float nearest = box.GetNearestDistance(VCam.m_Lens.FieldOfView);
			if ((lookAtPos - followPos).sqrMagnitude < nearest * nearest)
			{
				followPos = lookAtPos + (followPos - lookAtPos).normalized * nearest;
			}

			m_Time += Time.deltaTime;
			return (followPos, lookAtPos);
		}

		public override void CheckUsable(bool isRoutine)
		{
			if (m_Time == 0f)
			{
				IsUsable = true;
				return;
			}

			if (TimeLength <= m_Time && CombatWorld.Instance.Record.CurrentPhase.Next != null)
			{
				IsUsable = false;
				return;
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

		public override void Activate()
		{
			Initialize();
		}

		private void Initialize()
		{
			TimeLength = App.Random.Combat.GetF01() * 3f + 5f;
			int tries = 20;
			while (true)
			{
				Horizontal = CreateRandom(TimeLength, HorizontalMinMax.x, HorizontalMinMax.y);
				Vertical = CreateRandom(TimeLength, VirticalMinMax.x, VirticalMinMax.y);
				if (!(Vertical.speed * 3f > Horizontal.speed))
				{
					MoveQuick = true;
					UpdatePosition(false);
					Vector3 offset = Camera.main.transform.position - BaseFollow;
					if (!(offset.sqrMagnitude < 25f) && !CheckCollision() && !CheckObstacle(0, true, 0f, false))
					{
						break;
					}
				}

				if (tries == 0)
				{
					break;
				}

				tries--;
			}

			m_Time = 0f;
		}

		public override void Deactivate()
		{
			m_Time = 0f;
		}

		private CamRotate CreateRandom(float time, float min, float max)
		{
			float start = (max - min) * App.Random.Combat.GetF01() + min;
			float end = (max - min) * App.Random.Combat.GetF01() + min;
			CamRotate result = default(CamRotate);
			result.startDegree = start;
			result.endDegree = end;
			result.speed = (end - start) / time;
			return result;
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		public CameraControllerAuto()
		{
		}
	}
}
