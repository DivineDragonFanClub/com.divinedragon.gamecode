using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal abstract class AutoCameraBase : BaseCameraController
	{
		protected const float MinLongitude = -70f;
		protected const float MaxLongitude = 70f;
		protected const float MinLatitude = -5.5f;
		protected const float MaxLatitude = 60f;
		protected const float HalfLatitude = 27.25f;
		[SerializeField]
		protected float m_Longitude;
		[SerializeField]
		protected float m_Latitude;
		[SerializeField]
		protected float m_MinDistance;
		[SerializeField]
		protected float m_FocusSide;
		protected Vector3 m_LastViewDir;
		private float m_FOV;
		protected Vector3 m_CameraLookUp;
		private const float HalfDegree = 20f;
		private float HalfDegreeDot;
		protected abstract void Tick();
		public override void CheckUsable(bool isRoutine)
		{
			if (IsActiveVCam || isRoutine)
			{
				if (!CheckCollision() && !CheckObstacle(0, false, 0f, false) && !CheckObstacle(Side.ToEnemy(0), false, 0f, false))
				{
					IsUsable = true;
					return;
				}
			}
			else
			{
				m_LastViewDir = Camera.main.transform.forward;
				for (int i = 0; i < 20; i++)
				{
					MoveQuick = true;
					UpdatePosition(true);
					if (IsUsable)
					{
						Vector3 dir = (BaseLookAt - BaseFollow).normalized;
						if (Vector3.Dot(dir, m_LastViewDir) <= HalfDegreeDot)
						{
							VCam.Follow.transform.position = BaseFollow;
							VCam.LookAt.transform.position = BaseLookAt;
							if (!CheckCollision() && !CheckObstacle(0, false, 0f, false) && !CheckObstacle(Side.ToEnemy(0), false, 0f, false))
							{
								m_LastViewDir = Vector3.zero;
								IsUsable = true;
								return;
							}
						}
					}
				}

				m_LastViewDir = Vector3.zero;
			}

			IsUsable = false;
		}

		protected bool IsSimilarAngle(Vector3 A, Vector3 B)
		{
			return HalfDegreeDot < A.x * B.x + A.y * B.y + A.z * B.z;
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			if (m_FOV == 0f)
			{
				m_FOV = Kaneko.GetFov(VCam);
			}

			Camera main = Camera.main;
			if (main == null || VCam == null)
			{
				return (default(Vector3), default(Vector3));
			}

			var vcam = VCam;
			Tick();
			Vector3 center0 = PosData.GetCenter(0);
			Vector3 center1 = PosData.GetCenter(1);
			Vector3 normal = PosData.BattleNormalVector;
			float angle = FXZ.Angle360(new FXZ(-1f, 0f), (FXZ)normal);
			float dist = FXZ.Distance((FXZ)center0, (FXZ)center1);
			float halfWidthAngle = Mathf.Atan(Mathf.Tan(m_FOV * 0.017453292f * 0.5f) * 1.7777778f);
			float fitDistance = Mathf.Max((dist + 1.4f) * 0.5f / Mathf.Tan((halfWidthAngle + halfWidthAngle) * 0.5f), m_MinDistance);
			Quaternion rotation = Quaternion.Euler(m_Latitude, angle * 57.29578f + 90f - m_Longitude, 0f);
			Vector3 offset = rotation * new Vector3(0f - fitDistance, 0f, 0f);
			Vector3 focus = center0 + (center1 - center0) * Mathf.Clamp01(m_FocusSide);
			Matrix4x4 view = Matrix4x4.LookAt(focus + offset, focus, Vector3.up);
			Matrix4x4 inverse = view.inverse;
			Matrix4x4 proj = Matrix4x4.Perspective(vcam.m_Lens.FieldOfView, main.aspect, vcam.m_Lens.NearClipPlane, vcam.m_Lens.FarClipPlane);
			Matrix4x4 mvp = proj * inverse;
			Vector3 reprojected = Reprojection(ref mvp, center0, center1, m_FocusSide);
			return (offset + reprojected, reprojected + m_CameraLookUp);
		}

		private static float CalcFitDistance(float xdist, float fovYDeg)
		{
			float halfWidthAngle = Mathf.Atan(Mathf.Tan(fovYDeg * 0.017453292f * 0.5f) * 1.7777778f);
			return xdist * 0.5f / Mathf.Tan((halfWidthAngle + halfWidthAngle) * 0.5f);
		}

		private static Vector3 Reprojection(Camera cam, Vector3 A, Vector3 B, float t)
		{
			Vector3 a = cam.WorldToViewportPoint(A);
			Vector3 b = cam.WorldToViewportPoint(B);
			Vector3 position = a + (b - a) * Mathf.Clamp01(t);
			return cam.ViewportToWorldPoint(position);
		}

		private static Vector3 Reprojection(ref Matrix4x4 mvp, Vector3 A, Vector3 B, float t)
		{
			Matrix4x4 inverse = default(Matrix4x4);
			inverse = Matrix4x4.Inverse(mvp);
			Vector3 a = mvp.MultiplyPoint(A);
			Vector3 b = mvp.MultiplyPoint(B);
			float clamped = Mathf.Clamp01(t);
			Vector3 v;
			v.y = a.y + clamped * (b.y - a.y);
			v.z = a.z + clamped * (b.z - a.z);
			v.x = a.x + clamped * (b.x - a.x);
			Vector4 v4 = v;
			Vector3 point = v4;
			return inverse.MultiplyPoint(point);
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		protected AutoCameraBase()
		{
			m_MinDistance = 5f;
			m_FocusSide = 0.5f;
			HalfDegreeDot = 0.9396926f;
			MoveQuick = true;
		}
	}
}
