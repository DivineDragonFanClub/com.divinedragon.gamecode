using System.Collections.Generic;

namespace App
{
	public class ItemEvolveData : StructDataArray<ItemEvolveData>
	{
		public string Iid { get; private set; }
		public ushort Iron { get; private set; }
		public ushort Steel { get; private set; }
		public ushort Silver { get; private set; }
		public ushort Price { get; private set; }
		public byte RefineLevel { get; private set; }

		public static void Load()
		{
			StructDataArray<ItemEvolveData>.Load("Item", "進化", null);
		}

		public ItemEvolveData()
		{
			;
		}
	}
}
