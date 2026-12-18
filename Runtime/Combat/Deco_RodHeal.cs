using App;
using UnityEngine;

namespace Combat
{
	internal sealed class Deco_RodHeal : Deco_Rod
	{
		public override string Name
		{
			get
{return default;}		}

		public static bool IsAvailable(DecoratorArgs that)
		{
			Character character = CombatWorld.Instance.Characters[that.m_Phase.AttackSide];
			Character enemy = character.Enemy;
			if (enemy == null)
			{
				return false;
			}

			if (!CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Dance))
			{
				UnitItem weapon = character.GameStatus.Weapon;
				if (weapon == null)
				{
					return false;
				}

				if (weapon.Kind != ItemData.Kinds.Rod)
				{
					return false;
				}

				if (weapon.RodType != ItemData.RodTypes.Heal)
				{
					return false;
				}
			}

			if (!enemy.Builder.Appearance.AnimSet.HasWinAsStandingDie)
			{
				enemy.WillPlay(0x2e14b7ef);
			}

			enemy.WillNotPlay(2);
			return true;
		}

		public override void OnEnemyDamage_(AnimationEvent ev)
		{
			Character character = Side.ToEnemyChr(m_Side);
			int hash = 0x2e14b7ef;
			if (!character.Builder.Appearance.AnimSet.Has(hash))
			{
				hash = 0;
			}

			m_Phase.DamageHash = hash;
			string eventName = "V_Wideuse_13";
			if (CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Dance))
			{
				string text = null;
				if (character.GameStatus != null && character.GameStatus.Unit != null)
				{
					text = character.GameStatus.Unit.Pid;
				}

				if (text == null)
				{
					text = "";
				}

				if (!text.Contains("ラピス"))
				{
					eventName = "V_Thanks_Dance";
				}
			}
			else if (!UseWideuse13())
			{
				eventName = "V_Thanks";
			}

			character.Sound.PlayVoice(eventName);
		}

		private bool UseWideuse13()
		{
			CharacterGameStatus gameStatus = CombatWorld.Instance.Characters[m_Side].GameStatus;
			UnitItem unitItem = null;
			if (gameStatus != null)
			{
				unitItem = gameStatus.Weapon;
			}

			if (!(unitItem == null) && unitItem.Index != 0 && unitItem.Iid.Contains("祝福"))
			{
				CharacterGameStatus enemyStatus = Side.ToEnemyChr(m_Side).GameStatus;
				string text = null;
				if (enemyStatus != null && enemyStatus.Unit != null)
				{
					text = enemyStatus.Unit.Pid;
				}

				if (text == null)
				{
					text = "";
				}

				if (text.Contains("ラピス") || text.Contains("リンデン") || text.Contains("アンナ"))
				{
					return true;
				}
			}

			return false;
		}

		public Deco_RodHeal()
		{
		}
	}
}
