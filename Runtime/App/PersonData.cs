using System;

namespace App
{
	public class PersonData : StructData<PersonData>
	{
		[Flags]
		public enum Flags
		{
			CandidateForFriend = 1,
			BelongName = 2,
			Talent = 4,
			IgnoreJobSkillRemove = 8,
			DarkWarp = 0x10,
			DressReverse = 0x20,
			SimpleUI = 0x40,
			DerivedHero = 0x80,
			SummonWarp = 0x100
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

		public enum Country
		{
			Free,
			Lithos,
			Filene,
			Brodia,
			Ircion,
			Solum,
			Gradlon
		}

		public enum Timing
		{
			None,
			Begin,
			End,
			Chapter,
			Eternal
		}

		public enum Colors
		{
			None,
			Red,
			Green,
			Blue
		}

		public enum Ranks
		{
			None,
			Rank1,
			Rank2,
			Rank3
		}

		public string Pid { get; private set; }
		public string Name { get; private set; }
		public string Jid { get; private set; }
		public string Fid { get; private set; }
		public string Aid { get; private set; }
		public string Help { get; private set; }
		public string Die { get; private set; }
		public string Belong { get; private set; }
		public string UnitIconID { get; private set; }
		public short Age { get; private set; }
		public byte BirthMonth { get; private set; }
		public byte BirthDay { get; private set; }
		public Gender Gender { get; private set; }
		public byte Level { get; private set; }
		public sbyte InternalLevel { get; private set; }
		public sbyte AutoGrowOffsetN { get; private set; }
		public sbyte AutoGrowOffsetH { get; private set; }
		public sbyte AutoGrowOffsetL { get; private set; }
		public Force.Type AssetForce { get; private set; }
		public string SupportCategory { get; private set; }
		public int SkillPoint { get; private set; }
		public byte BmapSize { get; private set; }
		public string[] Items { get; private set; }
		public string DropItem { get; private set; }
		public float DropRatio { get; private set; }
		public FlagField Flag { get; private set; }
		public WeaponMask Aptitude { get; private set; }
		public WeaponMask SubAptitude { get; private set; }
		public CapabilitySbyte OffsetN { get; private set; }
		public CapabilitySbyte OffsetH { get; private set; }
		public CapabilitySbyte OffsetL { get; private set; }
		public CapabilitySbyte Limit { get; private set; }
		public Capability Grow { get; private set; }
		public string[] CommonSids { get; private set; }
		public string[] NormalSids { get; private set; }
		public string[] HardSids { get; private set; }
		public string[] LunaticSids { get; private set; }
		public string EngageSid { get; private set; }
		public float TalkPauseDelayMin { get; private set; }
		public float TalkPauseDelayMax { get; private set; }
		public float TalkPauseSpeed { get; private set; }
		public string CombatBgm { get; private set; }
		public string AsciiName { get; private set; }
		public GodData LinkGod { get; private set; }
		public SkillData.Attrs Attrs { get; private set; }
		public string ExistDieCid { get; private set; }
		public Timing ExistDieTiming { get; private set; }
		public Country Hometown { get; private set; }
		public byte NetRankingIndex { get; private set; }
		public string[] NotLvUpTalkPids { get; private set; }
		public Colors SummonColor { get; private set; }
		public Ranks SummonRank { get; private set; }
		public string SummonGod { get; private set; }
		public int SummonRate { get; private set; }

		private static PersonData s_Veyre;
		public SkillArray CommonSkills { get; private set; }
		public SkillArray NormalSkills { get; private set; }
		public SkillArray HardSkills { get; private set; }
		public SkillArray LunaticSkills { get; private set; }
		public SkillData EngageSkill { get; private set; }
		public PersonData FaceData { get; private set; }

		public SkillArray MaskSkill
		{
			get
			{
				if (AssetForce == Force.Type.Enemy)
				{
					GameUserData data = SingletonClass<GameUserData>.Instance;
					if (data != null)
					{
						switch (data.GetDifficulty())
						{
							case Difficulty.Lunatic:
								break;
							case Difficulty.Hard:
								break;
							case Difficulty.Normal:
								break;
						}
					}
				}

				return CommonSkills;
			}
		}

		public static void Load()
		{
			StructData<PersonData>.Load("Person", "個人", null);
		}

		public PersonData()
		{
			CommonSkills = new SkillArray();
			NormalSkills = new SkillArray();
			HardSkills = new SkillArray();
			LunaticSkills = new SkillArray();
			OffsetN = new CapabilitySbyte(0);
			OffsetH = new CapabilitySbyte(0);
			OffsetL = new CapabilitySbyte(0);
			Limit = new CapabilitySbyte(0);
			Grow = new Capability(0);
		}

		public int GetAutoGrowOffset()
		{
			if (SingletonClass<GameUserData>.Instance == null)
			{
				return 0;
			}

			GameUserData instance = SingletonClass<GameUserData>.Instance;
			ChapterData chapter = instance.Chapter;
			Difficulty difficulty;
			if (chapter == null || (chapter.Flag & ChapterData.Flags.Challenge) == 0)
			{
				if (!instance.Status.Test(GameUserData.Statuses.RestartMap | GameUserData.Statuses.RecollectionMap) || instance.Chapter.HoldLevel == 0)
				{
					difficulty = instance.GetDifficulty();
				}
				else
				{
					difficulty = instance.GetEvilDifficulty();
				}
			}
			else
			{
				difficulty = GameUserData.GetChallengeDifficulty(instance.ChallengeLevel);
			}

			switch (difficulty)
			{
				case Difficulty.Normal:
					return AutoGrowOffsetN;
				case Difficulty.Hard:
					return AutoGrowOffsetH;
				case Difficulty.Lunatic:
					return AutoGrowOffsetL;
				default:
					return 0;
			}
		}

		public CapabilitySbyte GetCapabilityOffset()
		{
			GameUserData data = SingletonClass<GameUserData>.Instance;
			if (data != null)
			{
				switch (data.GetDifficulty())
				{
					case Difficulty.Lunatic:
						break;
					case Difficulty.Hard:
						break;
					case Difficulty.Normal:
						break;
				}
			}

			return OffsetH;
		}

		public Gender GetDressGender()
		{
			Gender gender = Gender;
			if (Flag.Test((PersonData.Flags)0x20))
			{
				if (gender == Gender.Male)
				{
					return Gender.Female;
				}

				if (gender == Gender.Female)
				{
					gender = Gender.Male;
				}
			}

			return gender;
		}

		public override void OnBuild()
		{
		}

		public override void OnCompleted()
		{
			CommonSkills.Clear();
			CommonSkills.Add(CommonSids, SkillData.Categorys.Person);
			NormalSkills.Clear();
			NormalSkills.Add(CommonSkills);
			NormalSkills.Add(NormalSids, SkillData.Categorys.Person);
			HardSkills.Clear();
			HardSkills.Add(CommonSkills);
			HardSkills.Add(HardSids, SkillData.Categorys.Person);
			LunaticSkills.Clear();
			LunaticSkills.Add(CommonSkills);
			LunaticSkills.Add(LunaticSids, SkillData.Categorys.Person);
			if (string.IsNullOrEmpty(EngageSid))
			{
				EngageSkill = null;
			}
			else
			{
				EngageSkill = StructData<SkillData>.Get(EngageSid);
			}

			AsciiName = string.IsNullOrEmpty(Name) ? "" : Name.Substring(5);
			if (string.IsNullOrEmpty(Fid))
			{
				FaceData = null;
			}
			else
			{
				FaceData = StructData<PersonData>.Get(Fid);
			}

			LinkGod = GodData.TryGetLink(this);
		}

		public override void OnCompletedEnd()
		{
			s_Veyre = StructData<PersonData>.TryGet("PID_ヴェイル");
		}

		public override void OnRelease()
		{
			LinkGod = null;
		}

		public string GetName()
		{
			string messageId;
			if (StructData<PersonData>.Get("PID_不明") == this)
			{
				messageId = "MPID_Unknown";
			}
			else
			{
				messageId = Name;
				if (messageId == null)
				{
					return "Unknown";
				}
			}

			return Mess.Get(messageId);
		}

		public JobData GetJob()
		{
			if (string.IsNullOrEmpty(Jid))
			{
				return null;
			}

			return StructData<JobData>.Get(Jid);
		}

		public bool IsHero()
		{
			SkillArray commonSkills = CommonSkills;
			SkillData heroSkill = SkillData.HeroSkill;
			if (heroSkill != null)
			{
				return commonSkills.Test(heroSkill);
			}

			return false;
		}

		public bool IsDerivedHero()
		{
			return Flag.Test(Flags.DerivedHero);
		}
	}
}
