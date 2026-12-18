using System;
using UnityEngine;

namespace Combat
{
	public class EvasionSpeed : IDisposable
	{
		private AnimationCurve m_EvasionSpeedCurve;
		private float t;
		public float Speed
		{
			get
			{
				if (t < 1f)
				{
					return m_EvasionSpeedCurve.Evaluate(t);
				}

				return 1f;
			}
		}

		public EvasionSpeed(AnimationCurve curve)
		{
			t = 1f;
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
