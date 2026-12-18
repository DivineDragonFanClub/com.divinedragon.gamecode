using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterTimespace : MonoBehaviour
	{
		private Character _cp;
		public float PlaybackRate { get; private set; }

		public float DefaultPlayBackRate;
		public float PerAnimationPlaybackRate { get; set; }
		public float SignalWorldTimeScale { get; private set; }

		private bool m_bImpactAdjustReserved;
		private bool m_bImpactAdjust命中信号実行;
		private bool m_bImpactAdjust連続実行防止;
		private float m_ImpactAdjustWorldTime;
		private bool IsStartCalled;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		public float DeltaTime
		{
			get
			{
				return PlaybackRate * Time.deltaTime;
			}
		}

		public float SmoothDeltaTime
		{
			get
			{
				if (Time.timeScale == 0f)
				{
					return 0f;
				}

				return PlaybackRate * Time.smoothDeltaTime;
			}
		}

		private float MotionSpeed
		{
			get
			{
				return 1f;
			}
		}

		public void ResetPerPlay()
		{
			PerAnimationPlaybackRate = 1f;
			SignalWorldTimeScale = 1f;
		}

		public void SetImpactAdjust(bool 命中先行呼び出しする)
		{
			if (CP.PlayingStore.HitCount != 0)
			{
				m_bImpactAdjustReserved = true;
				m_bImpactAdjust命中信号実行 = 命中先行呼び出しする;
				m_bImpactAdjust連続実行防止 = false;
				m_ImpactAdjustWorldTime = 0f;
			}
		}

		public void SetImpactAdjust(float time = 0f)
		{
			m_bImpactAdjustReserved = true;
			m_bImpactAdjust命中信号実行 = false;
			m_bImpactAdjust連続実行防止 = false;
			m_ImpactAdjustWorldTime = time;
		}

		private void RegisterSignalObservers()
		{
			if (CP == null)
			{
				return;
			}

			if (CP.Signal == null)
			{
				return;
			}

			UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subjectワールド時間, delegate (Character chr)
			{
				AnimationEvent playingEvent = chr.PlayingEvent;
				int targetSide = playingEvent.intParameter;
				if (SignalToWhom.IsForMe(chr, targetSide))
				{
					float scale = playingEvent.floatParameter;
					SignalWorldTimeScale = scale;
					if (WithSEGroup(chr.PlayingHash))
					{
						string eventName = ((scale != 1f) ? "Critical_World_Start" : "Critical_World_End");
						App.GameSound.PostEvent(eventName, gameObject, null);
					}
				}
			});
			static bool WithSEGroup(int hash)
			{
				return hash == -1393505098;
			}
		}

		private void MyStart()
		{
			PerAnimationPlaybackRate = 1f;
			SignalWorldTimeScale = 1f;
			RegisterSignalObservers();
		}

		public void Update()
		{
			Character character = CP;
			if ((object)character != null && !character.IsSetupDone)
			{
				return;
			}

			if (!IsStartCalled)
			{
				IsStartCalled = true;
				PerAnimationPlaybackRate = 1f;
				SignalWorldTimeScale = 1f;
				RegisterSignalObservers();
			}

			CombatWorld world = CombatWorld.Instance;
			if (world)
			{
				CombatTimespace combatTimespace = world.Timespace;
				PlaybackRate = CP.Config.DebugPlaybackRate * PerAnimationPlaybackRate * combatTimespace.HitStop.Speed * combatTimespace.SkillDisplayTimeScale;
			}
			else
			{
				PlaybackRate = DefaultPlayBackRate;
			}

			if (m_bImpactAdjustReserved)
			{
				PrefetchedSignal store = CP.PlayingStore;
				if (store.HitCount != 0)
				{
					if (!m_bImpactAdjust連続実行防止)
					{
						float clipLength = store.ClipLength;
						float delta = Time.deltaTime * PlaybackRate;
						AnimatorStateInfo stateInfo;
						if (Side.IsPairedGrandew(CP.Side))
						{
							float now = CombatTimespace.Time;
							float worldTime = m_ImpactAdjustWorldTime;
							if (worldTime == 0f || (now < worldTime && worldTime <= delta + now))
							{
								stateInfo = CP.GetAnimatorStateInfo();
								PlaybackRate *= (store.HitTime - clipLength * stateInfo.normalizedTime) / delta;
								CP.Observable.OnImpactAdjusted.OnNext(CP);
								m_bImpactAdjustReserved = false;
							}
						}
						else
						{
							stateInfo = CP.GetAnimatorStateInfo();
							if (stateInfo.fullPathHash == store.StateHash)
							{
								int count = store.HitTimesNT.Count;
								if (count > 0)
								{
									delta /= clipLength;
									float normalizedTime = stateInfo.normalizedTime;
									float nextTime = delta + normalizedTime;
									for (int i = 0; i < count; i++)
									{
										float hitTime = store.HitTimesNT[i];
										if (normalizedTime < hitTime && hitTime <= nextTime)
										{
											PlaybackRate = (hitTime - normalizedTime) / delta * PlaybackRate;
											m_bImpactAdjust連続実行防止 = true;
											if (i == count - 1)
											{
												if (m_bImpactAdjust命中信号実行)
												{
													CP.Signal.命中先行呼び出し(store.HitSignals[i]);
													Character grandew = CP.Grandew;
													if ((object)grandew != null)
													{
														grandew.Timespace.SetImpactAdjust(0f);
													}
												}

												m_bImpactAdjustReserved = false;
											}

											CP.Observable.OnImpactAdjusted.OnNext(CP);
											break;
										}
									}
								}
							}
							else
							{
								m_bImpactAdjustReserved = false;
							}
						}
					}
					else
					{
						m_bImpactAdjust連続実行防止 = false;
					}
				}
			}

			CP.SetPlaybackRate(PlaybackRate);
		}

		public static float CalcTimespanInRealtime(AnimationEvent[] events, float heavinessRate, float agilityRate, float startTime, float endTime)
		{
			return endTime - startTime;
		}

		public float CalcTimespanInRealtime(float startTime, float endTime)
		{
			return CalcTimespanInRealtime(CP.PlayingStore.Clip.events, CP.Config.HeavinessFactor, CP.Config.AgilityFactor, startTime, endTime);
		}

		public float CalcTimespanInRealtime(PrefetchedSignal store, float startTime, float endTime)
		{
			AnimationEvent[] events = store.Clip.events;
			float heavinessFactor = CP.Config.HeavinessFactor;
			float agilityFactor = CP.Config.AgilityFactor;
			return endTime - startTime;
		}

		public CharacterTimespace()
		{
			DefaultPlayBackRate = 1f;
			PerAnimationPlaybackRate = 1f;
			SignalWorldTimeScale = 1f;
		}
	}
}
