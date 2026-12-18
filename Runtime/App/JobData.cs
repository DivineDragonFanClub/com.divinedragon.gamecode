using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace App
{
	public class JobData : StructData<JobData>
	{
		[Flags]
		public enum Flags
		{
			CanCC = 1,
			AnyoneCC = 2,
			FemaleOnly = 4,
			EncountMap = 8
		}

		public sealed class FlagField : BitFieldTemplate32<Flags>
		{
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

		public enum MoveTypes
		{
			None,
			Foot,
			Horse,
			Fly,
			Dragon,
			Pad,
			Num
		}

		public const int MaxHighJob = 2;
		public static readonly string JidMaleSuffix = "男";
		public static readonly string JidFemaleSuffix = "女";
		public string Jid { get; private set; }
		public string Name { get; private set; }
		public string Aid { get; private set; }
		public string Help { get; private set; }
		public string UnitIconID_M { get; private set; }
		public string UnitIconID_F { get; private set; }
		public string UnitIconWeaponID { get; private set; }
		public sbyte Rank { get; private set; }
		public string StyleName { get; private set; }
		public MoveTypes MoveType { get; private set; }
		public int StepFrame { get; private set; }
		public byte MaxLevel { get; private set; }
		public sbyte InternalLevel { get; private set; }
		public ushort Sort { get; private set; }
		public FlagField Flag { get; private set; }
		public string[] CCItems { get; private set; }
		public string[] UniqueItems { get; private set; }
		public BattleStyle.Types Style { get; private set; }

		public sbyte[] Weapons;
		public string[] MaxWeaponLevels;
		public WeaponLevel.Kind[] WeaponLevels;
		public WeaponMask WeaponLevelPlusMask;
		public string[] HighJobs;
		public string LowJob { get; private set; }
		public Capability Base { get; private set; }
		public Capability Limit { get; private set; }
		public Capability BaseGrow { get; private set; }
		public CapabilitySbyte DiffGrow { get; private set; }
		public CapabilitySbyte DiffGrowNormal { get; private set; }
		public CapabilitySbyte DiffGrowHard { get; private set; }
		public CapabilitySbyte DiffGrowLunatic { get; private set; }
		public string ShortName { get; private set; }
		public string[] Skills { get; private set; }
		public string LearningSkill { get; private set; }
		public string LunaticSkill { get; private set; }
		public SkillData.Attrs Attrs { get; private set; }
		public SkillArray MaskSkill { get; private set; } = new SkillArray();

		public sbyte WeaponNone
		{
			get
			{
				return Weapons[0];
			}

			private set
			{
				Weapons[0] = value;
			}
		}

		public sbyte WeaponSword
		{
			get
			{
				return Weapons[1];
			}

			private set
			{
				Weapons[1] = value;
			}
		}

		public sbyte WeaponLance
		{
			get
			{
				return Weapons[2];
			}

			private set
			{
				Weapons[2] = value;
			}
		}

		public sbyte WeaponAxe
		{
			get
			{
				return Weapons[3];
			}

			private set
			{
				Weapons[3] = value;
			}
		}

		public sbyte WeaponBow
		{
			get
			{
				return Weapons[4];
			}

			private set
			{
				Weapons[4] = value;
			}
		}

		public sbyte WeaponDagger
		{
			get
			{
				return Weapons[5];
			}

			private set
			{
				Weapons[5] = value;
			}
		}

		public sbyte WeaponMagic
		{
			get
			{
				return Weapons[6];
			}

			private set
			{
				Weapons[6] = value;
			}
		}

		public sbyte WeaponRod
		{
			get
			{
				return Weapons[7];
			}

			private set
			{
				Weapons[7] = value;
			}
		}

		public sbyte WeaponFist
		{
			get
			{
				return Weapons[8];
			}

			private set
			{
				Weapons[8] = value;
			}
		}

		public sbyte WeaponSpecial
		{
			get
			{
				return Weapons[9];
			}

			private set
			{
				Weapons[9] = value;
			}
		}

		public sbyte WeaponTool
		{
			get
			{
				return 0;
			}

			private set
			{
			}
		}

		public string MaxWeaponLevelNone
		{
			get
			{
				return MaxWeaponLevels[0];
			}

			private set
			{
				MaxWeaponLevels[0] = value;
			}
		}

		public string MaxWeaponLevelSword
		{
			get
			{
				return MaxWeaponLevels[1];
			}

			private set
			{
				MaxWeaponLevels[1] = value;
			}
		}

		public string MaxWeaponLevelLance
		{
			get
			{
				return MaxWeaponLevels[2];
			}

			private set
			{
				MaxWeaponLevels[2] = value;
			}
		}

		public string MaxWeaponLevelAxe
		{
			get
			{
				return MaxWeaponLevels[3];
			}

			private set
			{
				MaxWeaponLevels[3] = value;
			}
		}

		public string MaxWeaponLevelBow
		{
			get
			{
				return MaxWeaponLevels[4];
			}

			private set
			{
				MaxWeaponLevels[4] = value;
			}
		}

		public string MaxWeaponLevelMagic
		{
			get
			{
				return MaxWeaponLevels[6];
			}

			private set
			{
				MaxWeaponLevels[6] = value;
			}
		}

		public string MaxWeaponLevelRod
		{
			get
			{
				return MaxWeaponLevels[7];
			}

			private set
			{
				MaxWeaponLevels[7] = value;
			}
		}

		public string MaxWeaponLevelDagger
		{
			get
			{
				return MaxWeaponLevels[5];
			}

			private set
			{
				MaxWeaponLevels[5] = value;
			}
		}

		public string MaxWeaponLevelFist
		{
			get
			{
				return MaxWeaponLevels[8];
			}

			private set
			{
				MaxWeaponLevels[8] = value;
			}
		}

		public string MaxWeaponLevelSpecial
		{
			get
			{
				return MaxWeaponLevels[9];
			}

			private set
			{
				MaxWeaponLevels[9] = value;
			}
		}

		public string HighJob1
		{
			get
			{
				return HighJobs[0];
			}

			private set
			{
				HighJobs[0] = value;
			}
		}

		public string HighJob2
		{
			get
			{
				return HighJobs[1];
			}

			private set
			{
				HighJobs[1] = value;
			}
		}

		public static string GetMoveTypeName(MoveTypes type)
		{
			switch (type)
			{
				case MoveTypes.Foot:
					return "COST_歩行";
				case MoveTypes.Horse:
					return "COST_騎馬";
				case MoveTypes.Fly:
					return "COST_飛行";
				case MoveTypes.Dragon:
					return "COST_竜";
				default:
					return "COST_無し";
			}
		}

		public static void Load()
		{
			StructData<JobData>.Load("Job", "兵種", null);
		}

		public JobData()
		{
			Weapons = new sbyte[10];
			HighJobs = new string[2];
			MaxWeaponLevels = new string[10];
			WeaponLevels = new WeaponLevel.Kind[10];
			WeaponLevelPlusMask = new WeaponMask();
			Base = new Capability();
			Limit = new Capability();
			BaseGrow = new Capability();
			DiffGrow = new CapabilitySbyte();
			DiffGrowNormal = new CapabilitySbyte();
			DiffGrowHard = new CapabilitySbyte();
			DiffGrowLunatic = new CapabilitySbyte();
		}

		public override void OnBuild()
		{
			WeaponLevelPlusMask.Value = 0;
			for (int i = 0; i < 10; i++)
			{
				string level = MaxWeaponLevels[i];
				if (level == null || level.Length < 1)
				{
					WeaponLevels[i] = WeaponLevel.Kind.None;
				}
				else
				{
					WeaponLevels[i] = WeaponLevel.GetKind(level.Substring(0, 1));
				}

				if (level != null && level.Length > 1)
				{
					if (level[1] == '+')
					{
						WeaponLevelPlusMask.Value |= 1 << i;
					}
				}
			}
		}

		public override void OnCompleted()
		{
			MaskSkill.Clear();
			if (Skills != null)
			{
				bool changed = false;
				foreach (string skill in Skills)
				{
					changed |= MaskSkill.Add(skill, SkillData.Categorys.Job);
				}

				if (changed)
				{
					MaskSkill.Update();
				}
			}

			Style = BattleStyle.GetStyle(StyleName);
			string[] styleSkills = BattleStyle.GetSkills(Style);
			if (styleSkills != null)
			{
				foreach (string skill in styleSkills)
				{
					if (MaskSkill.Add(skill, SkillData.Categorys.Job))
					{
						MaskSkill.Update();
					}
				}
			}
		}

		public string GetName()
		{
			return Mess.Get(IsUnknown() ? "MJID_不明" : Name);
		}

		public bool IsHigh()
		{
			return Rank != 0;
		}

		public bool IsFly()
		{
			return (Attrs & SkillData.Attrs.Fly) != 0;
		}

		public bool IsRider()
		{
			return (Attrs & (SkillData.Attrs)10) != 0;
		}

		public bool IsUnknown()
		{
			if (string.IsNullOrEmpty(Name))
			{
				return true;
			}

			return StructData<JobData>.Get("JID_不明") == this;
		}

		public WeaponMask GetWeaponMask(WeaponMask mask, WeaponMask selected)
		{
			mask.Value = 0;
			for (int i = 1; i < Weapons.Length; i++)
			{
				int bit = 1 << i;
				if (Weapons[i] == 1 || ((Weapons[i] & 0xfe) == 2 && selected != null && (selected.Value & bit) != 0))
				{
					mask.Value |= bit;
				}
			}

			return mask;
		}

		public WeaponMask GetSelectableWeaponMask(out int requiredSelectCount)
		{
			requiredSelectCount = 0;
			WeaponMask mask = null;
			for (int i = 1; i < Weapons.Length; i++)
			{
				sbyte weapon = Weapons[i];
				if ((weapon & 0xfe) == 2)
				{
					if (mask == null)
					{
						mask = new WeaponMask();
					}

					mask.Set(i);
					requiredSelectCount = weapon == 2 ? 1 : 2;
				}
			}

			return mask;
		}

		public WeaponLevel.Kind GetMaxWeaponLevel(int index, WeaponMask originalAptitude)
		{
			WeaponLevel.Kind kind = WeaponLevels[index];
			int mask = 1 << index;
			if (WeaponLevelPlusMask.Test(mask) && originalAptitude.Test(mask))
			{
				kind++;
			}

			return kind;
		}

		public int GetLearnJobSkillLevel()
		{
			if (MaxLevel < 40)
			{
				return 5;
			}

			return 25;
		}
	}
}
