using UnityEngine;

namespace Combat
{
	internal class AutoCamera : AutoCameraBase
	{
		[Range(0f, 1f)]
		[Header("上空視点になる確率")]
		public float BirdsViewRatio;
		[Range(0f, 10f)]
		[Header("1秒間にカメラが横に移動する最大角度")]
		public float DeltaLongitudeScale;
		[Range(0f, 10f)]
		[Header("1秒間にカメラが縦に移動する最大角度")]
		public float DeltaLatitudeScale;
		private float m_Time;
		private float m_DeltaLongitude;
		private float m_DeltaLatitude;
		private bool m_IsBirdsView;
		private static float rr(float r)
		{
			return App.Random.Combat.GetMinMax(-r, r);
		}

		private void Init()
		{
			m_Time = 0f;
			if (m_Latitude < 27.25f && App.Random.Combat.GetF01() < BirdsViewRatio)
			{
				m_IsBirdsView = true;
				m_Longitude = App.Random.Combat.GetMinMax(-40f, 40f);
				m_Latitude = App.Random.Combat.GetMinMax(27.25f, 60f);
				m_MinDistance = 7f;
			}
			else
			{
				m_IsBirdsView = false;
				m_Longitude = App.Random.Combat.GetMinMax(-70f, 70f);
				m_Latitude = App.Random.Combat.GetMinMax(-5.5f, 9.5f);
				m_MinDistance = 5f;
			}

			UnityEngine.Vector2 circle = App.Random.Combat.insideUnitCircle;
			m_DeltaLongitude = DeltaLongitudeScale * circle.x;
			m_DeltaLatitude = DeltaLatitudeScale * circle.y;
			for (int i = 0; i < 9 && IsOut(m_Longitude + m_DeltaLongitude * 1.5f, m_Latitude + m_DeltaLatitude * 1.5f); i++)
			{
				circle = App.Random.Combat.insideUnitCircle;
				m_DeltaLongitude = DeltaLongitudeScale * circle.x;
				m_DeltaLatitude = DeltaLatitudeScale * circle.y;
			}
		}

		public void ChangeCut()
		{
			if (!CombatWorld.IsRunning)
			{
				return;
			}

			m_LastViewDir = UnityEngine.Camera.main.transform.forward;
			MoveQuick = true;
			for (int i = 0; i < 10; i++)
			{
				(UnityEngine.Vector3 follow, UnityEngine.Vector3 lookAt) = GetPositionInfo();
				BaseFollow = follow;
				BaseLookAt = lookAt;
				UnityEngine.Vector3 direction = (lookAt - follow).normalized;
				if (!IsSimilarAngle(direction, m_LastViewDir))
				{
					VCam.Follow.transform.position = BaseFollow;
					VCam.LookAt.transform.position = BaseLookAt;
					if (!CheckCollision() && !CheckObstacle(0))
					{
						break;
					}
				}
			}

			m_LastViewDir = UnityEngine.Vector3.zero;
		}

		protected override void Tick()
		{
			if (Kaneko.IsNotZero(m_LastViewDir))
			{
				Init();
				return;
			}

			float deltaTime = UnityEngine.Time.unscaledDeltaTime;
			if (deltaTime > 0.05f)
			{
				deltaTime = 0.05f;
			}

			m_Time += deltaTime;
			m_Longitude += deltaTime * m_DeltaLongitude;
			m_Latitude += deltaTime * m_DeltaLatitude;
			if (m_Longitude < -65f || m_Longitude > 65f || m_Latitude > 55f || m_Latitude < -0.5f)
			{
				m_DeltaLongitude = abssub(m_DeltaLongitude, 0.2f);
				m_DeltaLatitude = abssub(m_DeltaLatitude, 0.2f);
			}

			m_Longitude = UnityEngine.Mathf.Clamp(m_Longitude, -70f, 70f);
			m_Latitude = UnityEngine.Mathf.Clamp(m_Latitude, -5.5f, 60f);
			if (m_Longitude == -70f || m_Longitude == 70f || m_Latitude == 60f || m_Latitude == -5.5f)
			{
				if (m_Time > 2f)
				{
					ChangeCut();
					return;
				}
			}

			if (m_Time > 6f)
			{
				ChangeCut();
			}

			static float abssub(float value, float sub)
			{
				if (!(value >= 0f))
				{
					return UnityEngine.Mathf.Min(value + sub, 0f);
				}

				return UnityEngine.Mathf.Max(value - sub, 0f);
			}
		}

		public override void Activate()
		{
			m_CameraLookUp = UnityEngine.Vector3.zero;
			if (m_IsBirdsView && App.MapBoundingManager.TryGetIntercect(BaseFollow, out var bounding) && App.Random.Combat.GetF01() < bounding.m_Ratio)
			{
				m_CameraLookUp = UnityEngine.Vector3.up * 0.5f;
			}
		}

		private void UpdateMove()
		{
			float deltaTime = UnityEngine.Time.unscaledDeltaTime;
			if (deltaTime > 0.05f)
			{
				deltaTime = 0.05f;
			}

			m_Time += deltaTime;
			m_Longitude += deltaTime * m_DeltaLongitude;
			m_Latitude += deltaTime * m_DeltaLatitude;
		}

		private bool Clamp()
		{
			m_Longitude = UnityEngine.Mathf.Clamp(m_Longitude, -70f, 70f);
			m_Latitude = UnityEngine.Mathf.Clamp(m_Latitude, -5.5f, 60f);
			if (m_Longitude == -70f || m_Longitude == 70f)
			{
				return true;
			}

			return m_Latitude == 60f || m_Latitude == -5.5f;
		}

		private static bool IsOut(float longitude, float latitude)
		{
			return longitude < -70f || longitude > 70f || latitude > 60f || latitude < -5.5f;
		}

		private static bool InRedZone(float longitude, float latitude)
		{
			return longitude < -65f || longitude > 65f || latitude > 55f || latitude < -0.5f;
		}

		public AutoCamera()
		{
			DeltaLongitudeScale = 6f;
			DeltaLatitudeScale = 3f;
			BirdsViewRatio = 0.15f;
		}
	}
}
