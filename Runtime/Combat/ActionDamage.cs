using UniRx;
using UnityEngine;

namespace Combat
{
	internal sealed class ActionDamage : ActionBase
	{
		private Character m_Attacker;
		private Character m_Damager;
		private AnimationEvent m_HitEv;
		public override string Name
		{
			get
			{
				return "Damage";
			}
		}

		public override bool AbortByInterrupt
		{
			get
			{
				return true;
			}
		}

		// Ghidra 0x7102BC1940: CP = damager, m_Phase = phase (the decomp passed default to the base ctor)
		public ActionDamage(Character attacker, Character damager, Phase phase, AnimationEvent ev) : base(damager, phase)
		{
			m_Attacker = attacker;
			m_Damager = damager;
			m_HitEv = ev;
			int damageHash = m_Phase.DamageHash;
			if (m_HitEv.HitIsDummy() || RuntimeAnimUtil.IsDamageSideAll(m_Phase.DamageHash))
			{
				m_Phase.DamageHash = ResolveAll(m_Phase, m_HitEv);
			}

			m_Damager.Observable.OnActionDamage.OnNext(m_HitEv);
			if (!m_HitEv.HitIsDummy() || m_Phase.detail.Any(Phase.Detail.Rush))
			{
				if (m_Phase.detail.All(Phase.Detail.LastAttack | Phase.Detail.EngageAttack) && m_Phase.Damage[m_Phase.DamageSide] == 0)
				{
					m_Phase.hitType.Change(Phase.HitType.Hit, Phase.HitType.Guard);
				}

				Observable.NextFrame().Subscribe(_ => HUDPopupGroup.DamagePopup(m_Phase)).AddToWorldDisposer();
				if (m_Phase.detail.Any(Phase.Detail.Break))
				{
					m_Damager.Effect.CreateBreak();
					m_Damager.GameStatus.Stun();
					CombatWorld.Instance.Observable.OnHitstopEnd.FirstOrDefault().Subscribe(_ => WeaponTossUtility.Toss(m_Damager)).AddToWorldDisposer(m_Damager.gameObject);
				}

				if (m_Phase.detail.Any(Phase.Detail.Smash))
				{
					m_Damager.Effect.CreateSmash();
					if (m_Phase.DamageHash == 0x5a9948eb && m_Damager.Builder.Appearance.AnimSet.CanBeSmashed)
					{
						PrefetchedSignal signal = m_Damager.Prefetched[0x5a9948eb];
						if (signal.IsNotNull())
						{
							AnimationEvent particleEv = signal.Clip.events.FindByName("地面パーティクル");
							float duration = particleEv != null ? particleEv.time : 0.35f;
							Character damagerChr = m_Damager;
							Vector3 pos = damagerChr.transform.position;
							Vector3 goal = damagerChr.ToXHZ(pos + m_Attacker.DirToEnemy2D * 8f);
							m_Damager.Move.JumpTo(goal, duration, true);
						}
					}
				}

				if (RuntimeAnimUtil.IsEvasion(m_Phase.DamageHash))
				{
					CombatWorld.Instance?.Timespace.EvasionSpeed.Start();
				}
			}

			bool? isLastBoss = CombatWorld.Instance?.Record?.CombatStyle.Any(CombatStyle.LastBoss);
			if (isLastBoss != true)
			{
				if (m_Damager.Prefetched[m_Phase.DamageHash].TransitionDuration == 0f)
				{
					m_Damager.Turn.SetDir(m_Phase.AttackHash == 0x2f234971 ? m_Attacker.AttackBeatenDir : FXZ.AtoB(m_Damager.Pos2D, m_Attacker.Joint.c_hip_jnt_position));
				}
				else
				{
					m_Damager.Turn.TurnToEnemy();
				}
			}

			m_Damager.Play(m_Phase.DamageHash, 0, -1f, -1f);
			DamageSound.Play(m_Attacker, m_Damager, m_Phase, m_HitEv);
			m_Phase.DamageHash = damageHash;
		}

		public void RunLyingWhenDie()
		{
			if (!m_HitEv.HitIsDummy() && m_Phase.IsDeadDamager())
			{
				CP.Sound.OnDie();
				int damageHash = m_Phase.DamageHash;
				if (RuntimeAnimUtil.IsDie(damageHash))
				{
					CP.IKFoot.SetActive(false);
					CP.Lying.Run(damageHash);
					Character grandew = CP.Grandew;
					if (grandew)
					{
						grandew.IKFoot.SetActive(false);
						grandew.Lying.Run(damageHash);
					}
				}
			}
		}

		private static int ResolveAll(Phase phase, AnimationEvent ev)
		{
			int damageHash = phase.DamageHash;
			if (ev.HitIsDummy())
			{
				CharacterBuilder builder = phase.Damager?.Builder;
				if (builder != null)
				{
					CharacterAppearance appearance = builder.Appearance;
					CharacterAnimset animSet = appearance?.AnimSet;
					if (animSet)
					{
						int[] candidates;
						if (RuntimeAnimUtil.IsDamage(damageHash) || RuntimeAnimUtil.IsDie(damageHash))
						{
							// Blob <PrivateImplementationDetails>.9CE72628 from global-metadata.dat (decomp printed { -0x622edd34, 0xd16b2c9, 0x5a9948eb })
							candidates = new int[3] { Hash.DamageMidB, Hash.DamageMidDU, Hash.DamageMidUD };
						}
						else
						{
							if (!RuntimeAnimUtil.IsEvasion(damageHash))
							{
								return damageHash;
							}

							// Blob <PrivateImplementationDetails>.8BB517F4 from global-metadata.dat (decomp printed { -0x6249a1f3, 4, 0x67b9636e, 0x7a0e730a })
							candidates = new int[4] { Hash.Guard, Hash.EvasionB, Hash.EvasionL, Hash.EvasionR };
						}

						return animSet.SelectInOrder(candidates);
					}
				}

				return damageHash;
			}

			if (phase.DamageHash == 2)
			{
				return MotionSelect.SuggestDamage(phase, ev);
			}

			return -0x622edd34;
		}

		public override void OnUpdate()
		{
			if (!CP.IsIdle && !App.Fade.IsFadeOut())
			{
				return;
			}

			Exit();
		}
	}
}
