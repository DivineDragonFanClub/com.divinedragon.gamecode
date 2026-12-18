using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class GodData : StructData<GodData>
	{
		public enum RelianceLevel
		{
			D,
			C,
			B,
			A,
			S
		}

		[Flags]
		public enum Flags
		{
			NoAddExp = 1,
			EnableRingList = 2,
			UnitIconDarkness = 4,
			GaugeDarkness = 8,
			OnlyEngageWeapon = 0x10,
			Armlet = 0x20,
			Hero = int.MinValue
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

		public enum AIEngageAttackTypes
		{
			None,
			Attack,
			AttackPierce,
			AttackCharge,
			Heal,
			Dance,
			Bless,
			AttackWait,
			Overlap,
			Summon
		}

		public string Gid { get; private set; }
		public string Mid { get; private set; }
		public string Nickname { get; private set; }
		public string Help { get; private set; }
		public string SoundID { get; private set; }
		public string AssetID { get; private set; }
		public string FaceIconName { get; private set; }
		public string FaceIconNameDarkness { get; private set; }
		public string Ringname { get; private set; }
		public string Ringhelp { get; private set; }
		public string UnitIconID { get; private set; }
		public string[] Change { get; private set; }
		public string Link { get; private set; }
		public string EngageHaunt { get; private set; }
		public int Level { get; private set; }
		public Force.Type ForceType { get; private set; }
		public sbyte Female { get; private set; }
		public ItemData.Kinds GoodWeapon { get; private set; }
		public short Sort { get; private set; }
		public byte EngageCount { get; private set; }
		public string EngageAttack { get; private set; }
		public string EngageAttackRampage { get; private set; }
		public string EngageAttackLink { get; private set; }
		public string LinkGid { get; private set; }
		public string Gbid { get; private set; }
		public string GrowTable { get; private set; }
		public byte LevelCap { get; private set; }
		public string UnlockLevelCapVarName { get; private set; }
		public string EngraveWord { get; private set; }
		public sbyte EngravePower { get; private set; }
		public sbyte EngraveWeight { get; private set; }
		public sbyte EngraveHit { get; private set; }
		public sbyte EngraveCritical { get; private set; }
		public sbyte EngraveAvoid { get; private set; }
		public sbyte EngraveSecure { get; private set; }
		public CapabilitySbyte SynchroEnhance { get; private set; }
		public GodData MainData { get; private set; }
		public GodData[] ChangeData { get; private set; }
		public int ChangeIndex { get; private set; }
		public string AsciiName { get; private set; }
		public FlagField Flag { get; private set; }
		public byte NetRankingIndex { get; private set; }
		public string HeroFaceIconName { get; private set; }
		public string HeroineFaceIconName { get; private set; }
		public AIEngageAttackTypes AIEngageAttackType { get; private set; }

		private Unit m_EngageHauntUnit;
		private static Dictionary<string, GodData> s_LinkDics = new Dictionary<string, GodData>();
		public static void Load()
		{
			StructData<GodData>.Load("God", "神将", null);
		}

		public GodData()
		{
			SynchroEnhance = new CapabilitySbyte();
		}

		public Unit GetEngageHauntUnit()
		{
			return m_EngageHauntUnit;
		}

		public static GodData TryGetLink(PersonData person)
		{
			GodData value = null;
			if (person != null)
			{
				if (!s_LinkDics.TryGetValue(person.Pid, out value))
				{
					value = null;
				}

				return value;
			}

			return null;
		}

		private GodData[] CalcChangeData()
		{
			if (Change == null || Change.Length == 0)
			{
				return new GodData[1]
				{
					this
				};
			}

			GodData[] array = new GodData[Change.Length];
			for (int i = 0; i < Change.Length; i++)
			{
				array[i] = StructData<GodData>.Get(Change[i]);
			}

			return array;
		}

		public override void OnBuild()
		{
			ChangeData = CalcChangeData();
			int changeIndex = 0;
			for (int i = 0; i < ChangeData.Length; i++)
			{
				if (ChangeData[i] == this)
				{
					changeIndex = i;
					break;
				}
			}

			ChangeIndex = changeIndex;
			MainData = ChangeData[0];
			if (!string.IsNullOrEmpty(Link))
			{
				s_LinkDics.Add(Link, this);
			}

			if (Gid == "GID_リュール")
			{
				Flag.Set(Flags.Hero);
			}

			HeroFaceIconName = FaceIconName + "_Male";
			HeroineFaceIconName = FaceIconName + "_Female";
		}

		public override void OnCompleted()
		{
			PersonData personData = StructData<PersonData>.TryGet(EngageHaunt);
			if (personData != null)
			{
				m_EngageHauntUnit = new Unit(false);
				m_EngageHauntUnit.Create(personData, null, 0, null);
				m_EngageHauntUnit.SetStatus(Unit.Status.IgnoreMapHistory);
			}
		}

		public override void OnRelease()
		{
			if (!string.IsNullOrEmpty(Link))
			{
				s_LinkDics.Remove(Link);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public Gender GetGender()
		{
			if (string.IsNullOrEmpty(Link))
			{
				return (Female != 0) ? Gender.Female : Gender.Male;
			}

			Unit unit = UnitPool.GetFromPerson(Link, 127u);
			if (unit == null)
			{
				return (Female != 0) ? Gender.Female : Gender.Male;
			}

			Unit visionOwner = unit.GetVisionOwner();
			UnitEdit edit = visionOwner.Edit;
			PersonData person = visionOwner.Person;
			if (edit.IsEnable())
			{
				return edit.Gender;
			}

			return person.Gender;
		}
	}
}
