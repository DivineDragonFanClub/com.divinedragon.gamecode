using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class MapImage : SingletonClass<MapImage>
	{
		private struct BackupTerrain
		{
		}

		public const int MaxWidthBit = 5;
		public const int MaxHeightBit = 5;
		public const int MaxWidth = 32;
		public const int MaxHeight = 32;
		public const int MaxSize = 1024;
		public const int MaxOuter = 128;
		private string m_Name;
		private MapImageUnit m_Unit;
		private MapImageTerrain m_Terrain;
		private MapImageCost m_Cost;
		private MapImageDanger m_Danger;
		private MapImageTalk m_Talk;
		private MapImageRange m_Range;
		private MapImageHistory m_History;
		private List<BackupTerrain> m_BackupTerrains;
		public int X1 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int Z1 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int X2 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int Z2 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int PlayAreaX1 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int PlayAreaZ1 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int PlayAreaX2 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }
		public int PlayAreaZ2 {[MethodImpl((MethodImplOptions)256)]
			get; private set; }

		public MapImageUnit Unit
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Unit;
			}
		}

		public MapImageTerrain Terrain
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Terrain;
			}
		}

		public MapImageCost Cost
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Cost;
			}
		}

		public MapImage()
		{
			m_Unit = new MapImageUnit();
			m_Terrain = new MapImageTerrain();
			m_Cost = new MapImageCost();
			m_Danger = new MapImageDanger();
			m_Talk = new MapImageTalk();
			m_Range = new MapImageRange();
			m_History = new MapImageHistory();
			m_BackupTerrains = new List<BackupTerrain>();
		}

		public Unit GetTargetUnit(int x, int z)
		{
			Unit unit = m_Unit.GetUnit(x, z);
			if (unit != null && unit.Force != null && unit.Force.ForceType < Force.Type.Absent && unit.GetStatus().Not(App.Unit.Status.HideRender) && (unit.ExtraHpStockCount + unit.PlainHpStockCount == 0 || unit.Hp != 0))
			{
				return unit;
			}

			return null;
		}
	}
}
