using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class MapImageTerrain
	{
		public class MinimapInfo
		{
			public int X;
			public int Z;
			public TerrainData Terrain;
			public MinimapInfo()
			{
			}
		}

		private MapImageCoreByte m_Original;
		private MapImageCoreByte m_Base;
		private MapImageCoreByte m_Result;
		private List<MinimapInfo> m_MinimapInfos;
		private List<MinimapInfo> m_MinimapBuffer;

		public MapImageTerrain()
		{
			m_MinimapBuffer.Clear();
			if (m_MinimapBuffer.Capacity > 0)
			{
				int i = 0;
				do
				{
					m_MinimapBuffer.Add(new MinimapInfo());
					i++;
				}
				while (i < m_MinimapBuffer.Capacity);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public byte Get(int x, int z)
		{
			return m_Result.Get(x, z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public TerrainData GetData(int x, int z)
		{
			return StructData<TerrainData>.TryGet(m_Result.Get(x | z << 5));
		}

		public override int GetHashCode()
		{
			return m_Result.GetHashCode();
		}
	}
}
