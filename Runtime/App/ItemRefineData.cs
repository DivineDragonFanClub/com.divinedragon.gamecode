using System.Collections.Generic;

namespace App
{
	public class ItemRefineData : StructDataArray<ItemRefineData>
	{
		public ushort Iron { get; private set; }
		public ushort Steel { get; private set; }
		public ushort Silver { get; private set; }
		public ushort Price { get; private set; }
		public sbyte Power { get; private set; }
		public sbyte Weight { get; private set; }
		public sbyte Hit { get; private set; }
		public sbyte Critical { get; private set; }

		public static void Load()
		{
			StructDataArray<ItemRefineData>.Load("Item", "錬成");
		}

		public ItemRefineData()
		{
		}
	}
}
