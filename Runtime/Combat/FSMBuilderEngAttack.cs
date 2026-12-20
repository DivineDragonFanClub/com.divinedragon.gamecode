using System;

namespace Combat
{
	internal sealed class FSMBuilderEngAttack : FSMBuilderStandard
	{
		protected override void Build()
		{
			BuildStart();
			CombatStyle style = record?.CombatStyle ?? default(CombatStyle);
			if (style.Any(CombatStyle.ChainAttack))
			{
				BuildAllForOne();
			}
			else
			{
				BuildMain();
			}

			BuildEnd();
		}

		protected override void BuildStart()
		{
			_ = FSMBuilder.FirstAttackPhase;
			Character chr = FSMBuilder.anyone;
			CombatStyle style = CombatWorld.Instance?.Record?.CombatStyle ?? default(CombatStyle);
			if (style.Any(CombatStyle.PreTalk))
			{
				FSMBuilder.FSMAdd_WaitForTransitionCamera(0.8f);
				FSM fsm = chr.FSM;
				CombatWorld instance = CombatWorld.Instance;
				fsm.StateList.AddLast(new ActionTalk(chr, instance.Record.Calculator));
			}
			else
			{
				CombatStyle elseStyle = CombatWorld.Instance?.Record?.CombatStyle ?? default(CombatStyle);
				if (!elseStyle.Any(CombatStyle.DragonChange))
				{
					FSMBuilder.FSMAdd_WaitForTransitionCamera(0.3f);
				}
			}

			CombatStyle styleAfter = CombatWorld.Instance?.Record?.CombatStyle ?? default(CombatStyle);
			if (styleAfter.Any(CombatStyle.DragonChange))
			{
				FSMBuilder.chrs[1].FSM.StateList.AddLast(new ActionTransform(false, true));
				FSMBuilder.FSMAdd_SyncEveryone(false);
			}

			chr.FSM.StateList.AddLast(new ActionInvoke(delegate
			{
				FSMBuilder.world.Observable.OnAttackRightChanged.OnNext(FSMBuilder.record.PhaseArray);
			}));
			chr.FSM.StateList.AddLast(new ActionSubspaceTrip(chr));
			FSMBuilder.FSMAdd_SyncEveryone(false);
			chr.FSM.StateList.AddLast(new ActionEnableSkip());
			FSMBuilder.FSMAdd_SyncEveryone(false);
		}

		protected override void BuildMain()
		{
			Phase firstAttackPhase = FSMBuilder.FirstAttackPhase;
			Character chr = FSMBuilder.anyone;
			chr.FSM.StateList.AddLast(new ActionWaitAttackRight(chr, firstAttackPhase));
			chr.FSM.StateList.AddLast(new ActionAttack(chr, firstAttackPhase, 999f));
		}

		private void BuildAllForOne()
		{
			int side = Side.ToMaster(FirstAttackPhase.AttackSide);
			Character chr = CombatWorld.Instance.Characters[side];
			if (CombatWorld.Instance.Record.GameStatus[side].EmblemIdentifier == "Luc")
			{
				chr.FSM.StateList.AddLast(new ActionPlay(chr, -1393505098, true, -1f));
				FSMAdd_SyncEveryone(false);
			}

			chr.FSM.StateList.AddLast(new ActionInvoke(delegate
			{
				CameraManager.Instance.UpdateSituation(CameraSituation.EnterApproach, true);
				if (record.PhaseArray.Count == 1)
				{
					App.Fade.FadeIn(App.Fade.Layer.Combat, 0.25f);
				}
			}));
			base.BuildMain();
		}

		protected override void BuildEnd()
		{
			Phase firstAttackPhase = FSMBuilder.FirstAttackPhase;
			Character chr = FSMBuilder.anyone;
			chr.FSM.StateList.AddLast(new ActionDisableFootIK(false, false));
			chr.FSM.StateList.AddLast(new ActionEnableLookIK());
			chr.FSM.StateList.AddLast(new ActionInvoke(delegate
			{
				FSMBuilder.world.Timespace.ResetWorldAndUserTimeScale();
			}));
			chr.FSM.StateList.AddLast(new ActionWaitTime(chr, 0.5f));
			CombatRecord record = CombatWorld.Instance?.Record;
			if (record != null)
			{
				var calculator = record.Calculator;
				if ((calculator == null || calculator.IsCombatGrow()) && record.FinishStyle != FinishStyle.LastBossKilled)
				{
					chr.FSM.StateList.AddLast(new ActionSubspaceBack(firstAttackPhase));
					FSMBuilder.FSMAdd_SyncEveryone(false);
					chr.FSM.StateList.AddLast(new ActionInvoke(delegate
					{
						MakeLastSituation();
					}));
					FSMBuilder.FSMAdd_SyncEveryone(false);
					chr.FSM.StateList.AddLast(new ActionDisableSkip());
					chr.WillPlay(0x2e14b7ef);
				}
			}
		}

		private static void MakeLastSituation()
		{
			Character chr = FSMBuilder.anyone;
			CombatRecord record = CombatWorld.Instance?.Record;
			FinishStyle finishStyle = record.FinishStyle;
			if (finishStyle == FinishStyle.EnemyBossKilled || finishStyle == FinishStyle.LastBossKilled)
			{
				chr.IKLookAt?.SetFixedLookTargetHeight(true);
				chr.PlayInstant(0x55694079);
			}
			else if (finishStyle == FinishStyle.EnemyKilled)
			{
				chr.IKLookAt?.SetFixedLookTargetHeight(true);
				chr.PlayInstant(chr.GameStatus.IsDying ? 0x55694079 : 0x2e14b7ef);
				chr.Sound.PlayWinVoice();
			}
			else if (finishStyle == FinishStyle.BothAlive)
			{
				chr.PlayInstant(0x55694079);
			}

			for (int i = 6; i < 18; i++)
			{
				Character other = CombatWorld.Instance.Characters[i - 4];
				if (!(other == null))
				{
					other.PlayInstant(-0x46e4d33a);
				}
			}
		}

		public FSMBuilderEngAttack()
		{
		}
	}
}
