using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal class Deco_Skill : Decorator
	{
		protected SkillStack.Packet m_Pair;
		private bool m_bNameShown;
		public override string Name
		{
			get
			{
				return "Skill";
			}
		}

		public SkillStack.Packet Pair
		{
			set
			{
				m_Pair = value;
			}
		}

		public override void OnEnter()
		{
			UseOnArrivalTimePredicted();
			UseOnEnemyDamage();
		}

		public override void OnEnterAttack()
		{
			Character character = CombatWorld.Instance.Characters[m_Pair.FromSide];
			if (character == null)
			{
				return;
			}

			if (character.transform.position.y > 450f)
			{
				return;
			}

			GameObject prefab = m_Pair.Data.GetActivateEffectPrefab();
			if (prefab == null)
			{
				return;
			}

			if (!m_bNameShown)
			{
				m_bNameShown = true;
				Character master = Side.IsMaster(character.Side) ? character : character.Master;
				if (master == null)
				{
					return;
				}

				bool caption = m_Pair.Data.IsShowActiveCaption();
				bool stop = m_Pair.Data.IsTimeStop();
				if (stop || caption)
				{
					Observable.TimerFrame(3).Subscribe(delegate (long _)
					{
						if (caption)
						{
							master.HUD.PushShowSkill(m_Pair.Data);
						}

						if (stop)
						{
							DrawSkillTimeStop(master).AddTo(m_ActionDisposer);
						}
					}).AddTo(m_ActionDisposer);
				}
			}

			character.Effect.Create(prefab, character.Joint.c_spine2_jnt);
			DrawSkillDamages(m_Phase, m_Phase.Skills);
		}

		public override void OnEnemyDamage_(AnimationEvent ev)
		{
			Character from = CombatWorld.Instance.Characters[m_Pair.FromSide];
			Character to = CombatWorld.Instance.Characters[m_Pair.ToSide];
			if (from == null)
			{
				return;
			}

			if (to == null)
			{
				return;
			}

			if (!m_bNameShown)
			{
				m_bNameShown = true;
				if (!Side.IsMaster(from.Side))
				{
					from = from.Master;
				}

				if (from == null)
				{
					return;
				}

				if (from.transform.position.y > 450f)
				{
					bool active = m_Pair.Data.IsShowActiveCaption();
					bool hit = m_Pair.Data.IsShowHitCaption();
					if (active || hit)
					{
						from.HUD.PushShowSkill(m_Pair.Data);
					}
				}
				else
				{
					if (m_Pair.Data.IsShowHitCaption())
					{
						from.HUD.PushShowSkill(m_Pair.Data);
					}
				}

				if (m_Pair.Data.IsTimeStop())
				{
					DrawSkillTimeStop(from).AddToWorldDisposer(from.gameObject);
				}
			}

			GameObject prefab = m_Pair.Data.GetHitEffectPrefab();
			if (prefab)
			{
				to.Effect.Create(prefab, to.Joint.c_spine2_jnt);
			}

			DrawSkillDamages(m_Phase, m_Phase.Skills);
		}

		public static void DrawSkillDamages(Phase phase, SkillStack skills)
		{
			if (skills.IsNull() || !skills.HasDamage())
			{
				return;
			}

			HUDPopupGroup.DamagePopup(skills.CreatePhaseForPopup(phase));
			Character[] characters = CombatWorld.Instance.Characters;
			if (skills.Damages(0) != 0)
			{
				Character character = characters[0];
				if (character != null)
				{
					CharacterGameStatus status = character.GameStatus;
					if (status != null)
					{
						character.HUD.TryUpdateValues(status.HP - skills.Damages(0), status.MaxHP, status.EngageCount);
					}
				}
			}

			if (skills.Damages(1) != 0)
			{
				Character character2 = characters[1];
				if (character2 != null)
				{
					CharacterGameStatus status2 = character2.GameStatus;
					if (status2 != null)
					{
						character2.HUD.TryUpdateValues(status2.HP - skills.Damages(1), status2.MaxHP, status2.EngageCount);
					}
				}
			}

			skills.ClearDamages();
		}

		public static IDisposable DrawSkillTimeStop(Character chr)
		{
			if (chr.transform.position.y > 450f)
			{
				return Kaneko.s_DummyDisposable;
			}

			CombatTimespace ts = CombatWorld.Instance.Timespace;
			ts.SkillDisplayTimeScale = 0f;
			return Observable.Timer(TimeSpan.FromSeconds(ts.SkillDisplayFreezeDuration)).Subscribe(delegate (long _)
			{
				ts.SkillDisplayTimeScale = 1f;
			});
		}

		public static bool IsSubspace(Character c)
		{
			return c.transform.position.y > 450f;
		}

		public Deco_Skill()
		{
		}
	}
}
