using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class BattleInfo : IDisposable
	{
		[Flags]
		public enum Flags
		{
			Simulation = 1,
			Warmup = 2,
			Alone = 4,
			Event = 8,
			Dance = 0x10,
			Training = 0x20,
			Rod = 0x40,
			Destroy = 0x80,
			MultiBattle = 0x100,
			BowCannon = 0x200,
			MagicCannon = 0x400,
			FireCannon = 0x800,
			EngageAttack = 0x1000,
			Traial = 0x2000,
			IgnoreRange = 0x4000,
			IgnorePosition = 0x8000,
			IgnoreOffensePosition = 0x10000,
			IgnoreRevenge = 0x20000,
			IgnoreBreak = 0x40000,
			IgnoreTerrain = 0x80000,
			IgnoreSupport = 0x100000,
			IgnoreBlow = 0x200000,
			IgnoreChain = 0x400000,
			IgnoreSkill = 0x800000,
			HideCombatGauge = 0x1000000,
			SkipCombatGrow = 0x2000000,
			FullBullet = 0x4000000,
			Summon = 0x8000000,
			Enchant = 0x10000000,
			CannonMask = 0xE00
		}

		public class FlagField : BitFieldTemplate32<Flags>
		{
			protected override int ToInt(Flags value)
			{
				return (int)value;
			}

			public FlagField()
			{
				;
			}
		}

		public class BattleInfoSideArray : BattleSide.ContainerArray<BattleInfoSide>
		{
			public BattleInfoSideArray()
			{
				;
			}
		}

		public struct SupportData
		{
			public Unit unit;
			public BattleInfoSide.Status status;
		}

		public class SupportList : List<SupportData>
		{
			private Unit m_Offense;
			private Unit m_Defense;
			private Comparison<SupportData> m_Compare;
			public SupportList() : base(0x20)
			{
				m_Compare = Compare;
			}

			private int Compare(SupportData a, SupportData b)
			{
				Unit unitA = a.unit;
				Unit unitB = b.unit;
				int defenseA = Map.GetRange(unitA, m_Defense);
				int defenseB = Map.GetRange(unitB, m_Defense);
				int offenseA = Map.GetRange(unitA, m_Offense);
				int offenseB = Map.GetRange(unitB, m_Offense);
				int scoreA = offenseA - defenseA * 256;
				int scoreB = offenseB - defenseB * 256;
				if (unitA.GetStatus().Test(Unit.Status.Vision))
				{
					scoreA += 0x10000;
				}

				if (unitB.GetStatus().Test(Unit.Status.Vision))
				{
					scoreB += 0x10000;
				}

				if (((int)a.status & 0x10000) != 0)
				{
					scoreA -= 0x10000;
				}

				if (((int)b.status & 0x10000) != 0)
				{
					scoreB -= 0x10000;
				}

				return scoreA - scoreB;
			}
		}

		public const int CriticalFactor = 3;
		private FlagField m_Flag;
		private BattleInfoSideArray m_Sides;
		private SupportList m_Supports;
		private BattleInfoEnum m_MainUnitEnum;
		private BattleInfoEnum m_WholeUnitEnum;
		private BattleInfoEnum m_ChainOffenseEnum;
		private BattleInfoEnum m_ChainDefenseEnum;
		private BattleInfoEnum m_ChainUnitEnum;
		private List<SkillData> m_TempSkills;
		public int Range {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int BattleCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public BattleScene.Result SceneResult {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public BattleSide.Type ChainAttackSide {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainAttackCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainGuardCount {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainAttackDefeat {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainAttackHit {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainAttackCritical {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public int ChainAttackDamage {[MethodImpl((MethodImplOptions)256)]
			get; set; }
		public PersonData.Ranks SummonRank {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public PersonData.Colors SummonColor {[MethodImpl((MethodImplOptions)256)]
			get; private set; }

		private BattleSide.Type m_GuardSide;
		private MapFor.RangeFunction m_GuardFunc;

		public BattleInfo()
		{
			m_Flag = new FlagField();
			m_Sides = new BattleInfoSideArray();
			m_Supports = new SupportList();
			m_TempSkills = new System.Collections.Generic.List<SkillData>(8);
			for (int index = 0; index < 30; index++)
			{
				m_Sides[(BattleSide.Type)index] = new BattleInfoSide(this, (BattleSide.Type)index);
			}

			for (int index = 0; index < 30; index++)
			{
				BattleInfoSide side = m_Sides[(BattleSide.Type)index];
				side.Parent = m_Sides[BattleSide.Parent((BattleSide.Type)index)];
				side.Reverse = m_Sides[BattleSide.Reverse((BattleSide.Type)index)];
			}

			m_GuardFunc = new MapFor.RangeFunction(SearchGuard);
			m_MainUnitEnum = new BattleInfoEnum(this, (BattleSide.Type)0, (BattleSide.Type)1);
			m_WholeUnitEnum = new BattleInfoEnum(this, (BattleSide.Type)0, (BattleSide.Type)29);
			m_ChainOffenseEnum = new BattleInfoEnum(this, (BattleSide.Type)2, (BattleSide.Type)25);
			m_ChainDefenseEnum = new BattleInfoEnum(this, (BattleSide.Type)26, (BattleSide.Type)29);
			m_ChainUnitEnum = new BattleInfoEnum(this, (BattleSide.Type)2, (BattleSide.Type)29);
			Reset(0);
		}

		public void Dispose()
		{
			m_Flag.Reset(0);
			Range = 0;
			BattleCount = 0;
			SceneResult = BattleScene.Result.None;
			ChainAttackSide = BattleSide.Type.None;
			ChainAttackCritical = 0;
			ChainAttackDamage = 0;
			SummonRank = PersonData.Ranks.None;
			SummonColor = PersonData.Colors.None;
			ChainAttackCount = 0;
			ChainGuardCount = 0;
			ChainAttackDefeat = 0;
			ChainAttackHit = 0;
			for (int i = 0; i != 30; i++)
			{
				m_Sides[i].Clear();
			}
		}

		public void Reset(Flags flags = (Flags)0)
		{
			m_Flag.Reset(flags);
			Range = 0;
			BattleCount = 0;
			SceneResult = BattleScene.Result.None;
			ChainAttackSide = BattleSide.Type.None;
			ChainAttackCritical = 0;
			ChainAttackDamage = 0;
			SummonRank = PersonData.Ranks.None;
			SummonColor = PersonData.Colors.None;
			ChainAttackCount = 0;
			ChainGuardCount = 0;
			ChainAttackDefeat = 0;
			ChainAttackHit = 0;
			for (int i = 0; i != 30; i++)
			{
				m_Sides[i].Clear();
			}
		}

		private static Unit TryGetSupportUnit(BattleInfoSide current, int x, int z)
		{
			if (SingletonClass<MapImage>.Instance == null)
			{
				return null;
			}

			MapImage image = SingletonClass<MapImage>.Instance;
			if (((image.PlayAreaZ2 - z) * (z - image.PlayAreaZ1) | (image.PlayAreaX2 - x) * (x - image.PlayAreaX1)) < 0)
			{
				return null;
			}

			Unit unit = SingletonClass<MapImage>.Instance.Unit.GetUnit(x, z);
			if (unit == null)
			{
				return null;
			}

			if (unit.ForceType != current.Unit.ForceType)
			{
				return null;
			}

			if (!unit.GetStatus().Test(Unit.Status.NotTarget) && (unit.HpStockCount + unit.ExtraHpStockCount == 0 || unit.Hp != 0))
			{
				if (SingletonClass<MapImage>.Instance)
				{
					MapImage mapImage = SingletonClass<MapImage>.Instance;
					int unitX = unit.X;
					int unitZ = unit.Z;
					if (((mapImage.PlayAreaZ2 - unitZ) * (unitZ - mapImage.PlayAreaZ1) | (mapImage.PlayAreaX2 - unitX) * (unitX - mapImage.PlayAreaX1)) < 0)
					{
						return null;
					}

					TerrainData terrain = StructData<TerrainData>.TryGet(mapImage.Terrain.Get(unitX, unitZ));
					if (terrain.IsNotTarget())
					{
						return null;
					}
				}

				return unit;
			}

			return null;
		}

		private static SkillData GetChianSkill(Unit chain)
		{
			if (chain.GetStatus().Test(Unit.Status.ChainGuard))
			{
				SkillArray maskSkill = chain.MaskSkill;
				if ((maskSkill.Flags & SkillData.Flags.IgnoreEngageAttacking) != 0)
				{
					for (int i = 0; i < maskSkill.Count; i++)
					{
						SkillData skill = maskSkill[i];
						if ((skill.Flag & SkillData.Flags.IgnoreEngageAttacking) != 0)
						{
							return skill;
						}
					}
				}
			}
			else if (chain.GetStatus().Test(Unit.Status.DualGuard))
			{
				SkillArray maskSkill = chain.MaskSkill;
				if ((maskSkill.Flags & SkillData.Flags.IgnoreNoEngageAttacking) != 0)
				{
					for (int i = 0; i < maskSkill.Count; i++)
					{
						SkillData skill = maskSkill[i];
						if ((skill.Flag & SkillData.Flags.IgnoreNoEngageAttacking) != 0)
						{
							return skill;
						}
					}
				}
			}

			return null;
		}

		private bool CanChainGuard(Unit unit, Unit chain)
		{
			if (!chain.GetStatus().Test(Unit.Status.GuardMask))
			{
				return false;
			}

			int chainForce = chain.Force != null ? (int)chain.Force.ForceType : 7;
			int unitForce = unit.Force != null ? (int)unit.Force.ForceType : 7;
			if (chainForce != unitForce)
			{
				return false;
			}

			if (chain.GetStatus().Test(Unit.Status.NotTarget))
			{
				return false;
			}

			if (chain.ExtraHpStockCount + chain.PlainHpStockCount != 0 && chain.Hp == 0)
			{
				return false;
			}

			if (SingletonClass<MapImage>.Instance)
			{
				MapImage mapImage = SingletonClass<MapImage>.Instance;
				int x = chain.X;
				int z = chain.Z;
				if (((mapImage.PlayAreaZ2 - z) * (z - mapImage.PlayAreaZ1) | (mapImage.PlayAreaX2 - x) * (x - mapImage.PlayAreaX1)) < 0)
				{
					return false;
				}

				TerrainData terrain = StructData<TerrainData>.TryGet(mapImage.Terrain.Get(x, z));
				if (terrain.IsNotTarget())
				{
					return false;
				}
			}

			SkillArray maskSkill = chain.MaskSkill;
			if (((int)maskSkill.GetBadStates() & 0x4d0) != 0)
			{
				return false;
			}

			if ((maskSkill.Flags & (SkillData.Flags.AllowChainGuard | SkillData.Flags.AllowEngageGuard)) == 0)
			{
				return false;
			}

			if (((int)maskSkill.GetBadStates() & 0x4d0) != 0)
			{
				return false;
			}

			bool skipHpCheck = false;
			if ((maskSkill.Flags & SkillData.Flags.AllowEngageGuard) != 0)
			{
				if (chain.GetStatus().Test(Unit.Status.Engaging | Unit.Status.Summon))
				{
					skipHpCheck = true;
				}
			}

			if (!skipHpCheck)
			{
				if ((chain.MaskSkill.Flags & SkillData.Flags.AllowChainGuard) == 0)
				{
					return false;
				}

				if (chain.Hp != chain.GetMaxHp())
				{
					return false;
				}

				if (chain.Hp < 2)
				{
					return false;
				}
			}

			SkillData skill = GetChianSkill(chain);
			if (skill != null && skill.IsCondition(chain, unit))
			{
				return true;
			}

			return false;
		}

		private BattleSide.Type CalcSupportDefense(BattleSide.Type support, int x, int z, BattleInfoSide current)
		{
			if (support < (BattleSide.Type)30)
			{
				Unit chain = TryGetSupportUnit(current, x, z);
				if (chain != null && CanChainGuard(chain, current.Unit))
				{
					m_Sides[support].SetUnit(chain, chain.X, chain.Z);
					m_Sides[support].SetUnitItem(chain.ItemList.GetEquipped());
					m_Sides[support].SetTerrain(chain.X, chain.Z);
					m_Sides[support].GetStatus().Set((BattleInfoSide.Status)0x28);
					support++;
				}
			}

			return support;
		}

		private void SearchGuard(int x, int z, int range)
		{
			m_GuardSide = CalcSupportDefense(m_GuardSide, x, z, m_Sides[1]);
		}

		[MethodImpl((MethodImplOptions)256)]
		public FlagField GetFlag()
		{
			return m_Flag;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsFlag(Flags flag)
		{
			return m_Flag.Test(flag);
		}

		[MethodImpl((MethodImplOptions)256)]
		public BattleInfoSide GetSide(BattleSide.Type type)
		{
			return m_Sides[type];
		}

		[MethodImpl((MethodImplOptions)256)]
		public BattleInfoSide GetSide(int index)
		{
			return m_Sides[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public BattleInfoSide GetReverseSide(BattleSide.Type type)
		{
			return m_Sides[BattleSide.Reverse(type)];
		}

		public BattleInfoEnum GetMainUnitEnum()
		{
			return m_MainUnitEnum;
		}
	}
}
