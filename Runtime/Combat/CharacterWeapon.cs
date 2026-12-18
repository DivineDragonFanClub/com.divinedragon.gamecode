using System;
using System.Runtime.InteropServices;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterWeapon : MonoBehaviour
	{
		private Character _cp;
		private const int Right = 0;
		private const int Left = 1;
		private const int NumHands = 2;
		private TrailHand[] m_Hands;
		private CompositeDisposable m_Disposables;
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

		private void Start()
		{
			CP.CallOnSetupDone(this, delegate
			{
				MyStart();
			}, null, delegate
			{
				MyLateUpdate();
			});
		}

		private void MyStart()
		{
			Transform bowTransform;
			Transform mainHandTransform;
			if (m_Hands[0].SetRootAndTipTransform(transform, "TrailRoot", "TrailTip"))
			{
				m_Hands[0].Supplier = new TrailVertexSupplier(CP, 0);
				m_Hands[0].Mesh = CP.Joint.r_wpn1_loc.GetComponentInChildren<TrailMesh>();
			}

			if (m_Hands[1].SetRootAndTipTransform(transform, "l_trail_root", "l_trail_tip"))
			{
				m_Hands[1].Supplier = new TrailVertexSupplier(CP, 1);
				m_Hands[1].Mesh = CP.Joint.l_wpn1_loc.GetComponentInChildren<TrailMesh>();
			}

			CP.Signal.Subject武器アニメ.Subscribe(delegate (Character chr)
			{
				if (CombatWorld.Instance != null && !CombatWorld.Instance.Skip.IsSkipping)
				{
					AnimationEvent playingEvent = chr.PlayingEvent;
					Play(chr, playingEvent.stringParameter, 0.13333334f);
					string stringParameter = playingEvent.stringParameter;
					if (stringParameter != null)
					{
						if (stringParameter == "Open")
						{
							chr.Sound.WeaponOpen();
						}
						else if (stringParameter == "Close")
						{
							chr.Sound.WeaponClose();
						}
					}
				}
			}).AddTo(m_Disposables);
			mainHandTransform = CP.Builder.MainHand;
			bowTransform = CP.Joint["hand01_jnt"];
			if (mainHandTransform && bowTransform)
			{
				this.LateUpdateAsObservable().SkipUntil(CP.Signal.Subject武器アニメ.Where((Character chr) => chr.PlayingEvent.stringParameter == "Open")).TakeUntil(CP.Signal.Subject武器アニメ.Where((Character chr) => chr.PlayingEvent.stringParameter == "Close")).Repeat().Subscribe(delegate
				{
					bowTransform.position = mainHandTransform.position;
				}).AddTo(m_Disposables);
			}

			CP.Signal.Subject武器放り投げる.Subscribe(delegate (Character chr)
			{
				float power = chr.PlayingEvent.floatParameter;
				chr.DoOnceOnLateUpdate(delegate
				{
					WeaponTossUtility.Toss(chr, power);
				});
			}).AddTo(m_Disposables);
			if (CP.Builder.MainWeapon)
			{
				CP.Signal.Subject発射.Subscribe(delegate (Character chr)
				{
					chr.Builder.MainWeapon.SetActive(false);
					Kaneko.DoLater(0.16666667f, delegate
					{
						chr.Builder.MainWeapon.SetActive(true);
					}).AddTo(m_Disposables);
				}).AddTo(m_Disposables);
			}
		}

		private void MyLateUpdate()
		{
			float deltaTime = CP.Timespace.DeltaTime;
			if (m_Hands[0].IsAlive)
			{
				m_Hands[0].Update(deltaTime);
			}

			if (m_Hands[1].IsAlive)
			{
				m_Hands[1].Update(deltaTime);
			}
		}

		public static void Play(Character CP, string name, float duration)
		{
			CharacterBuilder builder = CP.Builder;
			Animator animator = builder.Right?.GetComponent<Animator>();
			Animator animator2 = builder.Left?.GetComponent<Animator>();
			ani(animator);
			ani(animator2);
			void ani(Animator a)
			{
				if (a)
				{
					if (duration != 0f)
					{
						a.CrossFadeInFixedTime(name, duration);
					}
					else
					{
						a.Play(name);
					}
				}
			}
		}

		public void Stop()
		{
			if (m_Hands[0].IsAlive)
			{
				m_Hands[0].Clear();
			}

			if (m_Hands[1].IsAlive)
			{
				m_Hands[1].Clear();
			}

			Play(CP, "IdleNormal", 0f);
			m_Disposables.Dispose();
		}

		private void OnDestroy()
		{
			m_Disposables.Dispose();
		}

		public CharacterWeapon()
		{
			m_Hands = new TrailHand[2];
			m_Disposables = new CompositeDisposable();
		}
	}
}
