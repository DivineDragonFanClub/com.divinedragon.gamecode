using System;
using UnityEngine;

namespace Combat
{
	public class EvasionSpeed : IDisposable
	{
		private AnimationCurve m_EvasionSpeedCurve;
		private float t = 1f;
		public float Speed
		{
			get
			{
				if (t >= 1f)
				{
					return 1f;
				}

				return m_EvasionSpeedCurve.Evaluate(t);
			}
		}

		public EvasionSpeed(AnimationCurve curve)
		{
			m_EvasionSpeedCurve = curve;
		}

		public void Dispose()
		{
		}

		public void Start()
		{
			t = 0f;
		}

		public void Update()
		{
			t += Time.deltaTime;
		}
	}
}
