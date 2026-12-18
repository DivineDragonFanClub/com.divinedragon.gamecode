using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class GodUnit : LinkNode<GodUnit>
	{
		public const int Version = 8;
		public const int MaxSynchroCount = 9999;
		private GodData m_Data;
		private Unit m_Parent;
		private Unit m_Child;
		private GodBondHolder m_Bonds;
		private Unit m_SavedParent;
		private bool m_IsTemporaryParent;
		private bool m_IsTemporaryChanged;
		private bool m_IsReservedDeleting;
		private bool m_IsEscaping;
		private byte m_Dirty;
		private Dictionary<string, int> m_SynchroCounts;
		private Dictionary<string, GodWeaponRefineLevels> m_WeaponRefineLevels;
		private Dictionary<string, GodWeaponRefineResult> m_WeaponRefineResults;
		private SkillArray m_SyncroSkills;
		public const int DirtyMax = 255;
		public bool IsDarkness {[MethodImpl((MethodImplOptions)256)]
			get; set; }

		private static readonly List<ItemData> s_NullItems = new List<ItemData>();
		private static readonly SkillArray s_NullSkills = new SkillArray();
		public bool IsReservedDeleting
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_IsReservedDeleting;
			}
		}

		public GodData Data
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				GodData data = m_Data;
				if (data != null && m_Parent != null)
				{
					data = m_Data;
					if (m_Parent.CheckStatus(Unit.Status.Engaging))
					{
						data = data.MainData;
					}
				}

				return data;
			}
		}

		public GodData InfoData
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				GodData data = m_Data;
				if (data != null && m_Parent != null)
				{
					data = m_Data;
					if (m_Parent.CheckStatus(Unit.Status.Engaging) && data.ChangeData.Length == 2)
					{
						data = data.MainData;
					}
				}

				return data;
			}
		}

		public GodData ActualData
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data;
			}
		}

		public string Gid
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				GodData data = m_Data;
				if (data == null)
				{
					return null;
				}

				if (m_Parent != null)
				{
					data = m_Data;
					if (m_Parent.CheckStatus(Unit.Status.Engaging))
					{
						data = data.MainData;
					}

					if (data == null)
					{
						return null;
					}
				}

				return data.Gid;
			}
		}

		public bool IsDarknessGauge
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (IsDarkness)
				{
					return true;
				}

				GodData data;
				if (m_Parent == null)
				{
					data = m_Data;
				}
				else
				{
					data = m_Data;
					if (m_Parent.CheckStatus(Unit.Status.Engaging))
					{
						data = data.MainData;
					}
				}

				return data.Flag.Test(GodData.Flags.GaugeDarkness);
			}
		}

		public int EngageLimit
		{
			get
			{
				GodData data;
				if (m_Parent == null)
				{
					data = m_Data;
				}
				else
				{
					data = m_Data;
					if (m_Parent.CheckStatus(Unit.Status.Engaging))
					{
						data = data.MainData;
					}
				}

				return data.EngageCount;
			}
		}

		public Unit Parent
		{
			get
			{
				return m_Parent;
			}
		}

		public Unit Child
		{
			get
			{
				return m_Child;
			}
		}

		public override int SortKey
		{
			get
			{
				if (m_Data != null)
				{
					return m_Data.Sort;
				}

				return 0;
			}
		}

		public string GetName()
		{
			GodData data = m_Data;
			if (data != null && m_Parent != null)
			{
				data = m_Data;
				if (m_Parent.CheckStatus(Unit.Status.Engaging))
				{
					data = data.MainData;
				}
			}

			return GetName(data);
		}

		public static string GetName(GodData data)
		{
			if (data == null)
			{
				return string.Empty;
			}

			if (data.Flag.Test(GodData.Flags.Hero))
			{
				Unit hero = UnitPool.GetHero(false);
				if (hero != null)
				{
					return hero.GetName();
				}
			}

			return Mess.Get(data.Mid);
		}

		public void ClearParent()
		{
			if (m_Parent != null)
			{
				GodData data = m_Data;
				GodData[] changeData;
				GodData main;
				if (data != null && 0 < (changeData = data.ChangeData).Length && (main = changeData[0]) != null && data != main && data.MainData == main.MainData)
				{
					m_Data = main;
				}

				m_Parent = null;
			}
		}

		public static void UnlockLevelCap(GodData godData)
		{
			GameVariable variable = SingletonClass<GameUserData>.Instance.Variable;
			string item = godData.UnlockLevelCapVarName;
			if (!string.IsNullOrEmpty(item))
			{
				if (!variable.IsExist(item))
				{
					variable.Entry(item, 0);
				}

				variable.Set(item, 0);
			}
		}

		public bool CanAddEngageTurnLimit()
		{
			Unit unit = m_Parent;
			GodBond bond = m_Bonds.Get(unit);
			bool result = false;
			if (bond != null)
			{
				result = bond.Flags.Test(GodGrowthData.Flags.AddEngageTurnLimit);
			}

			return result;
		}

		public bool CanSubEngageCountLimit(Unit unit)
		{
			GodBond bond = m_Bonds.Get(unit);
			return bond != null ? bond.Flags.Test(GodGrowthData.Flags.SubEngageCountLimit) : false;
		}

		public bool CanSubEngageCountLimit()
		{
			return CanSubEngageCountLimit(m_Parent);
		}

		private static bool IsAround(Unit unitA, Unit unitB)
		{
			if (unitA == null)
			{
				return false;
			}

			if (unitB == null)
			{
				return false;
			}

			if (unitA.Force == unitB.Force)
			{
				int ax = unitA.X;
				int az = unitA.Z;
				int sizeA = unitA.Person == null ? 1 : unitA.Person.BmapSize;
				int bx = unitB.X;
				int bz = unitB.Z;
				int sizeB = unitB.Person == null ? 1 : unitB.Person.BmapSize;
				if ((sizeB | sizeA) != 1)
				{
					int bestAx = ax;
					int bestAz = az;
					int bestBx = bx;
					int bestBz = bz;
					int minDist = 0xff;
					if (sizeA == 1 && sizeB != 1)
					{
						if (sizeB == 0)
						{
							return false;
						}

						for (int z = bz; z != bz + sizeB; z++)
						{
							for (int x = bx; x != bx + sizeB; x++)
							{
								int dist = UnityEngine.Mathf.Abs(x - ax) + UnityEngine.Mathf.Abs(z - az);
								if (dist < minDist)
								{
									minDist = dist;
									bestBx = x;
									bestBz = z;
								}
							}
						}
					}
					else if (sizeA == 1 || sizeB != 1)
					{
						if (sizeB == 0)
						{
							return false;
						}

						if (sizeA == 0)
						{
							return false;
						}

						for (int z = bz; z != bz + sizeB; z++)
						{
							for (int x = bx; x != bx + sizeB; x++)
							{
								for (int y = az; y != az + sizeA; y++)
								{
									for (int w = ax; w != ax + sizeA; w++)
									{
										int dist = UnityEngine.Mathf.Abs(x - w) + UnityEngine.Mathf.Abs(z - y);
										if (dist < minDist)
										{
											minDist = dist;
											bestBz = z;
											bestBx = x;
											bestAz = y;
											bestAx = w;
										}
									}
								}
							}
						}
					}
					else
					{
						if (sizeA == 0)
						{
							return false;
						}

						for (int y = az; y != az + sizeA; y++)
						{
							for (int w = ax; w != ax + sizeA; w++)
							{
								int dist = UnityEngine.Mathf.Abs(bx - w) + UnityEngine.Mathf.Abs(bz - y);
								if (dist < minDist)
								{
									minDist = dist;
									bestAz = y;
									bestAx = w;
								}
							}
						}
					}

					ax = bestAx;
					az = bestAz;
					bx = bestBx;
					bz = bestBz;
					if (minDist == 0xff)
					{
						return false;
					}
				}

				int distance = UnityEngine.Mathf.Abs(bx - ax) + UnityEngine.Mathf.Abs(bz - az);
				if (distance != 1)
				{
					return false;
				}

				return true;
			}

			return false;
		}

		public GodUnit GetLinkGodUnit()
		{
			GodData data = m_Data;
			if (data != null && m_Parent != null)
			{
				if (m_Parent.CheckStatus(Unit.Status.Engaging))
				{
					data = data.MainData;
				}
			}

			GodData linkData = StructData<GodData>.TryGet(data.LinkGid);
			return GodPool.TryGet(linkData, false);
		}

		public SkillData GetEngageAttack(Unit unit)
		{
			if (unit == null)
			{
				return null;
			}

			SkillData skill = null;
			if (unit.GetCurrentGodState() == GodState.Rampage)
			{
				skill = StructData<SkillData>.TryGet(ActualData.EngageAttackRampage);
			}

			if (IsAround(m_Parent, m_Child))
			{
				skill = StructData<SkillData>.TryGet(ActualData.EngageAttackLink);
			}

			GodUnit linkGodUnit = GetLinkGodUnit();
			if (linkGodUnit != null)
			{
				if (IsAround(linkGodUnit.m_Parent, unit))
				{
					skill = StructData<SkillData>.TryGet(ActualData.EngageAttackLink);
				}
			}

			if (skill == null)
			{
				skill = StructData<SkillData>.TryGet(ActualData.EngageAttack);
				if (skill == null)
				{
					return null;
				}
			}

			return skill.GetStyleSkill(unit.Job.Style);
		}

		public SkillArray GetEngageSkills(Unit unit)
		{
			GodBond bond = m_Bonds.Get(unit);
			SkillArray skills = null;
			if (bond != null)
			{
				if (bond.EngageSkills.Count < 1)
				{
					return null;
				}

				skills = bond.EngageSkills;
			}

			return skills;
		}

		public List<ItemData> GetEngageItems(Unit unit)
		{
			GodBond bond = m_Bonds.Get(unit);
			if (bond == null)
			{
				return s_NullItems;
			}

			return bond.GetEngageItems(unit.Job.Style);
		}

		public List<ItemData> GetEngageItems()
		{
			return GetEngageItems(m_Parent);
		}

		public SkillArray GetSyncroSkills(Unit unit)
		{
			GodBond bond = m_Bonds.Get(unit);
			if (bond == null)
			{
				return s_NullSkills;
			}

			if (unit.GetStatus().Test(Unit.Status.Engaging))
			{
				m_SyncroSkills.Copy(bond.EngageSkills);
			}
			else
			{
				m_SyncroSkills.Copy(bond.SynchroSkills);
			}

			if (m_Data.ChangeData.Length > 1)
			{
				m_SyncroSkills.Change(m_Data.ChangeIndex);
			}

			return m_SyncroSkills;
		}

		public SkillArray GetSyncroSkills()
		{
			return GetSyncroSkills(m_Parent);
		}

		public void AddGodWeaponRefineEnhance(string iid, CapabilitySbyte capability)
		{
			GodWeaponRefineLevels levels;
			if (m_WeaponRefineLevels.TryGetValue(iid, out levels) && levels != null)
			{
				var list = StructDataArray<GodWeaponRefineData>.TryGet(iid);
				if (list != null)
				{
					int level = levels.m_Tech;
					int index = level - 2;
					if (level > 1 && index < list.Count)
					{
						var data = list[index];
						if (data != null)
						{
							capability.AddTech(data.Tech);
						}
					}

					level = levels.m_Quick;
					index = level - 2;
					if (level > 1 && index < list.Count)
					{
						var data = list[index];
						if (data != null)
						{
							capability.AddQuick(data.Quick);
						}
					}

					level = levels.m_Def;
					index = level - 2;
					if (level > 1 && index < list.Count)
					{
						var data = list[index];
						if (data != null)
						{
							capability.AddDef(data.Def);
						}
					}

					level = levels.m_Mdef;
					index = level - 2;
					if (level > 1 && index < list.Count)
					{
						var data = list[index];
						if (data != null)
						{
							capability.AddMdef(data.Mdef);
						}
					}
				}
			}
		}

		public string GetGodWeaponRefineSkill(string iid)
		{
			GodWeaponRefineLevels levels;
			if (m_WeaponRefineLevels.TryGetValue(iid, out levels))
			{
				if (levels == null)
				{
					return null;
				}

				return levels.m_Sid;
			}

			return null;
		}

		public GodWeaponRefineResult TryGetGodWeaponRefineResult(string iid)
		{
			if (string.IsNullOrEmpty(iid))
			{
				return null;
			}

			GodWeaponRefineResult result;
			if (!m_WeaponRefineResults.TryGetValue(iid, out result))
			{
				return null;
			}

			return result;
		}

		public CapabilitySbyte TryGetGodWeaponRefineResultEnhance(string iid)
		{
			GodWeaponRefineResult result = null;
			if (!string.IsNullOrEmpty(iid))
			{
				bool found = m_WeaponRefineResults.TryGetValue(iid, out result);
				if (result != null && found)
				{
					return result.m_Enhance;
				}
			}

			return null;
		}

		public SkillArray TryGetGodWeaponRefineResultEquipSkills(string iid, bool isEnchant)
		{
			GodWeaponRefineResult result = null;
			if (!string.IsNullOrEmpty(iid) && !m_WeaponRefineResults.TryGetValue(iid, out result))
			{
				result = null;
			}

			if (isEnchant)
			{
				if (result != null)
				{
					return result.m_EnchantSkills;
				}
			}
			else if (result != null)
			{
				return result.m_EquipSkills;
			}

			return null;
		}

		public override void OnSerialize(Stream stream)
{}
		public override void OnDeserialize(Stream stream, int version)
{}
		public GodUnit()
		{
			m_SynchroCounts = new Dictionary<string, int>(0x20);
			m_WeaponRefineLevels = new Dictionary<string, GodWeaponRefineLevels>(10);
			m_WeaponRefineResults = new Dictionary<string, GodWeaponRefineResult>(10);
			m_SyncroSkills = new SkillArray();
		}

		static GodUnit()
		{
			s_NullItems = new List<ItemData>();
			s_NullSkills = new SkillArray();
		}
	}
}
