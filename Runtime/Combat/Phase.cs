using System;

namespace Combat
{
	public sealed class Phase
	{
		public enum Kind
		{
			Unknown,
			Attack
		}

		[Flags]
		public enum HitType
		{
			Critical = 1,
			Miss = 2,
			Guard = 4,
			Hit = 8,
			Parry = 0x10,
			Knockoff = 0x40,
			Heal = 0x80,
			ChainGuard = 0x100,
			DualGuard = 0x200,
			HitStop有 = 0x10C,
			Guard系 = 0x104,
			Miss系 = 0x52
		}

		[Flags]
		public enum Detail
		{
			FirstAttack = 1,
			LastAttack = 2,
			Rush = 4,
			Efficacy = 8,
			EngageAttack = 0x10,
			Break = 0x20,
			Smash = 0x40,
			StandingDie = 0x80,
			DamageDisplayed = 0x100,
			ChainAtk = 0x1000,
			ChainAtk2 = 0x2000,
			ChainGrd1 = 0x4000,
			ChainGrd2 = 0x8000,
			ChainGrd3 = 0x10000,
			ChainGrd4 = 0x20000,
			ChainGrd = 0x3C000
		}

		public static Phase Null { get; }
		public Phase Prev { get; private set; }
		public Phase Next { get; private set; }

		public Kind kind;
		public HitType hitType;
		public Detail detail;
		public int AttackSide;
		public int AttackHash;
		public int DamageHash;
		public SkillStack Skills;
		public Decorators Decorators;
		public int[] MaxHP;
		public int[] HP;
		public int[] Damage;
		public int[] EngageCount;
		public bool IsStandingDie
		{
			get
			{
				return detail.Any(Detail.StandingDie);
			}
		}

		public bool IsCritical
		{
			get
			{
				return hitType.Any(HitType.Critical);
			}
		}

		public int DamageSide
		{
			get
			{
				return Side.ToEnemy(AttackSide);
			}
		}

		public float DamageRatio
		{
			get
			{
				int side = Side.ToEnemy(AttackSide);
				if (MaxHP[side] == 0)
				{
					return 0f;
				}

				if (hitType.Any(HitType.Critical))
				{
					return 1f;
				}

				return (float)Damage[side] / (float)MaxHP[side];
			}

			set
			{
				int side = Side.ToEnemy(AttackSide);
				Damage[side] = (int)((float)MaxHP[side] * value);
			}
		}

		public int DamageEffectLevel
		{
			get
			{
				float damageRatio = DamageRatio;
				if (damageRatio < 1f / 3f)
				{
					return 0;
				}

				if (damageRatio < 2f / 3f)
				{
					return 1;
				}

				return 2;
			}
		}

		public bool IsDamageHigh
		{
			get
			{
				if (!hitType.Any(HitType.Hit))
				{
					return false;
				}

				int side = Side.ToEnemy(AttackSide);
				if (HP[side] < 1 && MaxHP[side] > 0)
				{
					return false;
				}

				if (AttackHash == -0x530f334a)
				{
					return true;
				}

				if (detail.Any(Detail.EngageAttack | Detail.Break | Detail.Smash))
				{
					return true;
				}

				side = Side.ToEnemy(AttackSide);
				return Damage[side] >= MaxHP[side] >> 1;
			}
		}

		public bool IsComboToNext
		{
			get
			{
				if (Next != null)
				{
					return AttackSide == Next.AttackSide;
				}

				return false;
			}
		}

		public bool IsFirstAttack
		{
			get
			{
				return detail.Any(Detail.FirstAttack);
			}
		}

		public bool IsLastAttack
		{
			get
			{
				return detail.Any(Detail.LastAttack);
			}
		}

		public bool IsPlayerSideAttack
		{
			get
			{
				return Side.IsPlayerSide(AttackSide);
			}
		}

		public bool IsEnemySideAttack
		{
			get
			{
				return Side.IsEnemySide(AttackSide);
			}
		}

		public Character Attacker
		{
			get
			{
				CombatWorld instance = CombatWorld.Instance;
				if (instance == null)
				{
					return null;
				}

				return instance.Characters[AttackSide];
			}
		}

		public Character Damager
		{
			get
			{
				CombatWorld instance = CombatWorld.Instance;
				if (instance == null)
				{
					return null;
				}

				return instance.Characters[Side.ToEnemy(AttackSide)];
			}
		}

		public int ChainAttackCount
		{
			get
			{
				if (!detail.Any(Detail.ChainAtk))
				{
					return 0;
				}

				if (Prev != null)
				{
					return Prev.ChainAttackCount + (hitType.Any(HitType.Hit) ? 1 : 0);
				}

				return 1;
			}
		}

		public void MakePair(Phase prev)
		{
			if (prev != null)
			{
				prev.Next = this;
			}

			Prev = prev;
		}

		public int GetGuardSide()
		{
			int side = Side.IsEnemySide(AttackSide) ? 6 : 7;
			if (detail.Any(Detail.ChainGrd1))
			{
				return side;
			}

			if (detail.Any(Detail.ChainGrd2))
			{
				return side + 2;
			}

			if (detail.Any(Detail.ChainGrd3))
			{
				return side + 4;
			}

			if (detail.Any(Detail.ChainGrd4))
			{
				return side + 6;
			}

			return -1;
		}

		public bool IsDeadSomeone()
		{
			return FindDieSide() >= 0;
		}

		public int FindDieSide()
		{
			for (int i = 0; i < HP.Length; i++)
			{
				if (HP[i] < 1 && MaxHP[i] > 0)
				{
					return i;
				}
			}

			return -1;
		}

		public bool IsDeadDamager()
		{
			int side = Side.ToEnemy(AttackSide);
			if (HP[side] > 0)
			{
				return false;
			}

			return MaxHP[side] > 0;
		}

		public bool IsDead(int side)
		{
			if (HP[side] > 0)
			{
				return false;
			}

			return MaxHP[side] > 0;
		}

		public bool IsSelfDamage()
		{
			int side = AttackSide;
			if (MaxHP[side] < 1)
			{
				return false;
			}

			return Damage[side] > 0;
		}

		public bool IsSuicide()
		{
			int side = AttackSide;
			if (MaxHP[side] < 1)
			{
				return false;
			}

			return HP[side] < 1;
		}

		public bool IsHeal()
		{
			return hitType.Any(HitType.Heal);
		}

		public Phase()
		{
			MaxHP = new int[14];
			HP = new int[14];
			Damage = new int[14];
			EngageCount = new int[14];
		}

		static Phase()
		{
			Null = new Phase
			{
				kind = Kind.Attack,
				hitType = HitType.Miss,
				detail = Detail.FirstAttack | Detail.LastAttack,
				AttackSide = 0,
				AttackHash = 0x12fbdca6,
				DamageHash = 0x7a0e730a
			};
		}
	}
}
