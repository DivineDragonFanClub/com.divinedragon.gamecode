using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UniRx;

namespace Combat
{
	internal sealed class CombinationHit
	{
		public int AttackHash { get; private set; }
		public PlayFlags PlayFlags { get; private set; }
		public float WaitTimeToAttack { get; private set; }
		public float PlaybackRate { get; private set; }
		public float WorldHitTime { get; private set; }
		public Character CP { get; private set; }
		public float AnimStartTime { get; private set; }
		public float AnimHitTime { get; private set; }

		private static readonly int[] attackHashes = new int[5]
		{
			Hash.Attack1,
			Hash.Attack2,
			Hash.Attack3,
			Hash.Attack4,
			Hash.Attack5
		};
		public bool Calc(Character sideAttacker, float worldHitTime, bool isKnockoff)
		{
			CP = sideAttacker;
			WorldHitTime = worldHitTime;
			float time = CombatTimespace.Time;
			if (time <= 0f)
			{
				time = UnityEngine.Time.timeSinceLevelLoad;
			}

			if (worldHitTime - time <= 0f)
			{
				return false;
			}

			PlayFlags = PlayFlags.ConstantSpeedPlayback;
			List<PrefetchedSignal> list = ListPossibleAttack(isKnockoff);
			float flyingTime = 0f;
			if (CP.WeaponStyle == WeaponStyle.Magic || CP.WeaponStyle == WeaponStyle.Shoot)
			{
				LaunchBehaviour launcher = CP.Launcher;
				if (launcher != null)
				{
					flyingTime = launcher.FlyingTime;
				}
			}

			float remainTime = worldHitTime - time - flyingTime;
			PrefetchedSignal signal = SelectAttack(list, CP.Launcher as Magic, remainTime);
			float animTime = AnimHitTime - AnimStartTime;
			float rate = animTime / remainTime;
			AttackHash = signal.StateHash;
			PlaybackRate = rate;
			float wait;
			if (1f <= rate)
			{
				wait = 0f;
			}
			else
			{
				wait = remainTime - animTime;
				PlaybackRate = 1f;
			}

			WaitTimeToAttack = wait;
			return true;
		}

		private List<PrefetchedSignal> ListPossibleAttack(bool isKnockoff)
		{
			List<PrefetchedSignal> list = new List<PrefetchedSignal>();
			PrefetchedSignal first = null;
			if (isKnockoff)
			{
				for (int i = 0; i < attackHashes.Length; i++)
				{
					PrefetchedSignal signal = CP.Prefetched[attackHashes[i]];
					if (!signal.IsNull())
					{
						if (first == null)
						{
							first = signal;
						}

						if (signal.IsKnockable)
						{
							list.Add(signal);
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < attackHashes.Length; j++)
				{
					PrefetchedSignal signal2 = CP.Prefetched[attackHashes[j]];
					if (!signal2.IsNull())
					{
						if (first == null)
						{
							first = signal2;
						}

						list.Add(signal2);
					}
				}
			}

			if (list.Count == 0)
			{
				if (first == null)
				{
					first = CP.Prefetched[Hash.Idle];
				}

				list.Add(first);
			}

			return list;
		}

		private PrefetchedSignal SelectAttack(List<PrefetchedSignal> list, Magic magic, float remainTime)
		{
			foreach (PrefetchedSignal item in list)
			{
				item.Score = GetHitOrShootOrMagicHitTime(item);
			}

			list.Sort((PrefetchedSignal A, PrefetchedSignal B) => (A.Score < B.Score) ? 1 : (-1));
			PlayFlags |= PlayFlags.PlayFromForwardCancel;
			foreach (PrefetchedSignal item2 in list)
			{
				if (item2 == list[0] && App.Random.Combat.GetF01() < 0.3f)
				{
					continue;
				}

				AnimStartTime = item2.ForwardCancel;
				AnimHitTime = item2.Score;
				if (!(remainTime <= AnimHitTime - AnimStartTime))
				{
					return item2;
				}
			}

			PlayFlags |= PlayFlags.PlayFromRushForwardCancel;
			foreach (PrefetchedSignal item3 in list)
			{
				if (item3.ForwardCancel == item3.RushForwardCancel)
				{
					continue;
				}

				AnimStartTime = item3.RushForwardCancel;
				AnimHitTime = item3.Score;
				if (!(remainTime <= AnimHitTime - AnimStartTime))
				{
					return item3;
				}
			}

			PrefetchedSignal last = list[list.Count - 1];
			AnimStartTime = last.RushForwardCancel;
			AnimHitTime = last.Score;
			return last;
			float GetHitOrShootOrMagicHitTime(PrefetchedSignal store)
			{
				float hitTime = store.HitOrShootTime;
				if (hitTime <= 0f)
				{
					hitTime = 0f;
					if (!(magic == null))
					{
						(UnityEngine.AnimationEvent, MagicSignal) pair = HitPredictor.FindMagicSignalPair(store, magic);
						if (pair.Item1 != null && pair.Item2 != null)
						{
							hitTime = pair.Item1.time + pair.Item2.Time;
						}
					}
				}

				return hitTime;
			}
		}

		public void PlayPerfectTiming([Optional] CompositeDisposable cd, [Optional] Action onPlayFunc, [Optional] Action<Character> onHitFunc)
		{
			Action<Character> onHit = (Character chr) =>
			{
				onHitFunc(CP);
			};
			float waitTime = WaitTimeToAttack;
			if (waitTime <= 0f)
			{
				CP.Play(AttackHash, PlayFlags, -1f, -1f);
				CP.Timespace.PerAnimationPlaybackRate = PlaybackRate;
				CP.Turn.TurnToEnemy();
				if (onPlayFunc != null)
				{
					onPlayFunc();
				}
			}
			else
			{
				Kaneko.DoLater(waitTime, delegate
				{
					if (CP == null)
					{
						return;
					}

					CombatWorld instance = CombatWorld.Instance;
					if (instance && !instance.Skip.IsWaiting)
					{
						return;
					}

					CP.Play(AttackHash, PlayFlags, -1f, -1f);
					CP.Timespace.PerAnimationPlaybackRate = PlaybackRate;
					CP.Turn.TurnToEnemy();
					if (onPlayFunc != null)
					{
						onPlayFunc();
					}
				});
			}

			if (onHitFunc != null)
			{
				CP.Signal.Subject命中.FirstOrDefault().Subscribe(onHit).AddTo(cd);
			}
		}

		public CombinationHit()
		{
			PlaybackRate = 1f;
		}
	}
}
