using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal sealed class ActionEnableSkip : State
	{
		public override string Name
		{
			get
			{
				return "EnableSkip";
			}
		}

		public override void OnEnter()
		{
			Exit();
			if (SingletonProcInst<CombatSequence>.Instance != null)
			{
				SingletonProcInst<CombatSequence>.Instance.ToMainBgm();
			}

			CombatWorld world = CombatWorld.Instance;
			Character[] chrs = world.Characters;
			CombatSkip skip = world.Skip;
			if (world.Record.FinishStyle != FinishStyle.LastBossKilled)
			{
				skip.Enable();
			}

			world.FadeInHUD();
			foreach (Character chr in chrs)
			{
				if (chr && Side.IsPairedGrandew(chr.Side))
				{
					chr.StartGrandewBrain();
				}
			}

			SkillStack pss = world.Record.PassiveSkills;
			if (!pss.IsNotNull())
			{
				return;
			}

			bool found = false;
			foreach (SkillStack.Packet packet in pss)
			{
				if (!(chrs[packet.FromSide] == null))
				{
					found = true;
					break;
				}
			}

			if (!found)
			{
				return;
			}

			Observable.NextFrame().Subscribe(delegate (UniRx.Unit _)
			{
				foreach (SkillStack.Packet packet2 in pss)
				{
					Character character = chrs[packet2.FromSide];
					if (character && packet2.Data.IsShowActiveCaption())
					{
						character.HUD.PushShowSkill(packet2.Data);
					}
				}
			});
			bool timeStop = false;
			Character timeStopChr = null;
			foreach (SkillStack.Packet packet3 in pss)
			{
				Character character2 = chrs[packet3.FromSide];
				if (character2)
				{
					GameObject prefab = packet3.Data.GetActivateEffectPrefab();
					if (prefab)
					{
						character2.Effect.Create(prefab, character2.Joint.c_spine2_jnt);
					}

					bool isTimeStop = packet3.Data.IsTimeStop();
					timeStop |= isTimeStop;
					if (isTimeStop)
					{
						timeStopChr = character2;
					}
				}
			}

			if (timeStop)
			{
				Deco_Skill.DrawSkillTimeStop(timeStopChr).AddToWorldDisposer(timeStopChr.gameObject);
			}

			PhaseArray phases = world.Record.PhaseArray;
			if (0 < phases.Count)
			{
				Deco_Skill.DrawSkillDamages(phases[0], pss);
			}
		}

		public ActionEnableSkip()
		{
		}
	}
}
