using System;

namespace App
{
	public class Database
	{
		private static Type[] s_Types =new Type[]
		{
			typeof(GameParam),
			typeof(ChapterData),
			typeof(SkillData),
			typeof(ItemData),
			typeof(PersonData),
			typeof(JobData),
			typeof(BattleStyle),
			typeof(ItemRefineData),
			typeof(ItemEvolveData),
			typeof(AccessoryData),
			typeof(TerrainCostData),
			typeof(TerrainData),
			typeof(EffectData),
			typeof(EffectSequence),
			typeof(AssetTable),
			typeof(Combat.AnimSetDB),
			typeof(RelianceData),
			typeof(RelianceExpData),
			typeof(SupportData),
			typeof(CalculatorData),
			typeof(GroundAttribute),
			typeof(GodData),
			typeof(GodGrowthData),
			typeof(GodLevelData),
			typeof(RingData),
			typeof(RangeData),
			typeof(KilledBonusData),
			typeof(GodWeaponRefineData)
		};
		private static bool s_Completed = false;
		private static bool StaticFunc(Type type, string name)
		{
			while (type != null)
			{
				System.Reflection.MethodInfo method = type.GetMethod(name, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.InvokeMethod);
				if (method != null)
				{
					method.Invoke(null, null);
					return true;
				}

				type = type.BaseType;
			}

			return false;
		}

		private static void StaticFunc(Type[] types, string name)
		{
			foreach (Type type in types)
			{
				StaticFunc(type, name);
			}
		}

		public static void Load()
		{
			StaticFunc(s_Types, "Load");
		}

		public static void Completed()
		{
			StaticFunc(s_Types, "Completed");
			s_Completed = true;
		}

		public static bool IsCompleted()
		{
			return s_Completed;
		}

		public static void Unload()
		{
			StaticFunc(s_Types, "Unload");
			StructDataArray<EventData>.Unload();
			StructDataArray<DisposData>.Unload();
		}

		public static Type[] GetTypes()
		{
			return s_Types;
		}

		public Database()
		{
		}
	}
}
