using App.Talk3D;

namespace App
{
	public class GameConfig : SingletonClass<GameConfig>
	{
		public enum Modes
		{
			Quality,
			Performance
		}

		public enum StickTriggerMarginType
		{
			Small,
			Medium,
			Large
		}

		public enum AnimeType
		{
			Off,
			On,
			PlayerUnit,
			PlayerTurn
		}

		public enum UnitInfoType
		{
			Info0,
			Info1,
			Info2,
			Info3,
			Info4,
			Info5,
			Info6
		}

		public enum AllInfo
		{
			Off,
			On,
			Num
		}

		public enum AllInfoSwitch
		{
			Toggle,
			Press
		}

		public enum SpeedType
		{
			Slow,
			Normal,
			Fast
		}

		public enum OperationType
		{
			Indirect,
			Direct
		}

		public enum Toggle
		{
			Off,
			On
		}

		public enum EngageAnimeType
		{
			Off,
			Once,
			On
		}

		public enum MinimapType
		{
			Large,
			Small,
			Off
		}

		public enum MapCursorMoveTyep
		{
			Cell,
			Unit
		}

		public enum DragonRideOperationType
		{
			Stick,
			Gyro
		}

		public const float ValumeMax = 1f;
		public const float ValumeMin = 0f;
		public Modes Mode { get; set; }
		public float MapGridAlpha { get; set; }
		public StickTriggerMarginType StickTriggerMargin { get; set; }
		public AllInfoSwitch AllInfoSwitchType { get; set; }
		public AnimeType BattleSceneType { get; set; }
		public AnimeType SupportSceneType { get; set; }
		public UnitInfoType MapInfoUnitPage { get; set; }
		public OperationType MapUnitOperation { get; set; }
		public bool BattleCameraReverseHorizontal { get; set; }
		public bool BattleCameraReverseVertical { get; set; }
		public bool HubCameraReverseHorizontal { get; set; }
		public bool HubCameraReverseVertical { get; set; }
		public SpeedType GameSpeed { get; set; }
		public MinimapType MapMinimap { get; set; }
		public Toggle MapUnitGauge { get; set; }
		public EngageAnimeType EngageAnim { get; set; }
		public Toggle AISkip { get; set; }
		public Toggle TutorialShow { get; set; }
		public TalkSequence.PlayMode TalkPlayMode { get; set; }
		public float VolumeBgm { get; set; }
		public float VolumeSe { get; set; }
		public float VolumeEnv { get; set; }
		public float VolumeVoice { get; set; }
		public string FieldBGMPlayer { get; set; }
		public string FieldBGMEnemy { get; set; }
		public bool IsEnableNetwork { get; set; }
		public DragonRideOperationType DragonRideOperation { get; set; }
		public AllInfo AllInfoType { get; set; }
		public MapCursorMoveTyep MapCursorMove { get; set; }

		protected override void OnCreate()
		{
			Initialize();
		}

		public void Initialize()
		{
			this.AllInfoType = AllInfo.Off;
			this.MapCursorMove = MapCursorMoveTyep.Unit;
			this.MapInfoUnitPage = UnitInfoType.Info0;
			this.MapUnitOperation = OperationType.Direct;
			this.Mode = Modes.Quality;
			this.MapGridAlpha = 0f;
			this.StickTriggerMargin = StickTriggerMarginType.Medium;
			this.AllInfoSwitchType = AllInfoSwitch.Toggle;
			this.BattleCameraReverseHorizontal = false;
			this.BattleCameraReverseVertical = false;
			this.HubCameraReverseHorizontal = false;
			this.HubCameraReverseVertical = false;
			this.MapMinimap = MinimapType.Small;
			this.MapUnitGauge = Toggle.On;
			this.EngageAnim = EngageAnimeType.Once;
			this.AISkip = Toggle.Off;
			GameUserData userData = SingletonClass<GameUserData>.Instance;
			if (userData != null)
			{
				userData.CommitForGame();
			}

			this.GameSpeed = SpeedType.Normal;
			this.BattleSceneType = AnimeType.On;
			this.SupportSceneType = AnimeType.On;
			this.TalkPlayMode = TalkSequence.PlayMode.Manual;
			this.IsEnableNetwork = false;
			this.VolumeBgm = 0.8f;
			this.VolumeSe = 0.8f;
			this.VolumeEnv = 0.8f;
			this.VolumeVoice = 0.8f;
			this.FieldBGMPlayer = string.Empty;
			this.FieldBGMEnemy = string.Empty;
			this.DragonRideOperation = DragonRideOperationType.Stick;
		}

		public static bool IsFast()
		{
			GameConfig instance = SingletonClass<GameConfig>.Instance;
			if (instance)
			{
				SpeedType gameSpeed = SingletonClass<GameConfig>.Instance.GameSpeed;
				if (gameSpeed == SpeedType.Fast)
				{
					return Pad.IsButton(Pad.A | Pad.Y | Pad.R);
				}

				if ((int)gameSpeed == 2)
				{
					return true;
				}
			}

			return false;
		}

		public GameConfig()
		{
			;
		}
	}
}
