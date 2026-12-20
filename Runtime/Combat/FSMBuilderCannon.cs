using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;
using UnityEngine;

namespace Combat
{
	internal sealed class FSMBuilderCannon : FSMBuilder
	{
		private MapObject m_Cannon;
		protected override void Build()
		{
			Character atk = chrs[CombatWorld.Instance.Record.PhaseArray[0].AttackSide];
			m_Cannon = Map.GetCannonObject(atk.Pos3D);
			FSMAdd_WaitForTransitionCamera(ViewMode.ModeThreshold);
			CombatStyle combatStyle = (CombatStyle)0;
			if ((object)CombatWorld.Instance != null && CombatWorld.Instance.Record != null)
			{
				combatStyle = CombatWorld.Instance.Record.CombatStyle;
			}

			if (combatStyle.Any(CombatStyle.PreTalk))
			{
				atk.FSM.StateList.AddLast(new ActionTalk(atk, atk.Record.Calculator));
				FSMAdd_SyncEveryone(true);
			}

			atk.FSM.StateList.AddLast(new ActionPlay(atk, 318495910, false, -1f));
			atk.FSM.StateList.AddLast(new ActionInvoke(() =>
			{
				if ((object)m_Cannon != null)
				{
					m_Cannon.PlayShoot(atk.GameStatus.Weapon);
				}
			}));
			FSMAdd_WaitForTransitionCamera(1f);
			atk.FSM.StateList.AddLast(new ActionEnableSkip());
			atk.FSM.StateList.AddLast(new ActionWaitTime(atk, 1.5f));
			atk.FSM.StateList.AddLast(new ActionDisableSkip());
			atk.FSM.StateList.AddLast(new ActionInvoke(() =>
			{
				if ((object)m_Cannon != null)
				{
					m_Cannon.StopShoot();
				}

				Fade.FadeOut(Fade.Layer.Combat, 0.125f);
			}));
			atk.FSM.StateList.AddLast(new ActionWaitTime(atk, 0.125f));
		}

		public static IEnumerator Rotate()
		{
			if (chrs == null || record == null)
			{
				yield break;
			}

			Character atk = chrs[record.PhaseArray[0].AttackSide];
			if (atk == null)
			{
				yield break;
			}

			MapObject cannon = Map.GetCannonObject(atk.transform.position);
			if (cannon == null)
			{
				yield break;
			}

			yield return null;
			float rotateFrame = 10f;
			Quaternion rotateFrom = cannon.Rotation();
			Quaternion rotateTo = atk.transform.rotation;
			for (int i = 0; (float)i <= rotateFrame; i++)
			{
				cannon.Rotation(Quaternion.Lerp(rotateFrom, rotateTo, (float)i / rotateFrame));
				yield return null;
			}
		}

		public override void BuildSkipover()
		{
			if ((object)m_Cannon != null)
			{
				m_Cannon.StopShoot();
			}
		}

		public FSMBuilderCannon()
		{
		}
	}
}
