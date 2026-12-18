using System.Collections.Generic;

namespace App
{
	public class UnitReliance
	{
		public const int MaxScore = 100;
		private const int Version = 1;
		private static Dictionary<string, UnitRelianceData> s_DataDict;
		private static EachDictionary<int, UnitRelianceData> s_EachDataDict;

		public static UnitRelianceData TryGet(string pidA, string pidB)
		{
			PersonData personA = StructData<PersonData>.TryGet(pidA);
			PersonData personB = StructData<PersonData>.TryGet(pidB);
			UnitRelianceData data = null;
			if (personA != null && personB != null)
			{
				if (!s_EachDataDict.TryGetValue(personA.Hash, personB.Hash, out data))
				{
					data = null;
				}
			}

			return data;
		}

		public static SupportData TryGetSupportData(Unit unitA, Unit unitB, out RelianceData.Level level)
		{
			if (unitA != null && unitB != null && unitA.Person != null && unitB.Person != null)
			{
				string pidA = unitA.Person.Pid;
				string pidB = unitB.Person.Pid;
				level = RelianceData.Level.None;
				UnitRelianceData data = TryGet(pidA, pidB);
				SupportData supportData = null;
				if (data != null)
				{
					level = data.Level;
					if (level == RelianceData.Level.None)
					{
						return null;
					}

					StructDataArrayList<SupportData> supports = StructDataArray<SupportData>.TryGet(unitB.Person.SupportCategory);
					supportData = null;
					if (supports != null)
					{
						supportData = supports[(int)level - 1];
					}
				}

				return supportData;
			}

			level = RelianceData.Level.None;
			return null;
		}

		public UnitReliance()
		{
		}
	}
}
