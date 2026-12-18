using System.Collections.Generic;

namespace App
{
	public class SystemCalculator : CalculatorManager
	{
		private class ItemKindSwordCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "剣";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public ItemKindSwordCommand()
			{
			}
		}

		private class ItemKindLanceCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "槍";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public ItemKindLanceCommand()
			{
			}
		}

		private class ItemKindAxeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "斧";
				}
			}

			public override float Get()
			{
				return 3f;
			}

			public ItemKindAxeCommand()
			{
			}
		}

		private class ItemKindBowCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "弓";
				}
			}

			public override float Get()
			{
				return 4f;
			}

			public ItemKindBowCommand()
			{
			}
		}

		private class ItemKindDaggerCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "短剣";
				}
			}

			public override float Get()
			{
				return 5f;
			}

			public ItemKindDaggerCommand()
			{
			}
		}

		private class ItemKindMagicCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "魔道書";
				}
			}

			public override float Get()
			{
				return 6f;
			}

			public ItemKindMagicCommand()
			{
			}
		}

		private class ItemKindRodCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "杖";
				}
			}

			public override float Get()
			{
				return 7f;
			}

			public ItemKindRodCommand()
			{
			}
		}

		private class ItemKindFistCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "拳";
				}
			}

			public override float Get()
			{
				return 8f;
			}

			public ItemKindFistCommand()
			{
			}
		}

		private class ItemKindSpecialCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "特殊";
				}
			}

			public override float Get()
			{
				return 9f;
			}

			public ItemKindSpecialCommand()
			{
			}
		}

		private class RodTypeBasicCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "基本杖";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public RodTypeBasicCommand()
			{
			}
		}

		private class RodTypeHealCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "回復杖";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public RodTypeHealCommand()
			{
			}
		}

		private class RodTypeInterferenceCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "妨害杖";
				}
			}

			public override float Get()
			{
				return 3f;
			}

			public RodTypeInterferenceCommand()
			{
			}
		}

		private class DifficultyNormalCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "ノーマル";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public DifficultyNormalCommand()
			{
			}
		}

		private class DifficultyHardCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "ハード";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public DifficultyHardCommand()
			{
			}
		}

		private class DifficultyLunaticCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "ルナティック";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public DifficultyLunaticCommand()
			{
			}
		}

		private class GameModeCasualCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "カジュアル";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public GameModeCasualCommand()
			{
			}
		}

		private class GameModeClassicCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "クラシック";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public GameModeClassicCommand()
			{
			}
		}

		private class Force1stCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "１軍";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public Force1stCommand()
			{
			}
		}

		private class Force2ndCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "２軍";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public Force2ndCommand()
			{
			}
		}

		private class Force3rdCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "３軍";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public Force3rdCommand()
			{
			}
		}

		private class GoodCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "有利";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public GoodCommand()
			{
			}
		}

		private class BadCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "不利";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public BadCommand()
			{
			}
		}

		private class JobRankLowCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "下級職";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public JobRankLowCommand()
			{
			}
		}

		private class JobRankHighCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "上級職";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public JobRankHighCommand()
			{
			}
		}

		private class GenderMaleCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "男性";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public GenderMaleCommand()
			{
			}
		}

		private class GenderFemaleCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "女性";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public GenderFemaleCommand()
			{
			}
		}

		private abstract class BattleStyleCommand : CalculatorCommand
		{
			protected abstract BattleStyle.Types Style { get; }

			public override string Name
			{
				get
				{
					return BattleStyle.GetName(Style);
				}
			}

			public override float Get()
			{
				return (float)Style;
			}

			protected BattleStyleCommand()
			{
			}
		}

		private class BattleStyleCooperationCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Cooperation;
				}
			}

			public BattleStyleCooperationCommand()
			{
			}
		}

		private class BattleStyleHorseCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Horse;
				}
			}

			public BattleStyleHorseCommand()
			{
			}
		}

		private class BattleStyleCovertCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Covert;
				}
			}

			public BattleStyleCovertCommand()
			{
			}
		}

		private class BattleStyleHeavyCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Heavy;
				}
			}

			public BattleStyleHeavyCommand()
			{
			}
		}

		private class BattleStyleFlyCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Fly;
				}
			}

			public BattleStyleFlyCommand()
			{
			}
		}

		private class BattleStyleMagicCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Magic;
				}
			}

			public BattleStyleMagicCommand()
			{
			}
		}

		private class BattleStylePranaCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Prana;
				}
			}

			public BattleStylePranaCommand()
			{
			}
		}

		private class BattleStyleDragonCommand : BattleStyleCommand
		{
			protected override BattleStyle.Types Style
			{
				get
				{
					return BattleStyle.Types.Dragon;
				}
			}

			public BattleStyleDragonCommand()
			{
			}
		}

		private class WeaponLevelSCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "Ｓ";
				}
			}

			public override float Get()
			{
				return 5f;
			}

			public WeaponLevelSCommand()
			{
			}
		}

		private class WeaponLevelACommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "Ａ";
				}
			}

			public override float Get()
			{
				return 4f;
			}

			public WeaponLevelACommand()
			{
			}
		}

		private class WeaponLevelBCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "Ｂ";
				}
			}

			public override float Get()
			{
				return 3f;
			}

			public WeaponLevelBCommand()
			{
			}
		}

		private class WeaponLevelCCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "Ｃ";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public WeaponLevelCCommand()
			{
			}
		}

		private class WeaponLevelDCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "Ｄ";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public WeaponLevelDCommand()
			{
			}
		}

		private class PhaseCurrentCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "自軍";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public PhaseCurrentCommand()
			{
				return;
			}
		}

		private class PhaseOtherCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "他軍";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public PhaseOtherCommand()
			{
				return;
			}
		}

		private class BattleSideOffenseCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "攻め";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public BattleSideOffenseCommand()
			{
				return;
			}
		}

		private class BattleSideDefenseCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "受け";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public BattleSideDefenseCommand()
			{
				return;
			}
		}

		private class BattleSideChainOffenseCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "援護";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public BattleSideChainOffenseCommand()
			{
				return;
			}
		}

		private class BattleSideChainDefenseCommand : GameCalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "救援";
				}
			}

			public override float Get()
			{
				return 26f;
			}

			public BattleSideChainDefenseCommand()
			{
				return;
			}
		}

		private class PersonIndexCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "個人";
				}
			}

			public override float Func(string arg)
			{
				return (float)StructData<PersonData>.GetIndex(arg);
			}

			public PersonIndexCommand()
			{
			}
		}

		private class JobIndexCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "兵種";
				}
			}

			public override float Func(string arg)
			{
				return StructData<JobData>.GetIndex(arg);
			}

			public JobIndexCommand()
			{
			}
		}

		private class ItemIndexCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "アイテム";
				}
			}

			public override float Func(string arg)
			{
				return (float)StructData<ItemData>.GetIndex(arg);
			}

			public ItemIndexCommand()
			{
			}
		}

		private class PhysicalAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "物理属性";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public PhysicalAttributeCommand()
			{
			}
		}

		private class MagicAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "魔法属性";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public MagicAttributeCommand()
			{
			}
		}

		private class WalkAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "歩行属性";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public WalkAttributeCommand()
			{
			}
		}

		private class HorseAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "騎馬属性";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public HorseAttributeCommand()
			{
			}
		}

		private class HeavyAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "重装属性";
				}
			}

			public override float Get()
			{
				return 4f;
			}

			public HeavyAttributeCommand()
			{
			}
		}

		private class FlyAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "飛行属性";
				}
			}

			public override float Get()
			{
				return 8f;
			}

			public FlyAttributeCommand()
			{
			}
		}

		private class DragonAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "竜族属性";
				}
			}

			public override float Get()
			{
				return 8f;
			}

			public DragonAttributeCommand()
			{
			}
		}

		private class EvilAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "邪竜属性";
				}
			}

			public override float Get()
			{
				return 32f;
			}

			public EvilAttributeCommand()
			{
			}
		}

		private class MorphAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "異形属性";
				}
			}

			public override float Get()
			{
				return 64f;
			}

			public MorphAttributeCommand()
			{
			}
		}

		private class NoneAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "無属性";
				}
			}

			public override float Get()
			{
				return 0f;
			}

			public NoneAttributeCommand()
			{
			}
		}

		private class FireAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "炎属性";
				}
			}

			public override float Get()
			{
				return 1f;
			}

			public FireAttributeCommand()
			{
			}
		}

		private class ThunderAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "雷属性";
				}
			}

			public override float Get()
			{
				return 2f;
			}

			public ThunderAttributeCommand()
			{
			}
		}

		private class WindAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "風属性";
				}
			}

			public override float Get()
			{
				return 3f;
			}

			public WindAttributeCommand()
			{
			}
		}

		private class IceAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "氷属性";
				}
			}

			public override float Get()
			{
				return 4f;
			}

			public IceAttributeCommand()
			{
			}
		}

		private class LightAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "光属性";
				}
			}

			public override float Get()
			{
				return 5f;
			}

			public LightAttributeCommand()
			{
			}
		}

		private class DarkAttributeCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "闇属性";
				}
			}

			public override float Get()
			{
				return 6f;
			}

			public DarkAttributeCommand()
			{
			}
		}

		private class SkillIndexCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "スキル";
				}
			}

			public override float Func(string arg)
			{
				return (float)StructData<SkillData>.GetIndex(arg);
			}

			public SkillIndexCommand()
			{
			}
		}

		private class MoveCostCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "移動コスト";
				}
			}

			public override int ArgNum
			{
				get
				{
					return 3;
				}
			}

			public override float Func(List<float> args)
			{
				float cost = 0f;
				if (MapImage.Instance)
				{
					int moveType = (int)UnityEngine.Mathf.Abs(args[0]);
					int x = (int)UnityEngine.Mathf.Abs(args[1]);
					int z = (int)UnityEngine.Mathf.Abs(args[2]);
					MapImage mapImage = MapImage.Instance;
					if (((mapImage.PlayAreaZ2 - z) * (z - mapImage.PlayAreaZ1) | (mapImage.PlayAreaX2 - x) * (x - mapImage.PlayAreaX1)) >= 0)
					{
						cost = TerrainCostData.GetCost((JobData.MoveTypes)moveType, x, z);
					}
				}

				return cost;
			}

			public MoveCostCommand()
			{
			}
		}

		private class VsyncCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "vsync";
				}
			}

			public override float Func(List<float> args)
			{
				if (args.Count > 0)
				{
					float num = args[0];
					GameTime.SetVsyncCount((int)(num != float.PositiveInfinity ? num : -num));
					return args[0];
				}

				return 0f;
			}

			public VsyncCommand()
			{
			}
		}

		private class ScreenShotCommand : CalculatorCommand
		{
			public override string Name
			{
				get
				{
					return "ss";
				}
			}

			public ScreenShotCommand()
			{
			}
		}

		public SystemCalculator()
		{
			AddCommand(new VsyncCommand());
			AddCommand(new ScreenShotCommand());
			AddCommand(new DifficultyNormalCommand());
			AddCommand(new DifficultyHardCommand());
			AddCommand(new DifficultyLunaticCommand());
			AddCommand(new GameModeCasualCommand());
			AddCommand(new GameModeClassicCommand());
			AddCommand(new Force1stCommand());
			AddCommand(new Force2ndCommand());
			AddCommand(new Force3rdCommand());
			AddCommand(new GoodCommand());
			AddCommand(new BadCommand());
			AddCommand(new JobRankLowCommand());
			AddCommand(new JobRankHighCommand());
			AddCommand(new GenderMaleCommand());
			AddCommand(new GenderFemaleCommand());
			AddCommand(new BattleStyleCooperationCommand());
			AddCommand(new BattleStyleHorseCommand());
			AddCommand(new BattleStyleCovertCommand());
			AddCommand(new BattleStyleHeavyCommand());
			AddCommand(new BattleStyleFlyCommand());
			AddCommand(new BattleStyleMagicCommand());
			AddCommand(new BattleStylePranaCommand());
			AddCommand(new BattleStyleDragonCommand());
			AddCommand(new WeaponLevelSCommand());
			AddCommand(new WeaponLevelACommand());
			AddCommand(new WeaponLevelBCommand());
			AddCommand(new WeaponLevelCCommand());
			AddCommand(new WeaponLevelDCommand());
			AddCommand(new PhaseCurrentCommand());
			AddCommand(new PhaseOtherCommand());
			AddCommand(new BattleSideOffenseCommand());
			AddCommand(new BattleSideDefenseCommand());
			AddCommand(new BattleSideChainOffenseCommand());
			AddCommand(new BattleSideChainDefenseCommand());
			AddCommand(new ItemKindSwordCommand());
			AddCommand(new ItemKindLanceCommand());
			AddCommand(new ItemKindAxeCommand());
			AddCommand(new ItemKindBowCommand());
			AddCommand(new ItemKindDaggerCommand());
			AddCommand(new ItemKindMagicCommand());
			AddCommand(new ItemKindRodCommand());
			AddCommand(new ItemKindFistCommand());
			AddCommand(new ItemKindSpecialCommand());
			AddCommand(new RodTypeBasicCommand());
			AddCommand(new RodTypeHealCommand());
			AddCommand(new RodTypeInterferenceCommand());
			AddCommand(new PersonIndexCommand());
			AddCommand(new JobIndexCommand());
			AddCommand(new ItemIndexCommand());
			AddCommand(new PhysicalAttributeCommand());
			AddCommand(new MagicAttributeCommand());
			AddCommand(new WalkAttributeCommand());
			AddCommand(new HorseAttributeCommand());
			AddCommand(new HeavyAttributeCommand());
			AddCommand(new FlyAttributeCommand());
			AddCommand(new DragonAttributeCommand());
			AddCommand(new EvilAttributeCommand());
			AddCommand(new MorphAttributeCommand());
			AddCommand(new NoneAttributeCommand());
			AddCommand(new FireAttributeCommand());
			AddCommand(new ThunderAttributeCommand());
			AddCommand(new WindAttributeCommand());
			AddCommand(new IceAttributeCommand());
			AddCommand(new LightAttributeCommand());
			AddCommand(new DarkAttributeCommand());
			AddCommand(new SkillIndexCommand());
			AddCommand(new MoveCostCommand());
		}
	}
}
