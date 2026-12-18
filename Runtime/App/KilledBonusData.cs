using System;

namespace App
{
	public class KilledBonusData : StructDataArray<KilledBonusData>
	{
		public enum Kinds
		{
			None,
			PieceOfBond,
			Exp,
			EngageCount,
			GodExp
		}

		[Flags]
		public enum Flags
		{
			God = 1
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

		public Kinds Kind { get; private set; }
		public int Value { get; private set; }
		public byte Rate { get; private set; }
		public FlagField Flag { get; private set; }
		public string Cid { get; private set; }

		public static void Load()
		{
			StructDataArray<KilledBonusData>.Load("KillBonus", "被撃破", null);
		}

		public KilledBonusData()
		{
		}
	}
}
