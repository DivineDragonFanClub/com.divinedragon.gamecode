namespace App
{
	public class JobIntroData : StructDataArray<JobIntroData>
	{
		public enum BattleType
		{
			None,
			Attack1,
			Attack2,
			Attack3,
			Attack4,
			Attack5,
			Miss,
			Parry,
			Guard,
			Heal,
			Finish
		}

		public bool DLC { get; private set; }
		public string[] Person { get; private set; }
		public string[] Job { get; private set; }
		public string[] Weapon { get; private set; }
		public string[] Enemy { get; private set; }
		public string[] EnemyJob { get; private set; }
		public string[] EnemyWeapon { get; private set; }
		public int X { get; private set; }
		public int Z { get; private set; }
		public float Distance { get; private set; }
		public string Field { get; private set; }
		public BattleType Attack { get; private set; }
		public BattleType Counter { get; private set; }
		public BattleType Pursuit { get; private set; }

		public static void Load(string progress)
		{
			string sheetName = string.Concat("兵種紹介", progress);
			StructDataArray<JobIntroData>.Load("JobIntroduction", sheetName, null);
			JobIntroData reference = new JobIntroData();
			foreach (StructDataArrayList<JobIntroData> list in StructDataArray<JobIntroData>.ArrayList)
			{
				foreach (JobIntroData data in list)
				{
					if (data.Index == 0)
					{
						data.Index = reference.Index;
					}

					if (data.Hash == 0)
					{
						data.Hash = reference.Hash;
					}
				}
			}
		}

		public JobIntroData()
		{
		}
	}
}
