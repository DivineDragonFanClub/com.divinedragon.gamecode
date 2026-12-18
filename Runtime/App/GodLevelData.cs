namespace App
{
	public class GodLevelData : StructData<GodLevelData>
	{
		public string Level { get; private set; }
		public int Exp { get; private set; }
		public string RelianceLevel { get; private set; }
		public int Cost { get; private set; }

		public static void Load()
		{
			Load("God", "絆レベル");
		}

		public static int GetMaxLevel()
		{
			return GetCount() - 1;
		}

		public static GodLevelData GetMaxLevelData()
		{
			return Get(GetCount() - 1);
		}

		public GodData.RelianceLevel GetRelianceLevel()
		{
			string text = RelianceLevel;
			if (text != null)
			{
				if (text == "S")
				{
					return GodData.RelianceLevel.S;
				}

				if (text == "A")
				{
					return GodData.RelianceLevel.A;
				}

				if (text == "B")
				{
					return GodData.RelianceLevel.B;
				}

				if (text == "C")
				{
					return GodData.RelianceLevel.C;
				}

				if (text == "D")
				{
					return GodData.RelianceLevel.D;
				}
			}

			return GodData.RelianceLevel.D;
		}

		public GodLevelData()
		{
		}
	}
}
