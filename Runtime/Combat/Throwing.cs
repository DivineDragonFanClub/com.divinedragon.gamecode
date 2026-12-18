using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public abstract class Throwing : LaunchBehaviour
	{
		[SerializeField]
		private float Mass;
		[SerializeField]
		private float FlySpeed;
		[SerializeField]
		private float LocalAngularVelocity;
		[SerializeField]
		private GameObject TrailPrefab;
		[SerializeField]
		private string TrailParentNode;
		[SerializeField]
		private GameObject HitEffectPrefab;
		private bool m_ShootPassed;
		private bool m_bReached;
		private GameObject m_WeaponPrefab;
		private float m_WeaponLength;
		private Parabola m_Parabola;
		private int m_KnockoffAttack;
		public override void OnCharacterSetup(Character owner)
		{
			m_WeaponPrefab = CP.Builder[(AssetType)7].Asset as GameObject;
			if (!(m_WeaponPrefab == null))
			{
				m_Parabola = new Parabola();
				m_WeaponLength = WeaponTossUtility.GetWeaponTipOffset(owner.Builder.MainWeapon);
				UniRx.DisposableExtensions.AddTo(UniRx.ObservableExtensions.Subscribe(CP.Signal.Subject発射, delegate (Character c)
				{
					発射();
				}), m_CompositeDisposable);
			}
		}

		public override void OnEnterAttack()
		{
			RecalcFlyingTime();
		}

		public override void OnHitTimePredicted(float worldHitTime)
		{
			WorldHitTime = worldHitTime;
			float time = CombatTimespace.Time;
			if (CP.PlayingStore.HitCount > 0)
			{
				return;
			}

			m_KnockoffAttack = 0;
			m_ShootPassed = false;
			Phase phase = CP.Phase;
			if (phase.hitType.Any(Phase.HitType.Knockoff))
			{
				if (!CP.Enemy.Prefetched.HasKnockoffAttack)
				{
					phase.hitType.Change(Phase.HitType.Knockoff, Phase.HitType.Hit);
					phase.DamageHash = -0x6249a1f3;
				}
			}

			Character enemy = CP.Enemy;
			if (phase.hitType.Any(Phase.HitType.Knockoff))
			{
				CombinationHit combinationHit = new CombinationHit();
				combinationHit.Calc(enemy, worldHitTime - CombatTimespace.SmoothDeltaTime, true);
				int attackHash = combinationHit.AttackHash;
				if (attackHash == -0x740d72e4 || attackHash == -0x30a4276 || attackHash == 0x12fbdca6 || attackHash == 0x62912829 || attackHash == 0x159618bf)
				{
					m_KnockoffAttack = attackHash;
					combinationHit.PlayPerfectTiming(null, null, null);
					m_Parabola.in_EndPos = CalcAimPosition(enemy, m_KnockoffAttack);
					m_Parabola.RecalcInitialVelocity(m_Parabola.out_FlyingTime);
				}
				else
				{
					phase.hitType.Change(Phase.HitType.Knockoff, Phase.HitType.Hit);
				}
			}

			CP.WorldHitDir = m_Parabola.out_WorldHitDir;
			if (CP.IKAim)
			{
				CP.IKAim.Parabola = m_Parabola;
			}

			m_bReached = false;
			Character grandew = CP.Grandew;
			if (grandew && phase.hitType.Any((Phase.HitType)0x10c))
			{
				System.IDisposable impactSubscription = UniRx.ObservableExtensions.Subscribe<Character>(UniRx.Observable.FirstOrDefault<Character>(grandew.Observable.OnImpactAdjusted), _ => OnReached());
				UniRx.DisposableExtensions.AddTo<System.IDisposable>(impactSubscription, m_CompositeDisposable);
				grandew.Timespace.SetImpactAdjust(worldHitTime);
			}

			System.IDisposable delaySubscription = Kaneko.DoLater(worldHitTime - time, () => OnReached());
			UniRx.DisposableExtensions.AddTo<System.IDisposable>(delaySubscription, m_CompositeDisposable);
			MakeAvoidObserver(CP, worldHitTime - time);
		}

		private void OnReached()
		{
			if (!m_bReached)
			{
				m_bReached = true;
				Phase phase = CP.Phase;
				if (!m_ShootPassed)
				{
					発射();
				}

				if (!(WeaponInstance == null))
				{
					WeaponInstance.layer = Layer.Shift.ArrowsAfterHit;
					FlyingHitReaction(phase);
					CP.Signal.命中(null);
				}
			}
		}

		public void FlyingHitReaction(Phase phase)
		{
			Phase.HitType hitType = phase.hitType;
			if (hitType.Any(Phase.HitType.Hit))
			{
				OnHit();
			}
			else if (!hitType.Any(Phase.HitType.Miss | Phase.HitType.Parry))
			{
				if (hitType.Any(Phase.HitType.Guard系))
				{
					OnGuard();
				}
				else if (hitType.Any(Phase.HitType.Knockoff))
				{
					OnKnockoff();
				}
			}
		}

		private void OnHit()
		{
			if (WeaponInstance == null)
			{
				return;
			}

			Character enemy = CP.Enemy;
			if (enemy == null)
			{
				return;
			}

			WeaponInstance.transform.position = enemy.Joint.lookAt_loc_position - m_Parabola.WorldCentroidOffset;
			if (HitEffectPrefab)
			{
				GameObject effect = enemy.Effect.Create(HitEffectPrefab, null);
				if (effect)
				{
					effect.transform.position = WeaponInstance.transform.position;
				}
			}

			WeaponFlying flying = WeaponInstance.GetComponent<WeaponFlying>();
			if (flying)
			{
				flying.HitAndDelete();
			}

			WeaponInstance = null;
		}

		private void OnMiss()
		{
			return;
		}

		private void OnGuard()
		{
			if (!(WeaponInstance == null))
			{
				WeaponFlying flying = WeaponInstance.GetComponent<WeaponFlying>();
				if (flying)
				{
					flying.Drop();
				}
			}
		}

		private void OnKnockoff()
		{
			Vector3 direction = default;
			if (!(WeaponInstance == null))
			{
				direction = CP.transform.TransformDirection(CP.PlayingStore.LocalHitDir);
				WeaponFlying flying = WeaponInstance.GetComponent<WeaponFlying>();
				if (!(flying == null))
				{
					flying.Knockoff(direction);
					EffectCatalog.Create("Hit_Guard_Weapon_00", m_Parabola.in_EndPos, -m_Parabola.out_WorldHitDir);
					App.GameSound.PostEvent("Damage_N", null);
				}
			}
		}

		private void 発射()
		{
			if (m_ShootPassed == false)
			{
				m_ShootPassed = true;
				Character enemy = CP.Enemy;
				m_Parabola.in_StartPos = CP.transform.TransformPoint(CP.PlayingStore.LocalShootPos);
				m_Parabola.in_EndPos = CalcAimPosition(enemy, m_KnockoffAttack) - m_Parabola.WorldCentroidOffset;
				m_Parabola.RecalcInitialVelocity(WorldHitTime - CombatTimespace.Time);
				m_Parabola.in_EndPos = m_Parabola.in_EndPos + m_Parabola.WorldCentroidOffset;
				if (m_WeaponPrefab)
				{
					WeaponInstance = UnityEngine.Object.Instantiate<UnityEngine.GameObject>(m_WeaponPrefab);
				}
				else
				{
					WeaponInstance = new UnityEngine.GameObject();
				}

				WeaponFlying weaponFlying = WeaponInstance.AddComponent<WeaponFlying>();
				if (weaponFlying)
				{
					weaponFlying.Initialize(CP, m_Parabola, LocalAngularVelocity);
					weaponFlying.AttachTrailEffect(TrailPrefab, TrailParentNode);
				}

				WeaponInstance.layer = Layer.Shift.ArrowsBeforeHit;
				if (!CP.Record.CombatStyle.Any(CombatStyle.Crosscut))
				{
					Phase phase = CP.Phase;
					if (phase != null && phase.hitType.Any(Phase.HitType.Miss))
					{
						WeaponInstance.layer = Layer.Shift.ArrowsAfterHit;
					}
				}

				CP.Sound.Shoot();
			}
		}

		private Vector3 CalcAimPosition(Character enemy, int knockoffAttack)
		{
			if (enemy == null)
			{
				return CP.transform.position + CP.transform.forward * 5f;
			}

			if (knockoffAttack != 0)
			{
				PrefetchedSignal signal = enemy.Prefetched[knockoffAttack];
				if (signal.IsKnockable)
				{
					return enemy.transform.TransformPoint(signal.LocalHitPos);
				}
			}

			return enemy.Joint.lookAt_loc_position;
		}

		public override void RecalcFlyingTime()
		{
			Character chr = CP;
			PrefetchedSignal signal = chr.PlayingStore;
			if (!RuntimeAnimUtil.IsAttack(signal.StateHash))
			{
				Phase phase = chr.Phase;
				int hash;
				if (chr.Side == phase.AttackSide)
				{
					hash = phase.AttackHash;
				}
				else
				{
					hash = 0x12fbdca6;
				}

				signal = chr.Prefetched[hash];
			}

			FXZ playEnd = chr.PlayEndWorldPos;
			Vector3 startPos = chr.ToXHZ(playEnd);
			Quaternion rotation = chr.transform.rotation;
			TR tr = new TR(startPos, rotation);
			if (m_Parabola == null)
			{
				m_Parabola = new Parabola();
			}

			m_Parabola.in_Mass = Mass;
			m_Parabola.in_WeaponLength = m_WeaponLength * 0.5f;
			m_Parabola.in_Speed = Parabola.Kmph_mps(FlySpeed);
			m_Parabola.in_StartPos = tr.TransformPoint(signal.LocalShootPos);
			m_Parabola.in_EndPos = CalcAimPosition(chr.Enemy, 0);
			m_Parabola.Calculate();
			FlyingTime = m_Parabola.out_FlyingTime;
		}

		protected Throwing()
		{
			Mass = 1f;
			FlySpeed = 150f;
		}
	}
}
