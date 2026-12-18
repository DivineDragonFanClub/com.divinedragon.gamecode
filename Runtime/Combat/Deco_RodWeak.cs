using App;
using UnityEngine;

namespace Combat
{
	internal sealed class Deco_RodWeak : Deco_Rod
	{
		public override string Name
		{
			get
{return default;}		}

		public static bool IsAvailable(DecoratorArgs that)
		{
			Phase phase = that.m_Phase;
			int side = phase.AttackSide;
			Character character = Side.ToEnemyChr(side);
			if (character == null)
			{
				return false;
			}

			if (!phase.hitType.Any(Phase.HitType.Hit))
			{
				return false;
			}

			Character character2 = CombatWorld.Instance.Characters[side];
			UnitItem weapon = character2.GameStatus.Weapon;
			if (weapon == null || weapon.GetData().RodType != ItemData.RodTypes.Interference)
			{
				return false;
			}

			weapon = character2.GameStatus.Weapon;
			if (weapon == null)
			{
				return false;
			}

			ItemData.UseTypes? useType = weapon.GetData().UseType;
			if (useType.HasValue && useType.GetValueOrDefault() >= ItemData.UseTypes.Freeze && useType.GetValueOrDefault() <= ItemData.UseTypes.Silence)
			{
				phase.hitType |= Phase.HitType.Heal;
				character.WillNotPlay(0x6c18e529);
				return true;
			}

			return false;
		}

		public override void OnEnemyDamage_(AnimationEvent ev)
		{
			Phase phase = m_Phase;
			Character character = Side.ToEnemyChr(m_Side);
			phase.DamageHash = 0x55694079;
			character.IdleSMB.ForceDying();
		}

		public Deco_RodWeak()
		{
		}
	}
}
