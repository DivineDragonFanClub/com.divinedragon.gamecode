using System;

namespace Combat
{
	internal sealed class FSMBuilderRod : FSMBuilder
	{
		protected override void Build()
		{
			Phase phase = FirstAttackPhase;
			Character character = CombatWorld.Instance.Characters[phase.AttackSide];
			Character enemy = character.Enemy;
			SetIdle(character);
			SetIdle(enemy);
			FSMAdd_WaitForTransitionCamera(0.8f);
			character.FSM.StateList.AddLast(new ActionEnableSkip());
			if (CombatWorld.Instance.Record.PassiveSkills.IsNotNull())
			{
				character.FSM.StateList.AddLast(new ActionWaitTime(character, 0.016666668f));
				FSMAdd_SyncEveryone(false);
			}

			character.FSM.StateList.AddLast(new ActionWaitAttackRight(character, phase));
			character.FSM.StateList.AddLast(new ActionAttack(character, phase, 999f));
			character.FSM.StateList.AddLast(new ActionDisableSkip());
			App.BattleCalculator calculator = CombatWorld.Instance.Record.Calculator;
			if (calculator != null && calculator.IsMultiBattle())
			{
				character.FSM.StateList.AddLast(new ActionInvoke(() => App.Fade.FadeOut(App.Fade.Layer.Combat, 0.125f)));
				character.FSM.StateList.AddLast(new ActionWaitTime(character, 0.125f));
			}

			static void SetIdle(Character c)
			{
				if (c == null)
				{
					return;
				}

				bool isDying = c.GameStatus.IsDying;
				c.FSM.StateList.AddLast(new ActionInvoke(isDying ? (Action)(() => c.PlayDyingInstant()) : (() => c.PlayIdleNormalInstant())));
			}
		}

		public override void BuildSkipover()
		{
		}

		public FSMBuilderRod()
		{
		}
	}
}
