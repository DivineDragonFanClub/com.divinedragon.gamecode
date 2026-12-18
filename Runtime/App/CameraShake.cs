using Combat;
using UnityEngine;

namespace App
{
	public abstract class CameraShake : MonoBehaviour
	{
		[SerializeField]
		private float m_Delay;
		private float m_Time;
		[SerializeField]
		private float m_Magnitude = 1f;
		private void OnEnable()
		{
			m_Time = m_Delay;
		}

		private void Update()
		{
			if (!(m_Time >= 0f))
			{
				return;
			}

			m_Time = Mathf.Max(m_Time - GameTime.DeltaTime, 0f);
			if (m_Time == 0f)
			{
				if (!GameSkip.IsBlackOut() && SingletonMonoBehaviour<CameraManager>.Instance != null)
				{
					SingletonMonoBehaviour<CameraManager>.Instance.StartShake(m_Magnitude, transform.position, false);
				}

				m_Time = -1f;
			}
		}

		protected CameraShake()
		{
		}
	}
}
