using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class GodGrowthData : StructDataArray<GodGrowthData>
	{
		[Flags]
		public enum Flags
		{
			UnlockSkillInheritance = 1,
			AddEngageTurnLimit = 2,
			SubEngageCountLimit = 4
		}

		public sealed class FlagField : BitFieldTemplate32<Flags>
		{
			public FlagField()
			{
				m_Value = 0;
			}

			public FlagField(int f)
			{
				m_Value = f;
			}

			public FlagField(Flags f)
			{
				m_Value = (int)f;
			}

			protected override int ToInt(Flags value)
			{
				return (int)value;
			}
		}

		public class StyleItems
		{
			private List<ItemData>[] m_Items;
			private int m_TotalCount;

			public List<ItemData> this[BattleStyle.Types style]
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_Items[(int)style];
				}
			}

			public int TotalCount
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_TotalCount;
				}
			}

			public StyleItems()
			{
				m_Items = new List<ItemData>[BattleStyle.Count];
				for (int i = 0; i < m_Items.Length; i++)
				{
					m_Items[i] = new List<ItemData>();
				}

				m_TotalCount = 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Add(BattleStyle.Types style, ItemData item)
			{
				if (m_Items[(int)style].IndexOf(item) < 0)
				{
					m_Items[(int)style].Add(item);
					m_TotalCount++;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Add(BattleStyle.Types style, List<ItemData> items)
			{
				for (int i = 0; i < items.Count; i++)
				{
					ItemData item = items[i];
					if (m_Items[(int)style].IndexOf(item) < 0)
					{
						m_Items[(int)style].Add(item);
						m_TotalCount++;
					}
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Clear()
			{
				for (int i = 0; i < m_Items.Length; i++)
				{
					m_Items[i].Clear();
				}

				m_TotalCount = 0;
			}
		}

		public class LevelData
		{
			public SkillArray SynchroSkills { get; private set; }
			public SkillArray EngagedSkills { get; private set; }
			public SkillArray EngageSkills { get; private set; }
			public StyleItems StyleEngageItems { get; private set; }
			public WeaponMask Aptitude { get; private set; }
			public FlagField Flags { get; private set; }

			public LevelData()
			{
				SynchroSkills = new SkillArray();
				EngagedSkills = new SkillArray();
				EngageSkills = new SkillArray();
				StyleEngageItems = new StyleItems();
				Aptitude = new WeaponMask();
				Flags = new FlagField();
			}

			public LevelData(LevelData src) : this()
			{
				SynchroSkills.Copy(src.SynchroSkills);
				EngagedSkills.Copy(src.EngagedSkills);
				EngageSkills.Copy(src.EngageSkills);
				Aptitude.Value = src.Aptitude.Value;
				Flags.Value = src.Flags.Value;
				for (BattleStyle.Types style = BattleStyle.Begin; style <= BattleStyle.End; style++)
				{
					List<ItemData> items = src.StyleEngageItems[style];
					for (int i = 0; i < items.Count; i++)
					{
						StyleEngageItems.Add(style, items[i]);
					}
				}
			}

			public void Add(GodGrowthData data)
			{
				SkillArray.Enumerator enumerator = data.SynchroSkillArray.GetEnumerator();
				while (enumerator.MoveNext())
				{
					SkillData skill = enumerator.Current;
					SynchroSkills.Add(skill, SkillData.Categorys.God);
					EngagedSkills.Add(skill.EngageSkill ?? skill, SkillData.Categorys.God);
				}

				enumerator.Dispose();
				EngageSkills.Add(data.EngageSkillArray);
				Aptitude.Value |= data.Aptitude.Value;
				Flags.Value |= data.Flag.Value;
				if (0 < data.m_StyleEngageItems.TotalCount)
				{
					for (BattleStyle.Types style = BattleStyle.Begin; style <= BattleStyle.End; style++)
					{
						StyleEngageItems.Add(style, data.m_StyleEngageItems[style]);
					}
				}
			}
		}

		public string Ggid { get; private set; }
		public byte Level { get; private set; }
		public string[] InheritanceSkills { get; private set; }
		public string[] SynchroSkills { get; private set; }
		public string[] EngageSkills { get; private set; }
		public string[] EngageItems { get; private set; }
		public string[] EngageCooperations { get; private set; }
		public string[] EngageHorses { get; private set; }
		public string[] EngageCoverts { get; private set; }
		public string[] EngageHeavys { get; private set; }
		public string[] EngageFlys { get; private set; }
		public string[] EngageMagics { get; private set; }
		public string[] EngagePranas { get; private set; }
		public string[] EngageDragons { get; private set; }
		public WeaponMask Aptitude { get; private set; }
		public ushort AptitudeCostNone { get; private set; }
		public ushort AptitudeCostSword { get; private set; }
		public ushort AptitudeCostLance { get; private set; }
		public ushort AptitudeCostAxe { get; private set; }
		public ushort AptitudeCostBow { get; private set; }
		public ushort AptitudeCostDagger { get; private set; }
		public ushort AptitudeCostMagic { get; private set; }
		public ushort AptitudeCostRod { get; private set; }
		public ushort AptitudeCostFist { get; private set; }
		public ushort AptitudeCostSpecial { get; private set; }
		public ushort[] AptitudeCosts { get; private set; }
		public FlagField Flag { get; private set; }
		public SkillArray SynchroSkillArray { get; private set; }
		public SkillArray EngageSkillArray { get; private set; }

		private StyleItems m_StyleEngageItems;
		private static Dictionary<string, List<LevelData>> s_LevelLists = new Dictionary<string, List<LevelData>>();
		public static void Load()
		{
			StructDataArray<GodGrowthData>.Load("God", "成長表", null);
		}

		private void AddEnageItems(BattleStyle.Types style, string[] items)
		{
			if (items == null)
			{
				return;
			}

			foreach (string itemId in items)
			{
				ItemData item = StructData<ItemData>.TryGet(itemId);
				if (item != null)
				{
					if (!item.Flag.Not(ItemData.Flags.Engage))
					{
						m_StyleEngageItems.Add(style, item);
					}
				}
			}
		}

		public override void OnCompleted()
		{
			m_StyleEngageItems.Clear();
			AddEnageItems(BattleStyle.Types.None, EngageItems);
			AddEnageItems(BattleStyle.Types.Cooperation, EngageItems);
			AddEnageItems(BattleStyle.Types.Cooperation, EngageCooperations);
			AddEnageItems(BattleStyle.Types.Horse, EngageItems);
			AddEnageItems(BattleStyle.Types.Horse, EngageHorses);
			AddEnageItems(BattleStyle.Types.Covert, EngageItems);
			AddEnageItems(BattleStyle.Types.Covert, EngageCoverts);
			AddEnageItems(BattleStyle.Types.Heavy, EngageItems);
			AddEnageItems(BattleStyle.Types.Heavy, EngageHeavys);
			AddEnageItems(BattleStyle.Types.Fly, EngageItems);
			AddEnageItems(BattleStyle.Types.Fly, EngageFlys);
			AddEnageItems(BattleStyle.Types.Magic, EngageItems);
			AddEnageItems(BattleStyle.Types.Magic, EngageMagics);
			AddEnageItems(BattleStyle.Types.Prana, EngageItems);
			AddEnageItems(BattleStyle.Types.Prana, EngagePranas);
			AddEnageItems(BattleStyle.Types.Dragon, EngageItems);
			AddEnageItems(BattleStyle.Types.Dragon, EngageDragons);
			AptitudeCosts[0] = AptitudeCostNone;
			AptitudeCosts[1] = AptitudeCostSword;
			AptitudeCosts[2] = AptitudeCostLance;
			AptitudeCosts[3] = AptitudeCostAxe;
			AptitudeCosts[4] = AptitudeCostBow;
			AptitudeCosts[5] = AptitudeCostDagger;
			AptitudeCosts[6] = AptitudeCostMagic;
			AptitudeCosts[7] = AptitudeCostRod;
			AptitudeCosts[8] = AptitudeCostFist;
			AptitudeCosts[9] = AptitudeCostSpecial;
			if (SynchroSkills != null)
			{
				SynchroSkillArray.Set(SynchroSkills, SkillData.Categorys.God);
			}

			if (EngageSkills != null)
			{
				EngageSkillArray.Set(EngageSkills, SkillData.Categorys.God);
			}
		}

		public override void OnCompletedEnd()
		{
			s_LevelLists.Clear();
			Timer timer = new Timer("GodGrowthData");
			for (int i = 0; i < GetCount(); i++)
			{
				StructDataArrayList<GodGrowthData> group = Get(i);
				if (!string.IsNullOrEmpty(group.ArrayName))
				{
					List<LevelData> levels = new List<LevelData>();
					LevelData current = new LevelData();
					levels.Add(current);
					int level = 0;
					for (int j = 0; j < group.Count; j++)
					{
						GodGrowthData data = group[j];
						if (data != null && level < data.Level)
						{
							current.Add(data);
							LevelData next = new LevelData(current);
							while (level < data.Level)
							{
								levels.Add(next);
								level++;
							}
						}
					}

					s_LevelLists.Add(group.ArrayName, levels);
				}
			}

			timer.Dispose();
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool TryGetLevelData(string name, int level, out LevelData data)
		{
			data = null;
			if (name != null)
			{
				List<LevelData> list;
				if (s_LevelLists.TryGetValue(name, out list))
				{
					int count = list.Count;
					if (0 < count)
					{
						if (level < count)
						{
							data = list[level];
						}
						else
						{
							data = list[count - 1];
						}
					}
				}
			}

			return data != null;
		}

		public GodGrowthData()
		{
			AptitudeCosts = new ushort[10];
			SynchroSkillArray = new SkillArray();
			EngageSkillArray = new SkillArray();
			m_StyleEngageItems = new GodGrowthData.StyleItems();
		}

		static GodGrowthData()
		{
			s_LevelLists = new Dictionary<string, List<LevelData>>();
		}
	}
}
