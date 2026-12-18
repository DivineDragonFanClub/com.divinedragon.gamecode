using System;
using App;
using UnityEngine;

namespace Combat
{
	internal sealed class FSMBuilderFullBullet : FSMBuilder
	{
		protected override void Build()
		{
			Phase phase = CombatWorld.Instance.Record.PhaseArray[0];
			Character character = chrs[phase.AttackSide];
			FSMAdd_WaitForTransitionCamera(ViewMode.ModeThreshold);
			character.FSM.StateList.AddLast(new ActionPlay(character, -604752631, true, -1f));
			FSMAdd_WaitForTransitionCamera(1f);
			character.FSM.StateList.AddLast(new ActionEnableSkip());
			character.FSM.StateList.AddLast(new ActionWaitAttackRight(character, phase));
			character.FSM.StateList.AddLast(new ActionAttack(character, phase, 999f));
			character.FSM.StateList.AddLast(new ActionWaitTime(character, 0.3f));
			character.FSM.StateList.AddLast(new ActionDisableSkip());
			character.FSM.StateList.AddLast(new ActionInvoke(() => Fade.FadeOut(Fade.Layer.Combat, 0.125f)));
			character.FSM.StateList.AddFirst(new ActionWaitTime(character, 0.125f));
		}

		public override void BuildSkipover()
		{
			Fade.FadeOut(Fade.Layer.Combat, new Color(0f, 0f, 0f, 1f), 0.125f);
		}

		public FSMBuilderFullBullet()
		{
		}
	}
}
