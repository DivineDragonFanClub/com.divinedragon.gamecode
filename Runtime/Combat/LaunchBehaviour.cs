using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public abstract class LaunchBehaviour : MonoBehaviour
	{
		private Character _cp;
		public GameObject WeaponInstance { get; protected set; }
		public float FlyingTime { get; protected set; }
		public float WorldHitTime { get; protected set; }

		protected CompositeDisposable m_CompositeDisposable;
		protected Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponentInParent<Character>();
				}

				return _cp;
			}
		}

		public abstract void OnCharacterSetup(Character owner);
		public abstract void OnEnterAttack();
		public abstract void OnHitTimePredicted(float worldHitTime);
		public abstract void RecalcFlyingTime();
		public void Stop()
		{
			m_CompositeDisposable.Dispose();
			if (WeaponInstance)
			{
				WeaponInstance.Destroy();
				WeaponInstance = null;
			}
		}

		private void OnDestroy()
		{
			Stop();
		}

		public void MakeAvoidObserver(Character chr, float timeToHit)
		{
			if (chr == null)
			{
				return;
			}

			Phase phase = chr.Phase;
			if (phase == null || phase.hitType.Any(Phase.HitType.Heal))
			{
				return;
			}

			Character enemy = chr.Enemy;
			if (enemy == null)
			{
				return;
			}

			float delayTime = timeToHit + -0.2f;
			if (delayTime <= 0f)
			{
				delayTime = 0f;
			}

			if (chr)
			{
				Kaneko.DoLater(delayTime, delegate
				{
					if (chr)
					{
						chr.PlayingEvent = null;
						chr.Signal.Subject相手回避.OnNext(chr);
					}
				}).AddTo(m_CompositeDisposable);
			}

			if (enemy)
			{
				float delayTime2 = delayTime + -0.13333334f;
				if (delayTime2 <= 0f)
				{
					delayTime2 = 0f;
				}

				Kaneko.DoLater(delayTime2, delegate
				{
					if (chr)
					{
						chr.PlayingEvent = null;
						chr.Signal.Subject相手動作.OnNext(chr);
					}
				}).AddTo(m_CompositeDisposable);
			}
		}

		protected LaunchBehaviour()
		{
			m_CompositeDisposable = new CompositeDisposable();
		}
	}
}
