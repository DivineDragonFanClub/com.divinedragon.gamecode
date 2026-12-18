using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class GodBond : Pool.Node
	{
		private const int NormalEnemyLevelForGainAbility = 1;
		private const int RampageEnemyLevelForGainAbility = 2;
		private const int Version = 3;
		private GodData m_GodData;
		private GodRelianceS m_RelianceS;
		private string m_Pid;
		private byte m_Level;
		private ushort m_Exp;
		private GodInheritedSkills m_InheritedSkills;
		private byte m_NotifiedLevelCapTalk;
		private GodGrowthData.LevelData m_LevelData;
		private static readonly GodGrowthData.LevelData NullLevelData = new GodGrowthData.LevelData();
		public int Level
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Level;
			}
		}

		public SkillArray EngageSkills
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_LevelData.EngageSkills;
			}
		}

		public SkillArray SynchroSkills
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_LevelData.SynchroSkills;
			}
		}

		public GodGrowthData.FlagField Flags
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_LevelData.Flags;
			}
		}

		public void Build(GodData godData, GodRelianceS relianceS, string pid)
		{
			m_GodData = godData;
			m_RelianceS = relianceS;
			m_Pid = pid;
			m_InheritedSkills = new GodInheritedSkills();
			m_Level = 1;
			m_Exp = 0;
			m_InheritedSkills.Clear();
			m_NotifiedLevelCapTalk = 0;
			m_LevelData = NullLevelData;
			GainAbility(m_Level);
		}

		public override void OnEnter()
		{
		}

		public override void OnExit()
{}
		public void SetLevel(int level)
		{
			if (m_Level == level)
			{
				return;
			}

			m_Level = 1;
			m_Exp = 0;
			m_InheritedSkills.Clear();
			m_NotifiedLevelCapTalk = 0;
			m_LevelData = NullLevelData;
			int maxLevel;
			if (m_RelianceS == null)
			{
				maxLevel = GodLevelData.GetMaxLevel();
			}
			else
			{
				bool isPartner = m_RelianceS.PartnerPid == m_Pid;
				maxLevel = GodLevelData.GetMaxLevel() + (isPartner ? 1 : 0);
			}

			if (maxLevel < level)
			{
				SetRelianceLevelS();
			}
			else
			{
				m_Level = (byte)level;
				if (maxLevel == level)
				{
					if (m_RelianceS == null)
					{
						m_Exp = (ushort)GodLevelData.GetMaxLevelData().Exp;
					}
					else
					{
						bool isPartnerExp = m_RelianceS.PartnerPid == m_Pid;
						m_Exp = (ushort)(GodLevelData.GetMaxLevelData().Exp + (isPartnerExp ? 1 : 0));
					}
				}
				else
				{
					m_Exp = (ushort)GetLevelData(level).Exp;
				}

				GainAbility(m_Level);
			}

			if (m_GodData.LevelCap <= m_Level)
			{
				GodUnit.UnlockLevelCap(m_GodData);
			}

			int relianceLevel = (int)GetRelianceLevel();
			if (relianceLevel > 0)
			{
				m_NotifiedLevelCapTalk |= 2;
				if (relianceLevel != 1)
				{
					m_NotifiedLevelCapTalk |= 4;
					if (relianceLevel != 2)
					{
						m_NotifiedLevelCapTalk |= 8;
					}
				}
			}
		}

		public int GetMaxLevelExp()
		{
			if (m_RelianceS != null)
			{
				bool isPartner = m_RelianceS.PartnerPid == m_Pid;
				return GodLevelData.GetMaxLevelData().Exp + (isPartner ? 1 : 0);
			}

			return GodLevelData.GetMaxLevelData().Exp;
		}

		public GodData.RelianceLevel GetRelianceLevel()
		{
			if (m_RelianceS != null && m_RelianceS.PartnerPid == m_Pid)
			{
				return GodData.RelianceLevel.S;
			}

			for (int level = m_Level; level >= 1; level--)
			{
				GodLevelData levelData = StructData<GodLevelData>.Get(level);
				if (!string.IsNullOrEmpty(levelData.RelianceLevel))
				{
					return levelData.GetRelianceLevel();
				}
			}

			return GodData.RelianceLevel.D;
		}

		public bool CanBeRelianceLevelS()
		{
			if (SingletonClass<GameUserData>.Instance.IsRelianceAPlusPermit && !IsRelianceLevelS() && !IsOtherRelianceLevelS() && !IsLinkSelf() && m_RelianceS != null)
			{
				bool isPartner = m_RelianceS.PartnerPid == m_Pid;
				if (GodLevelData.GetMaxLevel() + (isPartner ? 1 : 0) <= m_Level)
				{
					return GetMaxLevelExp() <= m_Exp;
				}
			}

			return false;
		}

		public void SetRelianceLevelS()
		{
			if (CanBeRelianceLevelS())
			{
				m_RelianceS.PartnerPid = m_Pid;
				if (m_RelianceS == null)
				{
					m_Level = (byte)GodLevelData.GetMaxLevel();
				}
				else
				{
					bool isPartner = m_RelianceS.PartnerPid == m_Pid;
					m_Level = (byte)(GodLevelData.GetMaxLevel() + (isPartner ? 1 : 0));
				}

				if (m_RelianceS == null)
				{
					m_Exp = (ushort)GodLevelData.GetMaxLevelData().Exp;
				}
				else
				{
					bool isPartnerExp = m_RelianceS.PartnerPid == m_Pid;
					m_Exp = (ushort)(GodLevelData.GetMaxLevelData().Exp + (isPartnerExp ? 1 : 0));
				}

				GainCurrentAbility();
			}
		}

		private bool IsRelianceLevelS()
		{
			if (m_RelianceS != null)
			{
				return m_RelianceS.PartnerPid == m_Pid;
			}

			return false;
		}

		private bool IsOtherRelianceLevelS()
		{
			if (m_RelianceS != null && !string.IsNullOrEmpty(m_RelianceS.PartnerPid))
			{
				return m_RelianceS.PartnerPid != m_Pid;
			}

			return false;
		}

		private GodLevelData GetLevelData(int level)
		{
			if (level < StructData<GodLevelData>.GetCount())
			{
				return StructData<GodLevelData>.Get(level);
			}

			return null;
		}

		private void GainAbility(int level)
		{
			if (!string.IsNullOrEmpty(m_GodData.GrowTable) && StructDataArray<GodGrowthData>.TryGet(m_GodData.GrowTable) != null)
			{
				GainAbilityImpl(m_GodData, level);
			}
		}

		private void GainCurrentAbility()
		{
			if (!string.IsNullOrEmpty(m_GodData.GrowTable) && StructDataArray<GodGrowthData>.TryGet(m_GodData.GrowTable) != null)
			{
				GainAbilityImpl(m_GodData, m_Level);
			}
		}

		private void GainAbilityImpl(GodData godData, int level)
		{
			GodGrowthData.LevelData levelData = null;
			if (godData.GrowTable != null)
			{
				GodGrowthData.TryGetLevelData(godData.GrowTable, level, out levelData);
			}

			if (levelData != null)
			{
				m_LevelData = levelData;
			}
		}

		private bool IsLinkSelf()
		{
			string link = m_GodData.Link;
			if (link != null && link == m_Pid)
			{
				return true;
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public List<ItemData> GetEngageItems(BattleStyle.Types style)
		{
			return m_LevelData.StyleEngageItems[style];
		}

		public GodBond()
		{
		}
	}
}
