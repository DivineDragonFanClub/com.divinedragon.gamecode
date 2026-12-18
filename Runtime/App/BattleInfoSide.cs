using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class BattleInfoSide
	{
		[Flags]
		public enum Status
		{
			Offense = 1,
			Defense = 2,
			ChainAttack = 4,
			ChainGuard = 8,
			EngageLink = 0x10,
			IgnorePosition = 0x20,
			IgnoreRange = 0x40,
			Magic = 0x80,
			Rod = 0x100,
			HealRod = 0x200,
			InterferenceRod = 0x400,
			LongRange = 0x800,
			NotWeapon = 0x1000,
			NotAttack = 0x2000,
			NotStun = 0x4000,
			MoveChainAttack = 0x8000,
			HauntChainAttack = 0x10000,
			ExpBattle = 0x20000,
			ExpDestroy = 0x40000,
			ExpRod = 0x80000,
			ExpRodMiss = 0x100000,
			GiveExpBattle = 0x200000,
			Gained = 0x800000,
			Dead = 0x1000000,
			ChainAttacked = 0x2000000,
			ChainGuarded = 0x4000000,
			Blown = 0x8000000,
			Bounced = 0x10000000,
			Breaked = 0x20000000,
			Interrupting = 0x40000000,
			ChangeDragon = int.MinValue,
			MaskNoAttack = 0x3100,
			MaskExp = 0x1E0000,
			MaskChain = 0xC
		}

		public sealed class BitFieldStatus : BitFieldTemplate32<Status>
		{
			protected override int ToInt(Status value)
			{
				return (int)value;
			}

			public BitFieldStatus()
			{
				;
			}
		}

		private BattleInfo m_Info;
		private BattleSide.Type m_SideType;
		private Unit m_Unit;
		private UnitItem m_UnitItem;
		private UnitItem m_SpecifiedItem;
		private int m_X;
		private int m_Z;
		private TerrainData m_Terrain;
		private TerrainData m_Overlap;
		private BitFieldStatus m_Status;
		private BattleDetail m_Detail;
		private Pool.Hierarchy<BattleDetail> m_Hierarchy;
		private SupportCalculator m_Support;
		private BattleInfoSide m_Parent;
		private BattleInfoSide m_Reverse;
		private BattleDestory m_Destroy;
		private SkillArray m_MaskSkill;
		public int Level {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int Hp {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int GainExp {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public float DropItemRatio {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int PickupItemIndex {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int Damage {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int Heal {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int BattleTimes {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int TotalOrder {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int TotalAction {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int TotalAttack {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int TotalDamage {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public BattleScene.Result TotalResult {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int Temporary {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int Stun {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int EngageCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int EngageFirstCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int BlownDistance {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int WeaponExpend {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ExpendCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }

		private static readonly int ContinueCondition = "追撃条件".GetHashCode();

		public BattleSide.Type SideType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_SideType;
			}
		}

		public BattleInfoSide Parent
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Parent;
			}

			set
			{
				m_Parent = value;
			}
		}

		public BattleInfoSide Reverse
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Reverse;
			}

			set
			{
				m_Reverse = value;
			}
		}

		public Unit Unit
		{
			get
			{
				return m_Unit;
			}
		}

		public Force.Type ForceType
		{
			get
			{
				if (m_Unit != null && m_Unit.Force != null)
				{
					return m_Unit.Force.ForceType;
				}

				return (Force.Type)7;
			}
		}

		public UnitItem UnitItem
		{
			get
			{
				if (!m_SpecifiedItem.IsEmpty())
				{
					return m_SpecifiedItem;
				}

				return m_UnitItem;
			}
		}

		public GodUnit GodUnit
		{
			get
			{
				Unit unit = m_Unit;
				if (unit == null)
				{
					return null;
				}

				return unit.GodUnit;
			}
		}

		public int X
		{
			get
			{
				return m_X;
			}

			set
			{
				m_X = value;
			}
		}

		public int Z
		{
			get
			{
				return m_Z;
			}

			set
			{
				m_Z = value;
			}
		}

		public BattleDetail Detail
		{
			get
			{
				return m_Detail;
			}
		}

		public int NowHp
		{
			get
			{
				if (m_Unit != null)
				{
					return m_Unit.Hp;
				}

				return m_Destroy.Hp;
			}
		}

		public int MaxHp
		{
			get
			{
				if (m_Unit != null)
				{
					return m_Unit.GetMaxHp();
				}

				if (m_Destroy.Inspector != null)
				{
					return m_Destroy.Inspector.MaxHp;
				}

				if (m_Destroy.Overlap != null)
				{
					return m_Destroy.Overlap.MaxHp;
				}

				return 0;
			}
		}

		public BattleInfoSide(BattleInfo info, BattleSide.Type side)
		{
			m_Info = info;
			m_SideType = side;
			m_UnitItem = new UnitItem();
			m_SpecifiedItem = new UnitItem();
			m_Status = new BitFieldStatus();
			m_Support = new SupportCalculator();
			m_Parent = null;
			m_Reverse = null;
			m_Destroy = new BattleDestory();
			m_MaskSkill = new SkillArray();
			m_Hierarchy = new Pool.Hierarchy<BattleDetail>(8);
			m_Detail = m_Hierarchy.Push();
			Clear();
		}

		public Vector3 GetCenterPosition()
		{
			UnityEngine.Vector3 position;
			if (m_Unit == null)
			{
				position = new UnityEngine.Vector3((m_X + 256) * 5f + 2.5f - 1280f, 0f, (m_Z + 256) * 5f + 2.5f - 1280f);
				position.y = Map.GetHeight(position.x, position.z);
				return position;
			}

			return m_Unit.CellCenterPosition;
		}

		public void Clear()
		{
			m_Unit = null;
			m_UnitItem.Clear();
			m_SpecifiedItem.Clear();
			m_X = -1;
			m_Z = -1;
			m_Terrain = null;
			m_Overlap = null;
			m_Status.Value = 0;
			m_Detail.Clear();
			m_Support.Clear();
			m_Destroy.Inspector = null;
			m_Destroy.Overlap = null;
			m_MaskSkill.Clear();
			Level = 0;
			Hp = 0;
			GainExp = 0;
			ExpendCount = 0;
			DropItemRatio = 0f;
			PickupItemIndex = 0;
			Damage = 0;
			Heal = 0;
			BattleTimes = 0;
			TotalOrder = 0;
			TotalAction = 0;
			TotalAttack = 0;
			TotalDamage = 0;
			TotalResult = 0;
			Temporary = 0;
			Stun = 0;
			EngageCount = 0;
			EngageFirstCount = 0;
			BlownDistance = 0;
			WeaponExpend = 0;
		}

		public void SetUnit(Unit unit, int x, int z)
		{
			m_Unit = unit;
			m_X = x;
			m_Z = z;
			SetUnitSkill(unit);
		}

		public void SetUnitItem(UnitItem unitItem)
		{
			if (unitItem != null)
			{
				m_UnitItem.New(unitItem);
			}
			else
			{
				m_UnitItem.Clear();
			}
		}

		public void SetUnitSkill(Unit unit)
		{
			if (unit == null)
			{
				m_MaskSkill.Clear();
				return;
			}

			m_MaskSkill.Copy(unit.MaskSkill);
		}

		public void SetTerrain(int x, int z)
		{
			if (!m_Status.Test(Status.IgnorePosition) && !m_Info.IsFlag(BattleInfo.Flags.IgnoreTerrain | BattleInfo.Flags.Training) && m_Unit != null)
			{
				MapImage image = SingletonClass<MapImage>.Instance;
				if (image != null)
				{
					image = SingletonClass<MapImage>.Instance;
					if (((image.Z2 - z) * (z - image.Z1) | (image.X2 - x) * (x - image.X1)) >= 0)
					{
						image = SingletonClass<MapImage>.Instance;
						m_Terrain = StructData<TerrainData>.Get(image.Terrain.Get(x, z));
						m_Overlap = MapOverlap.GetTerrain(x, z);
						if (m_Unit.IsTerrainInvalid(m_Terrain))
						{
							m_Terrain = null;
						}

						if (!m_Unit.IsTerrainInvalid(m_Overlap))
						{
							return;
						}

						m_Overlap = null;
						return;
					}
				}
			}

			m_Terrain = null;
			m_Overlap = null;
		}

		public BitFieldStatus GetStatus()
		{
			return m_Status;
		}

		public Unit GetParticipationUnit()
		{
			if ((uint)((int)m_SideType - 2) < 28U)
			{
				if (m_Status.Not(Status.EngageLink | Status.ChainAttacked | Status.ChainGuarded))
				{
					return null;
				}
			}

			return m_Unit;
		}

		public static implicit operator BattleSide.Type(BattleInfoSide side)
		{
			return side.m_SideType;
		}

		static BattleInfoSide()
		{
			ContinueCondition = "追撃条件".GetHashCode();
		}
	}
}
