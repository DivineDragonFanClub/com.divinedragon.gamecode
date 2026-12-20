using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class HitStop : IDisposable
	{
		private AnimationCurve m_HitStopSpeedCurve;
		public float RemainingTime { get; private set; }
		public float Speed { get; private set; }

		private float m_NormalizedScale;
		private float m_LastSpeed;
		private bool m_bHitStopEndCalled;
		private float m_HitStopStart;
		public bool IsRunning
		{
			get
			{
				return 0f < RemainingTime;
			}
		}

		public HitStop(AnimationCurve hitStopSpeedCurve)
		{
			m_HitStopSpeedCurve = hitStopSpeedCurve;
			RemainingTime = 0f;
			Speed = 1f;
			m_NormalizedScale = 1f;
			m_bHitStopEndCalled = false;
		}

		public void Dispose()
		{
			RemainingTime = 0f;
			Speed = 1f;
			m_NormalizedScale = 1f;
			m_bHitStopEndCalled = false;
		}

		public void Start(float time)
		{
			if (time == 0f)
			{
				CombatWorld instance = CombatWorld.Instance;
				if ((object)instance != null)
				{
					instance.Observable.OnHitstopEnd.OnNext(Unit.Default);
				}
			}
			else if (RemainingTime < time)
			{
				RemainingTime = time;
				m_NormalizedScale = 1f / time;
				m_HitStopStart = Time.unscaledTime;
				m_bHitStopEndCalled = false;
			}
		}

		public void Update()
		{
			float remainingTime = RemainingTime;
			float speed = 1f;
			Speed = 1f;
			if (0f < remainingTime)
			{
				remainingTime -= Time.deltaTime;
				RemainingTime = remainingTime;
				if (remainingTime < 0f)
				{
					Resume();
					remainingTime = 0f;
					RemainingTime = 0f;
				}

				speed = Mathf.Clamp01(m_HitStopSpeedCurve.Evaluate(1f - remainingTime * m_NormalizedScale));
				float lastSpeed = m_LastSpeed;
				Speed = speed;
				if (speed > 0.1f && lastSpeed <= 0.1f)
				{
					Resume();
					speed = Speed;
				}
			}

			m_LastSpeed = speed;
		}

		private void Resume()
		{
			if (!m_bHitStopEndCalled)
			{
				m_bHitStopEndCalled = true;
				CombatWorld instance = CombatWorld.Instance;
				if ((object)instance != null)
				{
					instance.Observable.OnHitstopEnd.OnNext(Unit.Default);
				}
			}
		}
	}
}
