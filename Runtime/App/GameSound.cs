using System.Collections.Generic;
using System.Runtime.InteropServices;
using Combat;
using UnityEngine;

namespace App
{
	public class GameSound
	{
		public enum FadeSpeedType
		{
			Immediate,
			VeryFast,
			Fast,
			Normal,
			Slow,
			VerySlow
		}

		public class Handle
		{
			private SoundSystem.SoundHandle m_soundHandle;
			public Handle()
			{
				m_soundHandle = new SoundSystem.SoundHandle();
			}

			public Handle(SoundSystem.SoundHandle soundHandle)
			{
				m_soundHandle = soundHandle;
			}
		}

		public class ResultLoad
		{
			private SoundSystem.ResultSoundLoadList m_resultList;
			public ResultLoad()
			{
				m_resultList = new SoundSystem.ResultSoundLoadList();
			}

			public void Add(SoundSystem.ResultSoundLoad result)
			{
				m_resultList.Add(result);
			}

			public bool IsLoading()
			{
				return m_resultList.IsLoading();
			}

			public bool IsLoadSuccess()
			{
				return m_resultList.IsLoadSuccess();
			}
		}

		private static readonly string[] DefaultBankNameArray = new string[]
		{
			"Common",
			"BGM",
			"SE",
			"SE_Localize",
			"FF",
			"Env_Common",
			"SystemVoice",
			"DieVoice",
			"PartVoice"
		};
		private static readonly string[] DefaultDLCBankNameArray = new string[]
		{
			"BGM",
			"SE",
			"AMB",
			"SystemVoice",
			"DieVoice",
			"PartVoice",
			"EXVoice"
		};
		private static readonly string EventName_SystemVoice = "V";
		private static readonly string EventName_UnitPickVoice = "V_Pick";
		private static readonly string SwitchGroupName_Person = "Person";
		private static readonly string SwitchGroupName_Engage = "Engage";
		private static readonly string SwitchGroupName_SystemVoice = "SystemVoice";
		private static readonly string[] SwitchNameArray_SystemVoice = new string[]
		{
			"Attack_F",
			"Attack_H",
			"Attack_L",
			"C_Attack1",
			"C_Attack2",
			"Avoid",
			"Parry",
			"Damage_H",
			"Damage_L",
			"C_Guard",
			"Critical",
			"Die",
			"Thanks",
			"Win",
			"Win_Serious",
			"Win_Chain",
			"Win_God",
			"Win_M001",
			"Win_After12",
			"Engage_Attack"
		};
		private static readonly string SwitchGroupName_UnitHp = "UnitHP";
		private static readonly string[] SwitchNameArray_UnitHp = new string[]
		{
			"High",
			"High_Serious",
			"Middle",
			"Low"
		};
		private static bool s_initialized = false;
		private static List<string> s_LoadedPackageFileNameList = new List<string>();
		private static string s_chapterBankName = null;
		private static readonly string[] strLevelTable = new string[]
		{
			"C",
			"C",
			"B",
			"A",
			"S"
		};
		private static readonly string[] strPatternTable = new string[]
		{
			"1",
			"2"
		};
		private static readonly string[] strSituationTable = new string[]
		{
			"Enter",
			"Greet1",
			"Wakeup",
			"Greet2"
		};
		private static readonly string[] strRingCleaningPatternTable = new string[]
		{
			"V_Ring_Touch",
			"V_Ring_Dirt",
			"V_Ring_Thanks"
		};

		public static string GetStringByFadeSpeedType(FadeSpeedType fadeSpeedType)
		{
			switch (fadeSpeedType)
			{
				case FadeSpeedType.VeryFast:
					return "VeryFast";
				case FadeSpeedType.Fast:
					return "Fast";
				case FadeSpeedType.Normal:
					return "Normal";
				case FadeSpeedType.Slow:
					return "Slow";
				case FadeSpeedType.VerySlow:
					return "VerySlow";
				default:
					return "Immediate";
			}
		}

		public static void Initialize()
		{
			SingletonMonoBehaviour<SoundManager>.Instance.Init();
		}

		public static bool IsInitialized()
		{
			if (SingletonMonoBehaviour<SoundManager>.Instance != null)
			{
				return s_initialized;
			}

			return false;
		}

		public static bool IsEventPlaying(string eventName)
		{
			if (!IsInitialized())
			{
				return false;
			}

			return SingletonMonoBehaviour<SoundManager>.Instance.IsEventPlaying(eventName);
		}

		public static Handle PostEvent(string eventName, [Optional] Character character)
		{
			if (!IsInitialized())
			{
				return new Handle();
			}

			SoundSystem.SoundHandle soundHandle = SingletonMonoBehaviour<SoundManager>.Instance.PostEvent(eventName, character, true);
			return new Handle(soundHandle);
		}

		public static Handle PostEvent(string eventName, GameObject gameObject, [Optional] Character character)
		{
			if (IsInitialized())
			{
				SoundSystem.SoundHandle soundHandle = SingletonMonoBehaviour<SoundManager>.Instance.PostEvent(eventName, gameObject, character, true);
				return new Handle(soundHandle);
			}

			return new Handle();
		}

		public static void StopAllEnv(FadeSpeedType fadeSpeedType = FadeSpeedType.Immediate)
		{
			StopAllCommon("Stop_ENV", fadeSpeedType);
		}

		private static void StopAllCommon(string eventNameBase, FadeSpeedType fadeSpeedType)
		{
			if (fadeSpeedType != FadeSpeedType.Immediate)
			{
				eventNameBase = eventNameBase + "_" + GetStringByFadeSpeedType(fadeSpeedType);
			}

			SingletonMonoBehaviour<SoundManager>.Instance.PostEvent(eventNameBase, null, false);
		}

		public static void FieldBgm_Final()
		{
			if (!IsInitialized())
			{
				return;
			}

			SingletonMonoBehaviour<SoundManager>.Instance.FieldBgm_Final(250);
		}

		public static void FieldBgm_Pause(int fadeMsec)
		{
			if (!IsInitialized())
			{
				return;
			}

			SingletonMonoBehaviour<SoundManager>.Instance.FieldBgm_PauseBgm(fadeMsec);
		}

		public static void FieldBgm_ToMainBattleBgm(BattleCalculator calculator, bool isSimpleBattle)
		{
			if (FieldBgm_IsSpecialBattleBGM(calculator))
			{
				if (!isSimpleBattle)
				{
					PostEvent("Field_Combat_Enter", null);
				}

				SetState_SpecialBattle("StartSpecialCombat");
			}
		}

		private static bool FieldBgm_IsSpecialBattleBGM(BattleCalculator calculator)
		{
			if (calculator != null && calculator.GetMode() == BattleCalculator.Mode.Battle)
			{
				Unit offense = calculator.GetUnit(BattleSide.Type.Offense);
				Unit defense = calculator.GetUnit(BattleSide.Type.Defense);
				MapMind.MultiTargets multiTargets;
				if (MapMind.Instance == null)
				{
					multiTargets = null;
				}
				else
				{
					multiTargets = MapMind.Instance.MultiTarget;
				}

				if (offense != null)
				{
					if (multiTargets == null)
					{
						if (defense == null)
						{
							return false;
						}
					}
					else if (defense == null && multiTargets.Count < 1)
					{
						return false;
					}

					bool flag;
					if (MapSituation.Instance == null)
					{
						flag = true;
					}
					else
					{
						flag = !MapSituation.Instance.IsAllide(offense.ForceType, Force.Type.Player);
					}

					if (defense != null)
					{
						if (MapSituation.Instance != null)
						{
							flag &= !MapSituation.Instance.IsAllide(defense.ForceType, Force.Type.Player);
						}
					}

					if (multiTargets != null)
					{
						foreach (MapMind.Target target in multiTargets)
						{
							if (target.Unit != null && MapSituation.Instance != null)
							{
								flag &= !MapSituation.Instance.IsAllide(target.Unit.ForceType, Force.Type.Player);
							}
						}
					}

					if (flag)
					{
						return false;
					}

					bool offenseBgm = IsCombatBgmExist(offense.Person);
					bool defenseBgm = IsCombatBgmExist(defense == null ? null : defense.Person);
					bool targetBgm = false;
					if (multiTargets != null)
					{
						foreach (MapMind.Target target in multiTargets)
						{
							if (target.Unit != null && IsCombatBgmExist(target.Unit.Person))
							{
								targetBgm = true;
							}
						}
					}

					return offenseBgm || defenseBgm || targetBgm;
				}
			}

			return false;
		}

		private static bool IsCombatBgmExist(PersonData person)
		{
			if (person != null)
			{
				return !string.IsNullOrEmpty(person.CombatBgm);
			}

			return false;
		}

		public static ResultLoad LoadSystemVoice(string personSwitchName)
		{
			SoundSystem.ResultSoundLoad eventResult = null;
			SoundSystem.ResultSoundLoad personResult = null;
			SoundSystem.ResultSoundLoad systemVoiceResult = null;
			if (IsInitialized())
			{
				if (string.IsNullOrEmpty(personSwitchName))
				{
					return null;
				}

				ResultLoad resultLoad = new ResultLoad();
				SoundManager soundManager = SingletonMonoBehaviour<SoundManager>.Instance;
				if (soundManager)
				{
					soundManager.PrepareEventAsync(EventName_SystemVoice, out eventResult);
					resultLoad.Add(eventResult);
					soundManager.PrepareSwitchAsync(SwitchGroupName_Person, personSwitchName, out personResult);
					resultLoad.Add(personResult);
					soundManager.PrepareSwitchAsync(SwitchGroupName_SystemVoice, SwitchNameArray_SystemVoice, out systemVoiceResult);
					resultLoad.Add(systemVoiceResult);
				}

				return resultLoad;
			}

			return null;
		}

		public static void UnloadSystemVoice(string personSwitchName)
		{
			if (IsInitialized())
			{
				SoundManager soundManager = SingletonMonoBehaviour<SoundManager>.Instance;
				if (soundManager)
				{
					soundManager.UnprepareSwitch(SwitchGroupName_SystemVoice, SwitchNameArray_SystemVoice);
					soundManager.UnprepareSwitch(SwitchGroupName_Person, personSwitchName);
					soundManager.UnprepareEvent(EventName_SystemVoice);
				}
			}
		}

		public static void SetState_SpecialBattle(string name)
		{
			if (!IsInitialized())
			{
				return;
			}

			SingletonMonoBehaviour<SoundManager>.Instance.SetGlobalEnumParam("SpecialCombat", name);
		}

		public static bool SetSwitch_Person(GameObject gameObject, string name)
		{
			if (!IsInitialized())
			{
				return false;
			}

			return SingletonMonoBehaviour<SoundManager>.Instance.SetEnumParam(SwitchGroupName_Person, name, gameObject);
		}

		public static bool SetSwitch_Engage(GameObject gameObject, string name)
		{
			if (!IsInitialized())
			{
				return false;
			}

			name = ConvertHeroEngageSwitchName(name);
			return SingletonMonoBehaviour<SoundManager>.Instance.SetEnumParam(SwitchGroupName_Engage, name, gameObject);
		}

		private static string ConvertHeroEngageSwitchName(string name)
		{
			if (name == "Lueur")
			{
				Unit hero = UnitPool.GetHero(true);
				name = "Lueur2";
				if (hero != null)
				{
					if (hero.GetName() != Mess.ReplaceStr_DefaultHeroName)
					{
						return "Lueur1";
					}

					return "Lueur2";
				}
			}

			return name;
		}

		public static void SetSwitch_Weapon(string weaponName, GameObject gameObject, ItemData.Kinds itemKind)
		{
			if (!string.IsNullOrEmpty(weaponName))
			{
				SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
				if (!instance.SetEnumParam("Weapon", weaponName, gameObject))
				{
					string value = GameSoundUtil.GetDefaultWeaponNameByItemKind(itemKind);
					instance.SetEnumParam("Weapon", value, gameObject);
				}
			}
		}

		public static void UnitSound(string eventName, GameObject gameObject, AssetTable.Sound assetSound, string groundMaterial, string assetWeaponName, ItemData.Kinds itemKind, float unitSpeed)
		{
			if (IsInitialized())
			{
				if (!GameSkip.IsSkip() || GameSkip.IsFadeIn())
				{
					SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
					if (!string.IsNullOrEmpty(groundMaterial))
					{
						instance.SetEnumParam("GroundMaterial", groundMaterial, gameObject);
					}

					if (!string.IsNullOrEmpty(assetSound.FootstepID))
					{
						instance.SetEnumParam("UnitType", assetSound.FootstepID, gameObject);
					}

					if (!string.IsNullOrEmpty(assetSound.MaterialID))
					{
						instance.SetEnumParam("UnitMaterial", assetSound.MaterialID, gameObject);
					}

					string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
					if (!string.IsNullOrEmpty(weaponName))
					{
						SetSwitch_Weapon(weaponName, gameObject, itemKind);
					}

					instance.SetGameParam("UnitSpeed", unitSpeed, gameObject);
					PostEvent(eventName, gameObject, null);
				}
			}
		}

		public static void UnitSound(string eventName, GameObject gameObject, AssetTable.Sound assetSound, Vector3 position, string assetWeaponName, ItemData.Kinds itemKind, float unitSpeed)
		{
			string groundMaterial = GameSoundUtil.GetGroundMaterialName(position);
			UnitSound(eventName, gameObject, assetSound, groundMaterial, assetWeaponName, itemKind, unitSpeed);
		}

		public static void Footstep(GameObject gameObject, Vector3 position, AssetTable.Sound assetSound, float walkingSpeed = 100f)
		{
			string groundMaterial = GameSoundUtil.GetGroundMaterialName(position);
			string unitFootstep = assetSound.FootstepID;
			string unitMaterial = assetSound.MaterialID;
			TerrainSound("Footstep", gameObject, groundMaterial, unitFootstep, unitMaterial, walkingSpeed);
		}

		private static void TerrainSound(string eventName, GameObject gameObject, string groundMaterial, string unitFootstep, string unitMaterial, float walkingSpeed)
		{
			if (!IsInitialized())
			{
				return;
			}

			if (GameSkip.IsSkip() && !GameSkip.IsFadeIn())
			{
				return;
			}

			if (!Fade.IsFadeOut())
			{
				SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
				instance.SetEnumParam("GroundMaterial", groundMaterial, gameObject);
				instance.SetEnumParam("UnitType", unitFootstep, gameObject);
				instance.SetEnumParam("UnitMaterial", unitMaterial, gameObject);
				if (0f <= walkingSpeed && walkingSpeed <= 100f)
				{
					instance.SetGameParam("WalkingSpeed", walkingSpeed, gameObject);
				}

				PostEvent(eventName, gameObject, null);
			}
		}

		public static void Flap(GameObject gameObject, string unitFootstep)
		{
			if (IsInitialized())
			{
				if (!GameSkip.IsSkip() || GameSkip.IsFadeIn())
				{
					SingletonMonoBehaviour<SoundManager>.Instance.SetEnumParam("UnitType", unitFootstep, gameObject);
					PostEvent("WingFlap", gameObject, null);
				}
			}
		}

		public static void Swing(GameObject gameObject, string assetWeaponName, ItemData.Kinds itemKind, float unitSpeed)
		{
			if (!IsInitialized())
			{
				return;
			}

			if (GameSkip.IsSkip() && !GameSkip.IsFadeIn())
			{
				return;
			}

			SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
			string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
			SetSwitch_Weapon(weaponName, gameObject, itemKind);
			instance.SetGameParam("UnitSpeed", unitSpeed, gameObject);
			PostEvent("Swing", gameObject);
		}

		public static void Shoot(GameObject gameObject, string assetWeaponName, ItemData.Kinds itemKind, float unitSpeed)
		{
			if (!IsInitialized())
			{
				return;
			}

			if (GameSkip.IsSkip() && !GameSkip.IsFadeIn())
			{
				return;
			}

			SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
			string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
			SetSwitch_Weapon(weaponName, gameObject, itemKind);
			instance.SetGameParam("UnitSpeed", unitSpeed, gameObject);
			PostEvent("Shoot", gameObject);
		}

		public static void WeaponLanding(GameObject gameObject, string assetWeaponName, ItemData.Kinds itemKind, string groundMaterial)
		{
			if (IsInitialized())
			{
				if (!GameSkip.IsSkip() || GameSkip.IsFadeIn())
				{
					SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
					instance.SetEnumParam("GroundMaterial", groundMaterial, gameObject);
					string eventName;
					if (string.IsNullOrEmpty(assetWeaponName))
					{
						eventName = "WeaponLanding_Shield";
					}
					else
					{
						string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
						SetSwitch_Weapon(weaponName, gameObject, itemKind);
						eventName = "WeaponLanding";
					}

					PostEvent(eventName, gameObject);
				}
			}
		}

		public static void WeaponOpen(GameObject gameObject, string assetWeaponName, ItemData.Kinds itemKind)
		{
			if (IsInitialized())
			{
				if (!GameSkip.IsSkip() || GameSkip.IsFadeIn())
				{
					SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
					string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
					SetSwitch_Weapon(weaponName, gameObject, itemKind);
					PostEvent("WeaponOpen", gameObject);
				}
			}
		}

		public static void WeaponClose(GameObject gameObject, string assetWeaponName, ItemData.Kinds itemKind)
		{
			if (IsInitialized())
			{
				if (!GameSkip.IsSkip() || GameSkip.IsFadeIn())
				{
					SoundManager instance = SingletonMonoBehaviour<SoundManager>.Instance;
					string weaponName = GameSoundUtil.GetWeaponName(assetWeaponName, itemKind);
					SetSwitch_Weapon(weaponName, gameObject, itemKind);
					PostEvent("WeaponClose", gameObject);
				}
			}
		}

		public static bool IsSeriousChapter()
		{
			if (!SingletonClass<GameUserData>.Instance.Status.Test((GameUserData.Statuses)0x20))
			{
				if (SingletonClass<GameUserData>.Instance != null)
				{
					ChapterData chapter = SingletonClass<GameUserData>.Instance.Chapter;
					if (chapter == null)
					{
						return false;
					}

					return ((byte)chapter.Flag >> 7) != 0;
				}
			}

			return false;
		}

		public static void PersonVoice(GameObject gameObject, string personSwitchName, string engageSwitchName, string eventName, Character character)
		{
			if (SetSwitch_Person(gameObject, personSwitchName))
			{
				SetSwitch_Engage(gameObject, engageSwitchName);
				PostEvent(eventName, gameObject, character);
			}
		}

		public GameSound()
		{
		}

		static GameSound()
		{
			DefaultBankNameArray = new string[]
			{
				"Common",
				"BGM",
				"SE",
				"SE_Localize",
				"FF",
				"Env_Common",
				"SystemVoice",
				"DieVoice",
				"PartVoice"
			};
			DefaultDLCBankNameArray = new string[]
			{
				"BGM",
				"SE",
				"AMB",
				"SystemVoice",
				"DieVoice",
				"PartVoice",
				"EXVoice"
			};
			EventName_SystemVoice = "V";
			EventName_UnitPickVoice = "V_Pick";
			SwitchGroupName_Person = "Person";
			SwitchGroupName_Engage = "Engage";
			SwitchGroupName_SystemVoice = "SystemVoice";
			SwitchNameArray_SystemVoice = new string[]
			{
				"Attack_F",
				"Attack_H",
				"Attack_L",
				"C_Attack1",
				"C_Attack2",
				"Avoid",
				"Parry",
				"Damage_H",
				"Damage_L",
				"C_Guard",
				"Critical",
				"Die",
				"Thanks",
				"Win",
				"Win_Serious",
				"Win_Chain",
				"Win_God",
				"Win_M001",
				"Win_After12",
				"Engage_Attack"
			};
			SwitchGroupName_UnitHp = "UnitHP";
			SwitchNameArray_UnitHp = new string[]
			{
				"High",
				"High_Serious",
				"Middle",
				"Low"
			};
			s_initialized = false;
			s_LoadedPackageFileNameList = new List<string>();
			s_chapterBankName = null;
			strLevelTable = new string[]
			{
				"C",
				"C",
				"B",
				"A",
				"S"
			};
			strPatternTable = new string[]
			{
				"1",
				"2"
			};
			strSituationTable = new string[]
			{
				"Enter",
				"Greet1",
				"Wakeup",
				"Greet2"
			};
			strRingCleaningPatternTable = new string[]
			{
				"V_Ring_Touch",
				"V_Ring_Dirt",
				"V_Ring_Thanks"
			};
		}
	}
}
