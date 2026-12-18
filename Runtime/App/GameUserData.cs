using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class GameUserData : SingletonClass<GameUserData>
	{
		[Flags]
		public enum Statuses
		{
			ContentsMounted = 1,
			FinishedSetupMap = 2,
			__Casual = 8,
			__Phoenix = 0x10,
			EncountMap = 0x20,
			ContinuedMap = 0x40,
			FixedGrow = 0x80,
			Completed = 0x100,
			TemporarySaved = 0x200,
			TemporaryLoaded = 0x400,
			NetLoginOnce = 0x800,
			RestartMap = 0x1000,
			RecollectionMap = 0x2000,
			IgnoreKizuna = 0x4000,
			EvilCompleted = 0x8000,
			INIT_BEGIN_OF_MAP = 0x4000,
			INIT_END_OF_MAP = 0x3602,
			INIT_END_OF_CONTENTS = 0x601
		}

		public class StatusField : BitFieldTemplate32<Statuses>
		{
			protected override int ToInt(Statuses value)
			{
				return (int)value;
			}

			public StatusField()
			{
				;
			}
		}

		public enum Sequences
		{
			None,
			ChapterSave,
			Sortie,
			Map,
			Hub,
			Kizuna,
			Gmap,
			Chapter,
			Num
		}

		public const int MaxGold = 9999999;
		public const int MaxRefine = 9999;
		public const int MaxPieceOfBond = 9999999;
		public const int MaxVariable = 4096;
		private StatusField m_Status;
		private Sequences m_Sequence;
		private GameMode m_GameMode;
		private Difficulty m_Difficulty;
		private ChapterData m_Chapter;
		private string m_GmapSpot;
		private int m_ContentsIndex;
		private GameVariable m_Variable;
		private int m_Gold;
		private int m_Progress;
		private int m_TrainingCount;
		private int m_ArenaCount;
		private UnitInfo.Mode m_UnitInfoMode;
		private int m_PieceOfBond;
		private int m_TotalPieceOfBond;
		private GameUserGmapData m_GmapData;
		private GameUserHubData m_HubData;
		private ChapterRecord m_ChapterRecord;
		private string m_MascotName;
		private MapEditData m_MapEditData;
		private RelayUserData m_RelayData;
		private ulong m_Identifier;
		private VersusUserData m_VersusData;
		private bool m_IsShowNetTerms;
		private bool m_IsShowNetHowToReport;
		private Difficulty m_EvilDifficulty;
		private const string Flag_RefineIron = "G_所持_IID_てつの晶石";
		private const string Flag_RefineSteel = "G_所持_IID_はがねの晶石";
		private const string Flag_RefineSilver = "G_所持_IID_ぎんの晶石";
		private const string ChallengeRouteFlag = "G_連戦_ルート";
		private const string ChallengeSeedFlag = "G_連戦_乱数";
		private const string ChallengeLevelFlag = "G_連戦_レベル";
		private const string ChallengeBestLevelFlag = "G_連戦_推薦レベル";
		private const string ChallengeOffsetFlag = "G_連戦_オフセット";
		private const string ChallengeTurnFlag = "G_連戦_ターン";
		private const string KeyInvestmentFilene = "G_投資_フィレネ";
		private const string KeyInvestmentBrodia = "G_投資_ブロディア";
		private const string KeyInvestmentIrcion = "G_投資_イルシオン";
		private const string KeyInvestmentSolum = "G_投資_ソルム";
		private static readonly string[] LOCAL_FLAG = new string[26]
		{
			"勝利",
			"敗北",
			"選択結果",
			"行動予約",
			"禁止_攻撃",
			"禁止_交換",
			"禁止_持ち物",
			"禁止_輸送隊",
			"禁止_捨てる",
			"禁止_待機",
			"禁止_号令",
			"禁止_ターン終了",
			"禁止_初期配置",
			"禁止_経験値",
			"禁止_ブレイク",
			"禁止_チェインアタック",
			"禁止_チェインガード",
			"禁止_エンゲージ",
			"禁止_エンゲージキャンセル",
			"禁止_直接ターゲット選択",
			"禁止_実績",
			"自軍フェイズスキップ",
			"敵軍フェイズスキップ",
			"他軍フェイズスキップ",
			"行動後フェイズ終了",
			"リレーバトル未決"
		};
		public const string KeyFieldBGM_Changeable = "G_FieldBGM_切替可能";
		private const string CompletedLongEndingFlag = "G_拠点_ロングエンディング済み";
		private const string CompletedEvilFlag = "G_拠点_邪竜エンディング";
		private const string Flag_RewindEnable = "G_所持_IID_竜の時水晶";
		private const string Flag_RelianceAPlusPermit = "G_所持_IID_約束の指輪";
		private const string Flag_GetPromiseRing = "G_約束の指輪取得済";
		private const string Flag_CC_Enchant = "G_CC_エンチャント";
		private const string Flag_CC_Gunner = "G_CC_マージカノン";
		public StatusField Status
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Status;
			}
		}

		public Sequences Sequence
		{
			get
			{
				return m_Sequence;
			}

			set
			{
				m_Sequence = value;
			}
		}

		public GameVariable Variable
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Variable;
			}
		}

		public ChapterData Chapter
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Chapter;
			}
		}

		public string MascotName
		{
			get
			{
				if (string.IsNullOrEmpty(m_MascotName))
				{
					return Mess.ReplaceStr_DefaultMascotName;
				}

				return m_MascotName;
			}

			set
			{
				m_MascotName = value;
			}
		}

		public static int MaxChallengeLevel
		{
			get
			{
				string key = "やり込みレベル最大値";
				if (Instance.m_Status.Test((Statuses)0x100))
				{
					key = "やり込みレベルクリア後最大値";
				}

				return GameParam.GetInt(key);
			}
		}

		public int ChallengeLevel
		{
			get
			{
				return m_Variable.GetNumber("G_連戦_レベル");
			}

			set
			{
				int min = GameParam.GetInt("やり込みレベル最小値");
				int max = MaxChallengeLevel;
				Variable.Set("G_連戦_レベル", UnityEngine.Mathf.Clamp(value, min, max));
			}
		}

		public bool IsRewindEnable
		{
			get
			{
				return m_Variable.GetBool("G_所持_IID_竜の時水晶");
			}

			set
			{
				if (value)
				{
					Variable.SetNumber(Flag_RewindEnable, 1);
				}
				else
				{
					Variable.SetNumber(Flag_RewindEnable, 0);
				}
			}
		}

		public bool IsRelianceAPlusPermit
		{
			get
			{
				return m_Variable.GetBool("G_所持_IID_約束の指輪");
			}

			set
			{
				Variable.Set(Flag_RelianceAPlusPermit, value);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public Difficulty GetDifficulty(bool isDynamic = true)
		{
			if (isDynamic)
			{
				if (m_Chapter != null && ((int)m_Chapter.Flag & 0x200) != 0)
				{
					int level = m_Variable.GetNumber("G_連戦_レベル");
					return GetChallengeDifficulty(level);
				}

				if (m_Status.Test((Statuses)0x3000) && m_Chapter.HoldLevel != 0)
				{
					return m_EvilDifficulty;
				}
			}

			return m_Difficulty;
		}

		public Difficulty GetEvilDifficulty()
		{
			return m_EvilDifficulty;
		}

		public void CommitForGame()
		{
			GameConfig.Toggle toggle = m_Difficulty == Difficulty.Lunatic ? GameConfig.Toggle.Off : GameConfig.Toggle.On;
			SingletonClass<GameConfig>.Instance.TutorialShow = toggle;
		}

		public static Difficulty GetChallengeDifficulty(int level)
		{
			if (StructTemplate<GameParam>.IsExist())
			{
				if (level >= GameParam.GetInt("やり込みレベルルナティック"))
				{
					return Difficulty.Lunatic;
				}

				if (level >= GameParam.GetInt("やり込みレベルハード"))
				{
					return Difficulty.Hard;
				}
			}

			return Difficulty.Normal;
		}

		public GameUserData()
		{
			m_Status = new StatusField();
			m_Variable = new GameVariable(0x1000);
			m_GmapData = new GameUserGmapData();
			m_HubData = new GameUserHubData();
			m_ChapterRecord = new ChapterRecord();
			m_MapEditData = new MapEditData();
			m_RelayData = new RelayUserData();
			m_VersusData = new VersusUserData();
		}

		static GameUserData()
		{
			LOCAL_FLAG = new string[26]
			{
				"勝利",
				"敗北",
				"選択結果",
				"行動予約",
				"禁止_攻撃",
				"禁止_交換",
				"禁止_持ち物",
				"禁止_輸送隊",
				"禁止_捨てる",
				"禁止_待機",
				"禁止_号令",
				"禁止_ターン終了",
				"禁止_初期配置",
				"禁止_経験値",
				"禁止_ブレイク",
				"禁止_チェインアタック",
				"禁止_チェインガード",
				"禁止_エンゲージ",
				"禁止_エンゲージキャンセル",
				"禁止_直接ターゲット選択",
				"禁止_実績",
				"自軍フェイズスキップ",
				"敵軍フェイズスキップ",
				"他軍フェイズスキップ",
				"行動後フェイズ終了",
				"リレーバトル未決"
			};
		}
	}
}
