using System.Runtime.InteropServices;

namespace App
{
	public class BattleDetail : Pool.Node
	{

		public class CommandParam : BattleParam
		{
			private CalculatorCommand m_Command;
			public CalculatorCommand Command
			{
				get
				{
					return m_Command;
				}
			}

			public CommandParam(string command)
			{
				if (command != null)
				{
					m_Command = SystemCalculatorInstance<GameCalculator>.Instance.FindCommand(command);
				}
			}

			public float Get(string name, BattleInfoSide side)
			{
				var calculatorCommand = SystemCalculatorInstance<GameCalculator>.Instance.FindCommand(name);
				if (calculatorCommand != null)
				{
					return calculatorCommand.Get(side, side.Reverse);
				}

				return 0f;
			}

			public override float Calculate(BattleInfoSide side)
			{
				return m_Command.Get(side, side.Reverse);
			}
		}

		public class DetailParam : CommandParam
		{
			private BattleDetail m_Detail;

			public DetailParam(BattleDetail detail, [Optional] string command) : base(command)
			{
				m_Detail = detail;
			}

			public override float Calculate(BattleInfoSide side)
			{
				return Command.Get(side, side.Reverse);
			}
		}

		public class UnitAttackParam : DetailParam
		{
			public UnitAttackParam(BattleDetail detail) : base(detail, "ユニット攻撃力計算")
			{
			}
		}

		public class UnitDefenseParam : DetailParam
		{
			public UnitDefenseParam(BattleDetail detail) : base(detail, "ユニット防御力計算")
			{
			}
		}

		public class AttackParam : DetailParam
		{
			public AttackParam(BattleDetail detail) : base(detail, "攻撃力計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.GetStatus().Not((BattleInfoSide.Status)0x1100))
				{
					return Command.Get(side, side.Reverse);
				}

				return 0f;
			}
		}

		public class DefenseParam : DetailParam
		{
			public DefenseParam(BattleDetail detail) : base(detail, "防御力計算")
			{
			}
		}

		public class HitParam : DetailParam
		{
			private CalculatorCommand m_InterferenceRod;
			public HitParam(BattleDetail detail) : base(detail, "命中値計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.GetStatus().Test(BattleInfoSide.Status.InterferenceRod))
				{
					return Get("妨害杖命中値計算", side);
				}

				if (side.GetStatus().Test((BattleInfoSide.Status)0x1100))
				{
					return 0f;
				}

				return Command.Get(side, side.Reverse);
			}
		}

		public class AvoidParam : DetailParam
		{
			public AvoidParam(BattleDetail detail) : base(detail, "回避値計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.Reverse.GetStatus().Test(BattleInfoSide.Status.InterferenceRod))
				{
					return Get("妨害杖回避値計算", side);
				}

				return Command.Get(side, side.Reverse);
			}
		}

		public class CriticalParam : DetailParam
		{
			public CriticalParam(BattleDetail detail) : base(detail, "必殺値計算")
			{
			}
		}

		public class SecureParam : DetailParam
		{
			public SecureParam(BattleDetail detail) : base(detail, "必殺回避計算")
			{
			}
		}

		public class ContinuousParam : DetailParam
		{
			public ContinuousParam(BattleDetail detail) : base(detail, "攻撃速度計算")
			{
			}
		}

		public class SimplePowerParam : CommandParam
		{
			public SimplePowerParam() : base("威力計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.Reverse.Unit != null && side.UnitItem.Index != 0)
				{
					if (!side.GetStatus().Test((BattleInfoSide.Status)0x3100))
					{
						if (side.GetStatus().Test((BattleInfoSide.Status)4))
						{
							return Get("チェインアタック威力計算", side);
						}

						if (side.GetStatus().Test((BattleInfoSide.Status)0x40000000))
						{
							return Get("割込み威力計算", side);
						}

						return Command.Get(side, side.Reverse);
					}
				}

				return 0f;
			}
		}

		public class SimpleHitParam : CommandParam
		{
			protected override Kinds Kind
			{
				get
				{
					return (Kinds)1;
				}
			}

			public SimpleHitParam() : base("命中率計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.Reverse.Unit != null && side.UnitItem.Index != 0)
				{
					if (side.GetStatus().Test(BattleInfoSide.Status.ChainAttack))
					{
						return Get("チェインアタック命中率計算", side);
					}

					return Command.Get(side, side.Reverse);
				}

				return 0f;
			}
		}

		public class SimpleCriticalParam : CommandParam
		{
			protected override Kinds Kind
			{
				get
				{
					return (Kinds)1;
				}
			}

			public SimpleCriticalParam() : base("必殺率計算")
			{
			}

			public override float Calculate(BattleInfoSide side)
			{
				if (side.Reverse.Unit != null && side.UnitItem.Index != 0)
				{
					if (!side.GetStatus().Test((BattleInfoSide.Status)0x3100))
					{
						if (side.GetStatus().Test((BattleInfoSide.Status)4))
						{
							return base.Get("チェインアタック必殺率計算", side);
						}

						return Command.Get(side, side.Reverse);
					}
				}

				return 0f;
			}
		}

		public CapabilityInt Capability { get; private set; }

		private int[] m_BaseParams;
		private BattleParam[] m_BattleParams;
		public BattleCalculator.Attributes AttackAttribute { get; set; }
		public SkillData.Layers SkillLayers { get; set; }

		private SkillArray m_ActiveSkill = new SkillArray();

		public BattleParam SimpleHit
		{
			get
			{
				return m_BattleParams[10];
			}
		}

		public BattleParam SimpleCritical
		{
			get
			{
				return m_BattleParams[11];
			}
		}

		public BattleDetail()
		{
			Capability = new CapabilityInt(0);
			m_BaseParams = new int[20];
			m_BattleParams = new BattleParam[12];
			m_BattleParams[0] = new UnitAttackParam(this);
			m_BattleParams[1] = new UnitDefenseParam(this);
			m_BattleParams[2] = new AttackParam(this);
			m_BattleParams[3] = new DefenseParam(this);
			m_BattleParams[4] = new HitParam(this);
			m_BattleParams[5] = new AvoidParam(this);
			m_BattleParams[6] = new CriticalParam(this);
			m_BattleParams[7] = new SecureParam(this);
			m_BattleParams[8] = new ContinuousParam(this);
			m_BattleParams[9] = new SimplePowerParam();
			m_BattleParams[10] = new SimpleHitParam();
			m_BattleParams[11] = new SimpleCriticalParam();
			Clear();
		}

		public override void OnEnter()
		{
			Clear();
		}

		public override void OnExit()
{}
		public void Clear()
		{
			Capability.Clear();
			for (int i = 0; i < 20; i++)
			{
				m_BaseParams[i] = 0;
			}

			for (int i = 0; i < 12; i++)
			{
				m_BattleParams[i].Clear();
			}

			AttackAttribute = BattleCalculator.Attributes.None;
			SkillLayers = (SkillData.Layers)0;
			m_ActiveSkill.Clear();
		}
	}
}
