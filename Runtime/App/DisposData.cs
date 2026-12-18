using System;

namespace App
{
	public class DisposData : StructDataArray<DisposData>
	{
		[Flags]
		public enum Flags
		{
			Normal = 1,
			Hard = 2,
			Lunatic = 4,
			Create = 8,
			Leader = 0x10,
			NotMove = 0x20,
			Edge = 0x40,
			Pos = 0x80,
			Must = 0x100,
			Fix = 0x200,
			Guest = 0x400,
			MaskSortie = 0x380,
			MaskDifficulty = 7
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

		[Flags]
		public enum AIFlags
		{
			NotActivateByAttacked = 1,
			Dummy = 2,
			ZeroAttack = 4,
			Heal = 8,
			Break = 0x10,
			Chain = 0x20,
			EquipShortAfterLongRange = 0x40,
			MoveBreak = 0x80,
			EngageAttackOnce = 0x100
		}

		public enum Directions
		{
			None,
			Up,
			UpperRight,
			Right,
			LowerRight,
			Down,
			LowerLeft,
			Left,
			UpperLeft
		}

		public enum State
		{
			Normal = 0,
			Rampage = 1,
			Keep = -1
		}

		public sealed class AIFlagField : BitFieldTemplate32<AIFlags>
		{
			public AIFlagField(int f)
			{
				m_Value = f;
			}

			public AIFlagField(AIFlags f)
			{
				m_Value = (int)f;
			}

			protected override int ToInt(AIFlags value)
			{
				return (int)value;
			}
		}

		public class Item
		{
			public string Iid { get; private set; }
			public int Drop { get; private set; }

			public Item()
			{
			}
		}

		public const int ITEM_COUNT = 6;
		public string Group { get; private set; }
		public string Pid { get; private set; }
		public string Tid { get; private set; }
		public FlagField Flag { get; private set; }
		public string Jid { get; private set; }
		public string Sid { get; private set; }
		public string Bid { get; private set; }
		public sbyte AppearX { get; private set; }
		public sbyte AppearY { get; private set; }
		public sbyte DisposX { get; private set; }
		public sbyte DisposY { get; private set; }
		public Directions Direction { get; private set; }
		public sbyte Rotation { get; private set; }
		public byte LevelN { get; private set; }
		public byte LevelH { get; private set; }
		public byte LevelL { get; private set; }
		public Item[] Items { get; private set; }
		public Item Item1 { get; private set; }
		public Item Item2 { get; private set; }
		public Item Item3 { get; private set; }
		public Item Item4 { get; private set; }
		public Item Item5 { get; private set; }
		public Item Item6 { get; private set; }
		public string Gid { get; private set; }
		public byte HpStockCount { get; private set; }
		public State State0 { get; private set; }
		public State State1 { get; private set; }
		public State State2 { get; private set; }
		public State State3 { get; private set; }
		public State State4 { get; private set; }
		public State State5 { get; private set; }
		public string AI_ActionName { get; private set; }
		public string AI_ActionVal { get; private set; }
		public string AI_MindName { get; private set; }
		public string AI_MindVal { get; private set; }
		public string AI_AttackName { get; private set; }
		public string AI_AttackVal { get; private set; }
		public string AI_MoveName { get; private set; }
		public string AI_MoveVal { get; private set; }
		public string AI_BattleRate { get; private set; }
		public byte AI_Priority { get; private set; }
		public sbyte AI_HealRateA { get; private set; }
		public sbyte AI_HealRateB { get; private set; }
		public uint AI_BandNo { get; private set; }
		public string AI_MoveLimit { get; private set; }
		public AIFlagField AI_Flag { get; private set; }
		public byte LevelMin { get; private set; }
		public byte LevelMax { get; private set; }
		public sbyte Force { get; private set; }

		public Force.Type ForceType
		{
			get
			{
				return (Force.Type)Force;
			}
		}

		public static void Load(string FileName)
		{
			string path = "Dispos/" + FileName;
			StructDataArray<DisposData>.Load(path, "配置", null);
		}

		public DisposData()
		{
			Items = new Item[6];
			Item1 = Items[0] = new Item();
			Item2 = Items[1] = new Item();
			Item3 = Items[2] = new Item();
			Item4 = Items[3] = new Item();
			Item5 = Items[4] = new Item();
			Item6 = Items[5] = new Item();
		}

		public override void OnBuild()
		{
			if (AppearX == 0 && AppearY == 0)
			{
				AppearX = DisposX;
				AppearY = DisposY;
			}

			if (DisposX == 0 && DisposY == 0)
			{
				DisposX = AppearX;
				DisposY = AppearY;
			}

			if (!string.IsNullOrEmpty(Pid))
			{
				Tid = Pid.Replace("PID_", "TID_");
			}
		}

		public override void OnRelease()
		{
		}
	}
}
