using System.Runtime.CompilerServices;

namespace App
{
	public class UnitEnhanceCalculator
	{
		private const int Version = 1;
		private const int MinValue = -20;
		private const int MaxValue = 20;
		private UnitEnhanceValues m_Values;
		private UnitEnhanceValues m_Temps;
		public UnitEnhanceCalculator()
		{
			m_Values = new UnitEnhanceValues();
			m_Temps = new UnitEnhanceValues();
			Clear();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Commit1st(Unit unit, UnitItem equipped)
		{
			bool isNotEnhance = (unit.MaskSkill.GetBadStates() & SkillData.States.NotEnhance) != 0;
			if (!unit.GetStatus().Test(Unit.Status.IgonreMapEnhance))
			{
				MergeImpl(unit.EnhanceFactors.HubValues, isNotEnhance);
				MergeImpl(unit.EnhanceFactors.FoodValues, isNotEnhance);
				MergeImpl(unit.EnhanceFactors.ItemValues, isNotEnhance);
			}

			if (equipped != null)
			{
				AddImpl(equipped.GetEnhance(), isNotEnhance);
			}

			GodUnit god = unit.GodUnit;
			if (god != null)
			{
				GodData data;
				if (god.Parent != null && god.Parent.GetStatus().Test(Unit.Status.Engaging))
				{
					data = god.Data.MainData;
				}
				else
				{
					data = god.Data;
				}

				AddImpl(data.SynchroEnhance, isNotEnhance);
			}
			else if (unit.Ring != null)
			{
				AddImpl(unit.Ring.Data.Enhance, isNotEnhance);
			}

			SkillArray skills = unit.MaskSkill;
			SkillData.Flags enhanceMask = SkillData.Flags.HasEnhance | SkillData.Flags.NotCondition;
			if ((skills.Flags & enhanceMask) == enhanceMask)
			{
				int growSum = 0;
				for (int index = 0; index < skills.Count; index++)
				{
					SkillData skill = skills.GetSkill(index);
					if ((enhanceMask & ~skill.Flag) != 0)
					{
						continue;
					}

					if (!skill.IsCondition(unit, null))
					{
						continue;
					}

					if ((skill.Flag & SkillData.Flags.DecayEnhance) == 0)
					{
						AddImpl(skill.EnhanceValue, isNotEnhance);
					}
					else
					{
						m_Temps.Add(skill.EnhanceValue, skills.GetAge(index) / 3, isNotEnhance);
					}

					growSum += skill.EnhanceLevel;
				}

				if (growSum > 0)
				{
					for (int i = 0; i < 8; i++)
					{
						int grow;
						if (!unit.Person.Grow.IsZero())
						{
							grow = unit.Person.Grow.Get(i);
							SingletonClass<GameUserData>.Instance.Chapter.Cid.StartsWith("CID_G");
						}
						else
						{
							grow = unit.Job.BaseGrow.Get(i);
						}

						grow = unit.MaskSkill.CalcWork(unit.Job.DiffGrow.Get(i), SkillData.Works.JobGrowChange) + grow;
						if (unit.ItemList.IsEquipped())
						{
							grow += unit.ItemList.GetEquipped().GetData().GrowRatio.Get(i);
						}

						grow = unit.MaskSkill.CalcWork(grow, SkillData.Works.TotalGrowChange);
						grow = UnityEngine.Mathf.Clamp(grow, 0, 0xff);
						int add = UnitUtil.GetRoundGrow(grow * growSum);
						if (isNotEnhance)
						{
							add = UnityEngine.Mathf.Min(add, 0);
						}

						m_Temps[i] += add;
					}
				}
			}

			m_Values.Set(m_Temps);
			m_Values.Clamp(MinValue, MaxValue);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Commit2nd(Unit unit)
		{
			SkillArray skills = unit.MaskSkill;
			if ((skills.Flags & (SkillData.Flags.HasEnhance | SkillData.Flags.HasCondition)) != (SkillData.Flags.HasEnhance | SkillData.Flags.HasCondition))
			{
				return;
			}

			bool found = false;
			int growSum = 0;
			bool isNotEnhance = (skills.GetBadStates() & SkillData.States.NotEnhance) != 0;
			for (int index = 0; index < skills.Count; index++)
			{
				SkillData skill = skills.GetSkill(index);
				if (((SkillData.Flags.HasEnhance | SkillData.Flags.HasCondition) & ~skill.Flag) != 0)
				{
					continue;
				}

				if (!skill.IsCondition(unit, null))
				{
					continue;
				}

				if ((skill.Flag & SkillData.Flags.DecayEnhance) == 0)
				{
					AddImpl(skill.EnhanceValue, isNotEnhance);
				}
				else
				{
					m_Temps.Add(skill.EnhanceValue, skills.GetAge(index) / 3, isNotEnhance);
				}

				growSum += skill.EnhanceLevel;
				found = true;
			}

			if (growSum > 0)
			{
				for (int i = 0; i < 8; i++)
				{
					int grow;
					if (!unit.Person.Grow.IsZero())
					{
						grow = unit.Person.Grow.Get(i);
						SingletonClass<GameUserData>.Instance.Chapter.Cid.StartsWith("CID_G");
					}
					else
					{
						grow = unit.Job.BaseGrow.Get(i);
					}

					grow = unit.MaskSkill.CalcWork(unit.Job.DiffGrow.Get(i), SkillData.Works.JobGrowChange) + grow;
					if (unit.ItemList.IsEquipped())
					{
						grow += unit.ItemList.GetEquipped().GetData().GrowRatio.Get(i);
					}

					grow = unit.MaskSkill.CalcWork(grow, SkillData.Works.TotalGrowChange);
					grow = UnityEngine.Mathf.Clamp(grow, 0, 0xff);
					int add = UnitUtil.GetRoundGrow(grow * growSum);
					if (isNotEnhance)
					{
						add = UnityEngine.Mathf.Min(add, 0);
					}

					m_Temps[i] += add;
				}
			}

			if (!found)
			{
				return;
			}

			m_Values.Set(m_Temps);
			m_Values.Clamp(MinValue, MaxValue);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			m_Values.Clear();
			m_Temps.Clear();
		}

		[MethodImpl((MethodImplOptions)256)]
		public int Calculate(int index, int value)
		{
			return m_Values[index] + value;
		}

		[MethodImpl((MethodImplOptions)256)]
		private void AddImpl(CapabilitySbyte capability, bool isNotEnhance)
		{
			m_Temps.Add(capability, isNotEnhance);
		}

		[MethodImpl((MethodImplOptions)256)]
		private void MergeImpl(UnitEnhanceValues values, bool isNotEnhance)
		{
			if (values[0] == 0 && values[1] == 0 && values[2] == 0 && values[3] == 0 && values[4] == 0 && values[5] == 0 && values[6] == 0 && values[7] == 0 && values[8] == 0 && values[9] == 0 && values[10] == 0)
			{
				return;
			}

			for (int i = 0; i < 11; i++)
			{
				int value = values[i];
				if (value == 0)
				{
					continue;
				}

				if (isNotEnhance)
				{
					value = UnityEngine.Mathf.Min(value, 0);
				}

				int current = m_Temps[i];
				if (current != 0)
				{
					value = UnityEngine.Mathf.Max(current, value);
				}

				m_Temps[i] = (sbyte)value;
			}
		}
	}
}
