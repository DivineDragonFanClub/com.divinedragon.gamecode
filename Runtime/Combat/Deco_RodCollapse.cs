using App;
using UnityEngine;

namespace Combat
{
	internal sealed class Deco_RodCollapse : Deco_Rod
	{
		public override string Name
		{
			get
{return default;}		}

		public static bool IsAvailable(DecoratorArgs that)
		{
			if (Side.ToEnemyChr(that.m_Phase.AttackSide) == null || !that.m_Phase.hitType.Any(Phase.HitType.Hit))
			{
				return false;
			}

			UnitItem weapon = CombatWorld.Instance.Characters[that.m_Phase.AttackSide].GameStatus.Weapon;
			if (weapon != null && weapon.UseType == ItemData.UseTypes.Stun)
			{
				Side.ToEnemyChr(that.m_Phase.AttackSide).WillPlay(0x5a9948eb);
				return true;
			}

			return false;
		}

		public override void OnEnemyDamage_(AnimationEvent ev)
		{
			Phase phase = base.m_Phase;
			if (phase.hitType.Any(Phase.HitType.Miss | Phase.HitType.Guard))
			{
				return;
			}

			phase.DamageHash = 0x5a9948eb;
			Character enemy = Side.ToEnemyChr(m_Side);
			enemy.GameStatus.Stun();
			enemy.Effect.CreateBreak();
			enemy.DoOnceOnLateUpdate(() => WeaponTossUtility.Toss(enemy, 8f, false));
		}

		public Deco_RodCollapse()
		{
		}
	}
}
