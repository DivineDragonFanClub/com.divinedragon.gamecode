using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class MapOverlap : SingletonClass<MapOverlap>
	{
		public class Data
		{
			public int Hp { get; set; }

			public int MaxHp
			{
				get
{return default;}			}

			public bool CanBreakable()
{return default;}		}

		public static TerrainData GetTerrain(int x, int z)
{return default;}
		public static Data GetData(int x, int z)
{return default;}
		public static int GetMoveCost(int x, int z)
{return default;}
		public static int GetFlyCost(int x, int z)
{return default;}	}
}
