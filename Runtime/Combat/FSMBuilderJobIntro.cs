using System;

namespace Combat
{
	internal sealed class FSMBuilderJobIntro : FSMBuilder
	{
		protected override void Build()
		{
			Character c = CombatWorld.Instance.Characters[CombatWorld.Instance.Record.IsEnemyAttack ? 1 : 0];
			c.FSM.StateList.AddLast(new ActionWaitFunc(c, (Character chr) => !CombatWorld.IsRunning));
			c.Enemy.FSM.StateList.AddLast(new ActionPlay(c.Enemy, -604752631, false, 10f));
			c.FSM.StateList.AddLast(new ActionInvoke(() =>
			{
				c.FSM.AddFirst(new ActionWaitTime(c, App.JobIntroSequence.ReadyTime2));
				c.FSM.AddFirst(new ActionInvoke(() => c.Play(-604752631)));
				c.FSM.AddFirst(new ActionWaitTime(c, App.JobIntroSequence.ReadyTime1));
				c.FSM.AddFirst(new ActionInvoke(null));
			}));
			c.WillPlay(-604752631);
			if (CombatWorld.Instance.Record.PhaseArray.Count < 2)
			{
				c.FSM.StateList.AddLast(new ActionCamera(CameraSituation.LevelUp, false));
			}

			if (CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.DragonChange))
			{
				c.FSM.StateList.AddLast(new ActionTransform(true, false));
			}

			foreach (Phase phase in CombatWorld.Instance.Record.PhaseArray)
			{
				AddAttack(phase);
			}

			c.FSM.StateList.AddLast(new ActionWaitTime(c, 1f));
			c.FSM.StateList.AddLast(new ActionInvoke(() =>
			{
				CombatWorld.Instance.Record.Location.Locate(chrs, LocationParams.LocateStyle.None);
				c?.IKFoot?.DeactivateIfHorse();
			}));
			c.FSM.StateList.AddLast(new ActionCamera(CameraSituation.CombatEnd, false));
			c.FSM.StateList.AddLast(new ActionInvoke(() => c.Sound.PlayWinVoice()));
			c.FSM.StateList.AddLast(new ActionPlay(c, 773109743, true, -1f));
			c.FSM.StateList.AddLast(new ActionWaitTime(c, 2f));
		}

		private void AddAttack(Phase p)
		{
			Character chr = chrs[p.AttackSide];
			chr.FSM.StateList.AddLast(new ActionWaitAttackRight(chr, p));
			chr.FSM.StateList.AddLast(new ActionAttack(chr, p, 999f));
		}

		public FSMBuilderJobIntro()
		{
		}
	}
}
