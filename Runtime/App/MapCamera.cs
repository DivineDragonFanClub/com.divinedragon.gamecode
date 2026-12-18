using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class MapCamera : SingletonClass<MapCamera>
	{
		private class InterpolatorShake
		{
			private float m_Time;
			private float m_Magnitude;
			private Vector3 m_Offset;
			public Vector3 Offset
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_Offset;
				}
			}

			public void Run(float time, float magnitude)
			{
				if (Fade.IsFadeOut())
				{
					return;
				}

				m_Time = time;
				m_Magnitude = magnitude;
			}

			public void Tick()
			{
				Vector3 offset = Vector3.zero;
				if (0f < m_Time)
				{
					if (Fade.IsFadeOut())
					{
						m_Time = 0f;
						m_Magnitude = 0f;
					}
					else
					{
						m_Time = UnityEngine.Mathf.Max(m_Time - GameTime.DeltaTime, 0f);
						offset.x += Random.System.GetMinMax(-m_Magnitude, m_Magnitude);
						offset.y += Random.System.GetMinMax(-m_Magnitude, m_Magnitude);
						offset.z += Random.System.GetMinMax(-m_Magnitude, m_Magnitude);
					}
				}

				m_Offset = offset;
			}

			public InterpolatorShake()
			{
				m_Offset = Vector3.zero;
			}
		}

		private InterpolatorVector3 m_Position;
		private InterpolatorVector3 m_Rotation;
		private InterpolatorFloat m_Distance;
		private InterpolatorShake m_EffectShake;
		private InterpolatorShake m_ActionShake;
		private float m_Fov;

		public static Camera GetCamera()
		{
			if (SingletonMonoBehaviour<BmapCamera>.Instance)
			{
				return SingletonMonoBehaviour<BmapCamera>.Instance.GetCamera();
			}

			return Camera.main;
		}

		public static void EffectShake(float time, float magnitude)
		{
			if (Instance != null)
			{
				Instance.m_EffectShake.Run(time, magnitude);
			}
		}

		protected override void OnUpdate()
		{
			if (IsBind())
			{
				return;
			}

			m_Position.Tick();
			m_Rotation.Tick();
			m_Distance.Tick();
			m_ActionShake.Tick();
			m_EffectShake.Tick();
			Commit(null);
		}

		private void Commit([Optional] Camera camera)
		{
			if (camera == null)
			{
				camera = GetCamera();
			}

			if (camera != null)
			{
				UnityEngine.Vector3 position = m_Position.Value;
				float x = position.x;
				float y = position.y;
				float z = position.z;
				UnityEngine.Vector3 euler = m_Rotation.Value;
				float distance = m_Distance.Value;
				if (SingletonClass<MapImage>.Instance != null)
				{
					float near = GameParam.GetFloat("マップカメラ距離近");
					float far = GameParam.GetFloat("マップカメラ距離遠");
					if (near < far)
					{
						float centerX = (float)(SingletonClass<MapImage>.Instance.PlayAreaX2 + SingletonClass<MapImage>.Instance.PlayAreaX1) * 0.5f * 5f;
						float centerZ = (float)(SingletonClass<MapImage>.Instance.PlayAreaZ2 + SingletonClass<MapImage>.Instance.PlayAreaZ1) * 0.5f * 5f;
						float pushXNear = UnityEngine.Mathf.Min(GameParam.GetFloat("マップカメラ押し出しＸ近") * 5f, centerX);
						float pushZNear = UnityEngine.Mathf.Min(GameParam.GetFloat("マップカメラ押し出しＺ近") * 5f, centerZ);
						float pushXFar = UnityEngine.Mathf.Min(GameParam.GetFloat("マップカメラ押し出しＸ遠") * 5f, centerX);
						float pushZFar = UnityEngine.Mathf.Min(GameParam.GetFloat("マップカメラ押し出しＺ遠") * 5f, centerZ);
						float rate = UnityEngine.Mathf.Clamp((distance - near) / (far - near) + 0f, 0f, 1f);
						float pushX = pushXNear + (pushXFar - pushXNear) * rate;
						float pushZ = pushZNear + (pushZFar - pushZNear) * rate;
						if (centerX <= x)
						{
							pushX = -pushX;
						}

						float diffX = centerX - x;
						if (centerX <= x)
						{
							diffX = x - centerX;
						}

						x = x + (diffX * ((x + pushX) - x)) / centerX;
						float diffZ;
						if (centerZ <= z)
						{
							pushZ = z - pushZ;
							diffZ = z - centerZ;
						}
						else
						{
							pushZ = z + pushZ;
							diffZ = centerZ - z;
						}

						z = z + (diffZ * (pushZ - z)) / centerZ;
					}
				}

				UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(euler);
				UnityEngine.Vector3 direction = rotation * new UnityEngine.Vector3(0f, 0f, 1f);
				InterpolatorShake effectShake = m_EffectShake;
				InterpolatorShake actionShake = m_ActionShake;
				float actionZ = actionShake.Offset.z;
				float actionX = actionShake.Offset.x;
				float actionY = actionShake.Offset.y;
				float effectX = effectShake.Offset.x;
				float effectY = effectShake.Offset.y;
				float effectZ = effectShake.Offset.z;
				camera.transform.rotation = rotation;
				UnityEngine.Vector3 value;
				value.y = (y - distance * direction.y) + actionY + effectY;
				value.x = actionX + (x - distance * direction.x) + effectX;
				value.z = (z - distance * direction.z) + actionZ + effectZ;
				camera.transform.position = value;
				float fov = GameParam.GetFloat("マップカメラ視野角");
				if (m_Fov != fov)
				{
					camera.fieldOfView = fov;
					m_Fov = fov;
				}
			}
		}

		public MapCamera()
		{
			m_Position = new InterpolatorVector3((Curve.Type)2, 4);
			m_Rotation = new InterpolatorVector3((Curve.Type)2, 4);
			m_Distance = new InterpolatorFloat((Curve.Type)2, 4);
			m_EffectShake = new InterpolatorShake();
			m_ActionShake = new InterpolatorShake();
		}
	}
}
