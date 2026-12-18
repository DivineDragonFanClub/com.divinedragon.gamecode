using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public sealed class SkillData : StructCalculatorData<SkillData>
	{

		[Flags]
		public enum Attrs
		{
			None = 0,
			Walk = 1,
			Horse = 2,
			Heavy = 4,
			Fly = 8,
			Dragon = 0x10,
			Evil = 0x20,
			Morph = 0x40,
			Mediuth = 0x80,
			Duma = 0x100,
			Loptous = 0x200,
			Veld = 0x400,
			Idenn = 0x800,
			Nergal = 0x1000,
			Fodeth = 0x2000,
			Ashnard = 0x4000,
			Astarte = 0x8000,
			Gimle = 0x10000,
			Hydra = 0x20000,
			Nemesis = 0x40000
		}

		public enum Timings
		{
			None,
			Always,
			BattleBefore,
			BattleDetail,
			BattleInvoke,
			BattleStart,
			OrderStart,
			ActionStart,
			AttackStart,
			AttackBranch,
			HitBefore,
			HitAfter,
			HitAffect,
			AttackEnd,
			ActionEnd,
			OrderEnd,
			BattleEnd,
			BattleResult,
			BattleAfter,
			Around,
			Support,
			BattleCommand,
			ActionCommand,
			OverlapCommand,
			SupportCommand,
			FixedNone,
			FixedDone,
			PhaseStart
		}

		[Flags]
		public enum TimingMasks
		{
			None = 0,
			Full = 0xFFFFF
		}

		[Flags]
		public enum CycleMasks
		{
			None = 0,
			Full = 0xFFFFF
		}

		public enum Stands
		{
			None,
			Offence,
			Defence
		}

		public enum Actions
		{
			None,
			Offence,
			Defence
		}

		public enum Targets
		{
			Target,
			Enemy,
			Friend,
			Destroy,
			Pierce,
			Range,
			Around,
			Overlap
		}

		public enum Cycles
		{
			None,
			Map,
			PhaseBefore,
			PhaseAfter,
			Fixed,
			Engaged,
			Battled,
			BattledOf,
			BattledDf
		}

		public enum Operations
		{
			None,
			Equal,
			Add,
			Sub,
			Mul,
			Div
		}

		public enum Works
		{
			None,
			ItemHealScale,
			JobGrowChange,
			TotalGrowChange
		}

		public enum Zocs
		{
			None,
			CostMin,
			CostMax,
			NotMove
		}

		[Flags]
		public enum Layers
		{
			A = 1,
			B = 2,
			C = 4,
			D = 8
		}

		[Flags]
		public enum States
		{
			None = 0,
			Poison = 1,
			DeadlyPoison = 2,
			SeverePoison = 4,
			Heal = 8,
			Sleep = 0x10,
			Silence = 0x20,
			Charm = 0x40,
			Confusion = 0x80,
			Freeze = 0x100,
			Weakness = 0x200,
			Stun = 0x400,
			Interact = 0x800,
			Decoy = 0x1000,
			NotEnhance = 0x2000,
			Enhance = 0x10000,
			Immovable = 0x20000,
			NotMove = 0x40000,
			NotWeaponWeight = 0x80000,
			NotChainAttacked = 0x100000,
			IgnoreDebug = int.MinValue,
			PoisonMask = 7
		}

		[Flags]
		public enum Flags : long
		{
			Invisible = 1L,
			EngageAttack = 2L,
			EngageCharge = 4L,
			EngageLink = 8L,
			EngageWait = 0x10L,
			EngageSummon = 0x20L,
			IgnoreEngageAttacking = 0x40L,
			IgnoreNoEngageAttacking = 0x80L,
			EnableChaining = 0x100L,
			EnableDestory = 0x200L,
			EnableCannon = 0x400L,
			EnableRod = 0x800L,
			IgnoreAlone = 0x1000L,
			IgnoreMultiAttacking = 0x2000L,
			IgnoreTraining = 0x4000L,
			IgnoreTraial = 0x8000L,
			IgnoreSimulation = 0x10000L,
			ExclusiveDance = 0x20000L,
			RevengeAutoEquip = 0x40000L,
			SwapOrder = 0x80000L,
			InterruptOrder = 0x100000L,
			ContinueBattle = 0x200000L,
			ForceLateOrder = 0x400000L,
			EachSupport = 0x800000L,
			Reactable = 0x1000000L,
			Remagicable = 0x2000000L,
			BeforeMove = 0x4000000L,
			AllowChainAttack = 0x8000000L,
			AllowChainGuard = 0x10000000L,
			AllowEngageGuard = 0x20000000L,
			ForceChainAttack = 0x40000000L,
			JoinChainAttack = 0x80000000L,
			RangeReliance = 0x100000000L,
			PickupReliance = 0x200000000L,
			MoveCostFree = 0x400000000L,
			MoveEnemyPass = 0x800000000L,
			ResetDisorder = 0x1000000000L,
			ItemHealAround = 0x2000000000L,
			ItemHealGive = 0x4000000000L,
			SelfHealRod = 0x8000000000L,
			OnlyRecvoerRod = 0x10000000000L,
			DecayEnhance = 0x20000000000L,
			SubEngageCountLimit = 0x40000000000L,
			ReverseCount = 0x80000000000L,
			ReCooking = 0x100000000000L,
			BasisSkill = 0x200000000000L,
			Unstoppable = 0x400000000000L,
			HideChangeGod = 0x800000000000L,
			OverExpChange = 0x1000000000000L,
			MoveFly = 0x2000000000000L,
			ViewRestriction = 0x4000000000000L,
			HasIconBmap = 0x20000000000000L,
			HasContract = 0x40000000000000L,
			HauntChainAttack = 0x80000000000000L,
			HasRootCommand = 0x100000000000000L,
			HasZOC = 0x200000000000000L,
			HasWork = 0x400000000000000L,
			HasVision = 0x800000000000000L,
			NotCondition = 0x1000000000000000L,
			HasCondition = 0x2000000000000000L,
			HasEnhance = 0x4000000000000000L,
			HasRangeTarget = long.MinValue,
			IgnoreMask = 0x1F0C0L
		}

		[Flags]
		public enum PrivateFlags
		{
			StyleSkill = 1,
			CanOverride = 2,
			HasEffect = 4
		}

		public enum IconKinds
		{
			None,
			Efficacy,
			Category
		}

		public enum GiveTargets
		{
			Target,
			Self,
			Chain,
			Around,
			Dance
		}

		public enum Categorys
		{
			None,
			Person,
			Job,
			Item,
			Equip,
			God,
			Ring,
			Hub,
			Support,
			Battle,
			Private,
			Inheritance,
			Command
		}

		public enum AroundCenters
		{
			None,
			Self,
			Target,
			Link
		}

		public enum AroundTargets
		{
			None,
			Friend,
			Enemy,
			Both
		}

		[Flags]
		public enum Frequencies
		{
			Every = 1,
			First = 2,
			Last = 4,
			Mask = 7
		}

		private class Func
		{
			public string Name;
			public Operations Operation;
			public CalculatorCommand SetCommand;
			public CalculatorCommand GetCommand;
			public Func()
			{
			}
		}

		public const int PhaseCycle = 3;
		public string Sid { get; private set; }
		public string Name { get; private set; }
		public string Help { get; private set; }
		public string CommandName { get; private set; }
		public string CommandHelp { get; private set; }
		public string CommandWarning { get; private set; }
		public string RootCommandSid { get; private set; }
		public IconKinds IconKind { get; private set; }
		public string IconLabel { get; private set; }
		public string IconBmap { get; private set; }
		public Stands Stand { get; private set; }
		public Actions Action { get; private set; }
		public Timings Timing { get; private set; }
		public Targets Target { get; private set; }
		public string[] EquipIids { get; private set; }
		public int Group { get; private set; }
		public byte Priority { get; private set; }
		public Layers Layer { get; private set; }
		public sbyte Order { get; private set; }
		public Cycles Cycle { get; private set; }
		public Frequencies Frequency { get; private set; }
		public string Condition { get; private set; }
		public GiveTargets GiveTarget { get; private set; }
		public string GiveCondition { get; private set; }
		public string[] GiveSids { get; private set; }
		public string[] RemoveSids { get; private set; }
		public string[] SyncConditions { get; private set; }
		public string[] SyncSids { get; private set; }
		public string RebirthSid { get; private set; }
		public string EngageSid { get; private set; }
		public string[] ChangeSids { get; private set; }
		public string AttackRange { get; private set; }
		public string OverlapRange { get; private set; }
		public string OverlapTerrain { get; private set; }
		public string ZocRange { get; private set; }
		public Zocs ZocType { get; private set; }
		public string CooperationSkill { get; private set; }
		public string HorseSkill { get; private set; }
		public string CovertSkill { get; private set; }
		public string HeavySkill { get; private set; }
		public string FlySkill { get; private set; }
		public string MagicSkill { get; private set; }
		public string PranaSkill { get; private set; }
		public string DragonSkill { get; private set; }
		public string[] ActNames { get; private set; }
		public string[] ActOperations { get; private set; }
		public string[] ActValues { get; private set; }
		public AroundCenters AroundCenter { get; private set; }
		public AroundTargets AroundTarget { get; private set; }
		public string AroundCondition { get; private set; }
		public string AroundName { get; private set; }
		public string AroundOperation { get; private set; }
		public string AroundValue { get; private set; }
		public States BadState { get; private set; }
		public States BadIgnore { get; private set; }
		public Attrs Efficacy { get; private set; }
		public Attrs EfficacyIgnore { get; private set; }
		public int EfficacyValue { get; private set; }
		public Flags Flag {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public PrivateFlags PrivateFlag {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public Works Work { get; private set; }
		public string WorkOperation { get; private set; }
		public float WorkValue { get; private set; }
		public int Power { get; private set; }
		public int Life { get; private set; }
		public int Cost { get; private set; }
		public int Rewarp { get; private set; }
		public int Removable { get; private set; }
		public int VisionCount { get; private set; }
		public ItemData.Kinds RangeTarget { get; private set; }
		public int RangeI { get; private set; }
		public int RangeO { get; private set; }
		public int RangeAdd { get; private set; }
		public int RangeExtend { get; private set; }
		public int MoveSelf { get; private set; }
		public int MoveTarget { get; private set; }
		public sbyte EnhanceLevel { get; private set; }
		public CapabilitySbyte EnhanceValue { get; private set; }
		public WeaponMask WeaponProhibit { get; private set; }
		public WeaponLevels WeaponLevel { get; private set; }
		public string Effect { get; private set; }
		public ushort InheritanceCost { get; private set; }
		public ushort InheritanceSort { get; private set; }

		public SkillArray GiveSkills;
		public SkillArray RemoveSkills;
		public SkillArray SyncSkills;
		public SkillData RebirthSkill;
		public SkillData EngageSkill;
		public SkillData[] ChangeSkills;
		public SkillData LowSkill;
		public SkillData HighSkill;
		public SkillData RootCommandSkill;
		public TimingMasks TimingMask;
		public CycleMasks CycleMask;
		public int SortKey;
		private List<Func> m_ActFuncs;
		private List<Func> m_AroundFuncs;
		private SkillData[] m_StyleSkills;
		private WeaponMask m_WeaponLevelMask;
		private CalculatorCommand m_ConditionCommand;
		private CalculatorCommand m_GiveConditionCommand;
		private CalculatorCommand m_AroundConditionCommand;
		private CalculatorCommand[] m_SyncConditionCommands;
		private List<ItemData> m_EquipItems;
		private ItemData m_DefaultEquipItem;
		private string m_PrefixlessSid;
		private const int CommandMask = 6291456;
		private static SkillArray s_EfficacySkills = new SkillArray();
		private static SkillData s_HeroSkill = null;
		private static SkillData s_StunSkill = null;
		private static SkillData s_DanceSkill = null;
		private static SkillData s_MorphSkill = null;
		private static SkillData s_PoisonSkill = null;
		private static SkillData s_LeaderSkill = null;
		private static SkillData s_FangCurseSkill = null;
		private static SkillData s_EnchantSkill = null;
		private static SkillData s_EnchantmentSkill = null;
		private static SkillData s_ImmortalSkill = null;
		private static SkillData s_TransporterSkill = null;
		private static SkillData s_FullBulletSkill = null;
		private static SkillData s_ChainAttackGuardSkill = null;
		private static SkillData s_NotTerrainDamageSkill = null;
		private static SkillData s_GazeDiagonallySkill = null;
		private static SkillData s_MultiChangeSkill = null;
		public int InheritanceSortKey
		{
			get
			{
				return Index + InheritanceSort * 0x10000;
			}
		}

		protected override CalculatorManager Calculator
		{
			get
			{
				return SystemCalculatorInstance<GameCalculator>.Instance;
			}
		}

		public static SkillData HeroSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_HeroSkill;
			}
		}

		public static SkillData StunSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_StunSkill;
			}
		}

		public static SkillData MorphSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_MorphSkill;
			}
		}

		public static SkillData ImmortalSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_ImmortalSkill;
			}
		}

		public static SkillData GazeDiagonallySkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_GazeDiagonallySkill;
			}
		}

		public static void Load()
		{
			StructData<SkillData>.Load("Skill", "スキル", null);
		}

		public SkillData()
		{
			EnhanceValue = new CapabilitySbyte(0);
			GiveSkills = new SkillArray();
			RemoveSkills = new SkillArray();
			SyncSkills = new SkillArray();
			WeaponLevel = new WeaponLevels();
			m_ActFuncs = new List<Func>();
			m_AroundFuncs = new List<Func>();
			m_StyleSkills = new SkillData[Enum.GetNames(typeof(BattleStyle.Types)).Length];
			m_WeaponLevelMask = new WeaponMask();
			m_EquipItems = new List<ItemData>();
		}

		private static Operations GetOperations(string operation)
		{
			if (operation != null)
			{
				if (operation == "=")
				{
					return Operations.Equal;
				}

				if (operation == "+")
				{
					return Operations.Add;
				}

				if (operation == "-")
				{
					return Operations.Sub;
				}

				if (operation == "*")
				{
					return Operations.Mul;
				}

				if (operation == "/")
				{
					return Operations.Div;
				}
			}

			return Operations.None;
		}

		private Func CreateFunc(string header, int index, string name, string operation, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			if (SystemCalculatorInstance<GameCalculator>.Instance.FindCommand(name) == null)
			{
				return null;
			}

			Func func = new Func();
			func.Name = name;
			func.SetCommand = SystemCalculatorInstance<GameCalculator>.Instance.FindCommand(name);
			func.GetCommand = AddCommand(Sid + header + index.ToString(), value);
			func.Operation = GetOperations(operation);
			return func;
		}

		public override void OnBuild()
		{
			m_PrefixlessSid = Sid.Substring("SID_".Length);
			TimingMask = (TimingMasks)(1 << (int)Timing);
			CycleMask = (CycleMasks)(1 << (int)Cycle);
			if (((int)Cycle & -2) == 2)
			{
				Life = Life * 3;
			}

			if (IconLabel.IsNullOrEmpty())
			{
				IconLabel = m_PrefixlessSid;
			}

			m_WeaponLevelMask.Value = 0;
			if ((int)WeaponLevel[ItemData.Kinds.None] != 0)
			{
				m_WeaponLevelMask.Value |= 1;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Sword] != 0)
			{
				m_WeaponLevelMask.Value |= 2;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Lance] != 0)
			{
				m_WeaponLevelMask.Value |= 4;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Axe] != 0)
			{
				m_WeaponLevelMask.Value |= 8;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Bow] != 0)
			{
				m_WeaponLevelMask.Value |= 0x10;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Dagger] != 0)
			{
				m_WeaponLevelMask.Value |= 0x20;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Magic] != 0)
			{
				m_WeaponLevelMask.Value |= 0x40;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Rod] != 0)
			{
				m_WeaponLevelMask.Value |= 0x80;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Fist] != 0)
			{
				m_WeaponLevelMask.Value |= 0x100;
			}

			if ((int)WeaponLevel[ItemData.Kinds.Special] != 0)
			{
				m_WeaponLevelMask.Value |= 0x200;
			}

			Flag |= Condition != null ? (Flags)0x2000000000000000UL : (Flags)0x1000000000000000UL;
			if (Work != Works.None)
			{
				Flag |= (Flags)0x400000000000000UL;
			}

			if (ZocType != Zocs.None)
			{
				Flag |= (Flags)0x200000000000000UL;
			}

			if (RangeTarget != ItemData.Kinds.None)
			{
				Flag |= unchecked((Flags)0x8000000000000000UL);
			}

			if (0 < VisionCount)
			{
				Flag |= (Flags)0x800000000000000UL;
			}

			if (0 < EnhanceLevel)
			{
				Flag |= (Flags)0x4000000000000000UL;
			}

			if (!EnhanceValue.IsZero())
			{
				Flag |= (Flags)0x4000000000000000UL;
			}

			if (!string.IsNullOrEmpty(RootCommandSid))
			{
				Flag |= (Flags)0x100000000000000UL;
			}

			if (!string.IsNullOrEmpty(Effect) && Effect != "エフェクト無し")
			{
				PrivateFlag |= (PrivateFlags)4;
			}

			if (Sid.StartsWith("SID_半身"))
			{
				Flag |= (Flags)0x80000000000000UL;
			}

			if (Sid.StartsWith("SID_契約") && !Sid.Contains("効果"))
			{
				Flag |= (Flags)0x40000000000000UL;
			}

			if (!string.IsNullOrEmpty(IconBmap))
			{
				Flag |= (Flags)0x20000000000000UL;
			}

			SortKey = Index + (int)Timing * 0x40000 + Order * 0x800;
		}

		private SkillData[] CalcChangeSkills()
		{
			if (ChangeSids == null || ChangeSids.Length < 2)
			{
				return new SkillData[1]
				{
					this
				};
			}

			SkillData[] skills = new SkillData[ChangeSids.Length];
			for (int i = 0; i < ChangeSids.Length; i++)
			{
				string sid = ChangeSids[i];
				SkillData skill;
				if (string.IsNullOrEmpty(sid))
				{
					skill = null;
				}
				else
				{
					skill = StructData<SkillData>.Get(sid);
				}

				skills[i] = skill;
			}

			return skills;
		}

		public override void OnCompleted()
		{
			GiveSkills.Set(GiveSids, Categorys.None);
			RemoveSkills.Set(RemoveSids, Categorys.None);
			SyncSkills.Set(SyncSids, Categorys.None);
			RebirthSkill = string.IsNullOrEmpty(RebirthSid) ? null : StructData<SkillData>.Get(RebirthSid);
			EngageSkill = string.IsNullOrEmpty(EngageSid) ? null : StructData<SkillData>.Get(EngageSid);
			ChangeSkills = CalcChangeSkills();
			SetStyleSkill(BattleStyle.Types.None, null);
			SetStyleSkill(BattleStyle.Types.Cooperation, CooperationSkill);
			SetStyleSkill(BattleStyle.Types.Horse, HorseSkill);
			SetStyleSkill(BattleStyle.Types.Covert, CovertSkill);
			SetStyleSkill(BattleStyle.Types.Heavy, HeavySkill);
			SetStyleSkill(BattleStyle.Types.Fly, FlySkill);
			SetStyleSkill(BattleStyle.Types.Magic, MagicSkill);
			SetStyleSkill(BattleStyle.Types.Prana, PranaSkill);
			SetStyleSkill(BattleStyle.Types.Dragon, DragonSkill);
			RootCommandSkill = StructData<SkillData>.TryGet(RootCommandSid);
			if (Condition != null)
			{
				m_ConditionCommand = AddCommand(string.Concat(Sid, "条件"), Condition);
			}

			if (ActNames != null)
			{
				int count = ActNames.Length;
				if (count == ActOperations.Length && count == ActValues.Length && 0 < count)
				{
					for (int i = 0; i < ActNames.Length; i++)
					{
						Func func = CreateFunc("発動", i, ActNames[i], ActOperations[i], ActValues[i]);
						if (func != null)
						{
							m_ActFuncs.Add(func);
						}
					}
				}
			}

			if (!string.IsNullOrEmpty(AroundName))
			{
				Func aroundFunc = CreateFunc("周囲", 0, AroundName, AroundOperation, AroundValue);
				if (aroundFunc != null)
				{
					m_AroundFuncs.Add(aroundFunc);
				}
			}

			if (SyncSkills.Count > 0 && SyncConditions != null && SyncConditions.Length != 0 && SyncSkills.Count == SyncConditions.Length)
			{
				m_SyncConditionCommands = new CalculatorCommand[SyncSkills.Count];
				for (int i = 0; i < m_SyncConditionCommands.Length; i++)
				{
					m_SyncConditionCommands[i] = AddCommand(string.Concat(Sid, "習得条件", i.ToString()), SyncConditions[i]);
				}
			}

			if (!string.IsNullOrEmpty(GiveCondition))
			{
				m_GiveConditionCommand = AddCommand(string.Concat(Sid, "付与条件"), GiveCondition);
			}

			if (!string.IsNullOrEmpty(AroundCondition))
			{
				m_AroundConditionCommand = AddCommand(string.Concat(Sid, "周囲条件"), AroundCondition);
			}

			if (EquipIids != null && EquipIids.Length != 0)
			{
				foreach (string iid in EquipIids)
				{
					m_EquipItems.Add(GetItem(iid));
				}

				foreach (ItemData item in m_EquipItems)
				{
					if (item == null)
					{
						m_DefaultEquipItem = null;
						return;
					}
				}

				m_DefaultEquipItem = m_EquipItems[0];
			}
		}

		private static void GroupAssign()
		{
			SkillData previous = null;
			int previousPriority = 0;
			int group = 0;
			for (int index = 0; index < StructData<SkillData>.GetCount(); index++)
			{
				SkillData skill = StructData<SkillData>.TryGet(index);
				if (skill == null)
				{
					continue;
				}

				int priority = skill.Priority;
				if (priority == 0)
				{
					previous = null;
					previousPriority = 0;
				}
				else
				{
					bool isNewGroup = previousPriority + 50 < priority || (previousPriority == 0 || (previousPriority != priority && priority <= previousPriority));
					SkillData low = isNewGroup ? null : previous;
					if (isNewGroup)
					{
						group += 1;
					}

					skill.Group = group;
					if (priority < 100)
					{
						skill.PrivateFlag |= (PrivateFlags)2;
					}

					skill.LowSkill = low;
					skill.HighSkill = null;
					if (low != null)
					{
						low.HighSkill = skill;
					}

					previousPriority = skill.Priority;
					previous = skill;
				}
			}
		}

		public override void OnCompletedEnd()
		{
			GroupAssign();
			s_HeroSkill = StructData<SkillData>.Get("SID_主人公");
			s_StunSkill = StructData<SkillData>.Get("SID_気絶");
			s_DanceSkill = StructData<SkillData>.Get("SID_踊り");
			s_MorphSkill = StructData<SkillData>.Get("SID_異形兵");
			s_PoisonSkill = StructData<SkillData>.Get("SID_毒");
			s_LeaderSkill = StructData<SkillData>.Get("SID_リーダー");
			s_ImmortalSkill = StructData<SkillData>.Get("SID_不死身");
			s_ChainAttackGuardSkill = StructData<SkillData>.Get("SID_防陣");
			s_NotTerrainDamageSkill = StructData<SkillData>.Get("SID_地形ダメージ無効");
			s_MultiChangeSkill = StructData<SkillData>.Get("SID_切磋琢磨");
			s_EnchantmentSkill = StructData<SkillData>.Get("SID_EN_アイコン表示判定用");
			s_EnchantSkill = StructData<SkillData>.Get("SID_エンチャント");
			s_TransporterSkill = StructData<SkillData>.Get("SID_輸送隊");
			s_GazeDiagonallySkill = StructData<SkillData>.Get("SID_角の睨み_効果");
			s_FangCurseSkill = StructData<SkillData>.Get("SID_牙呪_アイコン表示判定用");
			s_FullBulletSkill = StructData<SkillData>.Get("SID_全弾発射");
		}

		public override void OnRelease()
		{
			ReleaseCommand();
			GiveSkills.Clear();
			RemoveSkills.Clear();
			SyncSkills.Clear();
			m_ActFuncs.Clear();
			m_ConditionCommand = null;
			m_GiveConditionCommand = null;
			m_SyncConditionCommands = null;
			m_AroundConditionCommand = null;
			m_EquipItems.Clear();
		}

		[MethodImpl((MethodImplOptions)256)]
		public SkillData GetStyleSkill(BattleStyle.Types type)
		{
			return m_StyleSkills[(int)type];
		}

		private void SetStyleSkill(BattleStyle.Types type, string name)
		{
			SkillData skill = null;
			if (!string.IsNullOrEmpty(name))
			{
				skill = StructData<SkillData>.Get(name);
				if (skill != null)
				{
					skill.PrivateFlag |= PrivateFlags.StyleSkill;
				}
			}

			m_StyleSkills[(int)type] = skill;
		}

		[MethodImpl((MethodImplOptions)256)]
		public WeaponMask GetWeaponLevelMask()
		{
			return m_WeaponLevelMask;
		}

		[MethodImpl((MethodImplOptions)256)]
		private static ItemData GetItem(string iid)
		{
			ItemData item = StructData<ItemData>.Get(iid);
			return item.Index != 0 ? item : null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsCondition(Unit current, [Optional] Unit reverse)
		{
			if (m_ConditionCommand != null)
			{
				return m_ConditionCommand.Get(current, reverse) != 0f;
			}

			return true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsSyncCondition(Unit unit, int index)
		{
			if (m_SyncConditionCommands == null)
			{
				return true;
			}

			return m_SyncConditionCommands[index].Get(unit) != 0f;
		}

		public int CalcWork(int value)
		{
			float result;
			switch (GetOperations(WorkOperation))
			{
				case Operations.Equal:
					result = WorkValue;
					break;
				case Operations.Add:
					result = WorkValue + (float)value;
					break;
				case Operations.Sub:
					result = (float)value - WorkValue;
					break;
				case Operations.Mul:
					result = WorkValue * (float)value;
					break;
				case Operations.Div:
					result = (float)value / WorkValue;
					break;
				default:
					return value;
			}

			float converted = -result;
			if (result != float.PositiveInfinity)
			{
				converted = result;
			}

			value = (int)converted;
			return value;
		}

		private string GetEffectPath(EffectSequence.Kind kind, EffectData.Modes mode)
		{
			if (((byte)PrivateFlag >> 2 & 1) != 0)
			{
				EffectSequence sequence = StructData<EffectSequence>.Get(Effect);
				if (sequence != null)
				{
					EffectData data = sequence.GetData(kind);
					if (data != null)
					{
						return data.GetPath(mode);
					}
				}
			}

			return null;
		}

		public bool IsShowCaption(EffectSequence.Kind kind)
		{
			if (Name.IsNullOrEmpty())
			{
				return false;
			}

			if (((byte)PrivateFlag >> 2 & 1) != 0)
			{
				EffectSequence sequence = StructData<EffectSequence>.Get(Effect);
				if (sequence != null && sequence.GetData(kind) != null)
				{
					return true;
				}
			}

			return false;
		}

		public bool IsTimeStop()
		{
			if ((Flag & (Flags)(1L << 46)) == 0 && IsShowCaption(0))
			{
				return true;
			}

			return false;
		}

		public bool IsShowActiveCaption()
		{
			return IsShowCaption(EffectSequence.Kind.Active);
		}

		public bool IsShowHitCaption()
		{
			return IsShowCaption(EffectSequence.Kind.Hit);
		}

		public string GetCombatActiveEffect()
		{
			return GetEffectPath(EffectSequence.Kind.Active, EffectData.Modes.Combat);
		}

		public string GetCombatHitEffect()
		{
			return GetEffectPath(EffectSequence.Kind.Hit, EffectData.Modes.Combat);
		}

		static SkillData()
		{
			s_EfficacySkills = new SkillArray();
			s_HeroSkill = null;
			s_StunSkill = null;
			s_DanceSkill = null;
			s_MorphSkill = null;
			s_PoisonSkill = null;
			s_LeaderSkill = null;
			s_FangCurseSkill = null;
			s_EnchantSkill = null;
			s_EnchantmentSkill = null;
			s_ImmortalSkill = null;
			s_TransporterSkill = null;
			s_FullBulletSkill = null;
			s_ChainAttackGuardSkill = null;
			s_NotTerrainDamageSkill = null;
			s_GazeDiagonallySkill = null;
			s_MultiChangeSkill = null;
		}
	}
}
