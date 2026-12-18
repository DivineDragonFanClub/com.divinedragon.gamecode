using UnityEngine;

namespace App
{
	public class TerrainCostData : StructData<TerrainCostData>
	{
		private byte[] Costs;
		public string Name { get; private set; }
		public byte ColorR { get; private set; }
		public byte ColorG { get; private set; }
		public byte ColorB { get; private set; }
		public byte ColorA { get; private set; }
		public Color Color { get; private set; }

		public byte None
		{
			get
			{
				return Costs[0];
			}

			private set
			{
				Costs[0] = value;
			}
		}

		public byte Foot
		{
			get
			{
				return Costs[1];
			}

			private set
			{
				Costs[1] = value;
			}
		}

		public byte Horse
		{
			get
			{
				return Costs[2];
			}

			private set
			{
				Costs[2] = value;
			}
		}

		public byte Fly
		{
			get
			{
				return Costs[3];
			}

			private set
			{
				Costs[3] = value;
			}
		}

		public byte Dragon
		{
			get
			{
				return Costs[4];
			}

			private set
			{
				Costs[4] = value;
			}
		}

		public byte Pad
		{
			get
			{
				return Costs[5];
			}

			private set
			{
				Costs[5] = value;
			}
		}

		public static void Load()
		{
			StructData<TerrainCostData>.Load("Terrain", "地形コスト", null);
		}

		public TerrainCostData()
		{
			Costs = new byte[6];
		}

		public override void OnBuild()
		{
			Color = new Color32(ColorR, ColorG, ColorB, ColorA);
		}

		public static int GetCost(JobData.MoveTypes moveType, int x, int z)
		{
			if (SingletonClass<MapImage>.Instance == null)
			{
				return 0;
			}

			int costWithoutOverlap = GetCostWithoutOverlap(moveType, x, z);
			int overlapCost;
			if ((uint)(moveType - JobData.MoveTypes.Fly) < 2u)
			{
				overlapCost = MapOverlap.GetFlyCost(x, z);
			}
			else
			{
				overlapCost = MapOverlap.GetMoveCost(x, z);
			}

			return overlapCost + costWithoutOverlap;
		}

		public static int GetCostWithoutOverlap(JobData.MoveTypes moveType, int x, int z)
		{
			byte index = SingletonClass<MapImage>.Instance.Cost.Get(x | (z << 5));
			return StructData<TerrainCostData>.Get(index).Costs[(int)moveType];
		}
	}
}
