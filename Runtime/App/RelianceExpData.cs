namespace App
{
	public class RelianceExpData : StructData<RelianceExpData>
	{
		public string Rexid { get; private set; }
		public byte ExpC { get; private set; }
		public byte ExpB { get; private set; }
		public byte ExpA { get; private set; }

		public static void Load()
		{
			StructData<RelianceExpData>.Load("Reliance", "必要経験値", null);
		}

		public RelianceExpData()
		{
		}
	}
}
