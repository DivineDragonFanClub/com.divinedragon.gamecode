using UnityEngine;

namespace App
{
	public abstract class LifespanManager : MonoBehaviour
	{
		public float m_Life = 3f;
		private float m_Time;
		private void Start()
		{
			m_Time = 0f;
		}

		private void Update()
		{
			if (0f < m_Life && m_Life <= m_Time)
			{
				Object.Destroy(base.gameObject);
			}

			m_Time += GameTime.DeltaTime;
		}

		protected LifespanManager()
		{
		}
	}
}
