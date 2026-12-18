namespace App
{
	public class SupportData : StructDataArray<SupportData>
	{
		public sbyte Level { get; private set; }
		public sbyte Hit { get; private set; }
		public sbyte Critical { get; private set; }
		public sbyte Avoid { get; private set; }
		public sbyte Secure { get; private set; }

		public static void Load()
		{
			StructDataArray<SupportData>.Load("Reliance", "支援効果", null);
		}

		public SupportData()
		{
			;
		}
	}
}
