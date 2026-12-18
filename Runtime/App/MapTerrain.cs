using System;
using System.Collections.Generic;
using UnityEngine;

namespace App
{
	[Serializable]
	public abstract class MapTerrain : ScriptableObject
	{
		[Serializable]
		public class LayerData
		{
			public byte X;
			public byte Y;
			public byte W;
			public byte H;
			public int Group;
			public string Attr;
			public LayerData()
			{
			}
		}

		[Serializable]
		public class OverlapData
		{
			public byte X;
			public byte Y;
			public string Attr;
			public OverlapData()
			{
			}
		}

		public const string Root = "GameData/Terrains/";
		[HideInInspector]
		[SerializeField]
		public int m_X;
		[SerializeField]
		[HideInInspector]
		public int m_Z;
		[HideInInspector]
		[SerializeField]
		public int m_Width;
		[SerializeField]
		[HideInInspector]
		public int m_Height;
		[SerializeField]
		public List<LayerData> m_Layers;
		[SerializeField]
		public List<OverlapData> m_Overlaps;
		[SerializeField]
		public string[] m_Terrains;

		public string GetTid(int x, int z)
		{
			return m_Terrains[x + z * 32];
		}

		public MapTerrain()
		{
			m_Width = 32;
			m_Height = 32;
			m_Layers = new List<LayerData>();
			m_Overlaps = new List<OverlapData>();
			m_Terrains = new string[1024];
			Clear("TID_無し");
		}

		public void Clear(string tid)
		{
			if (tid == null)
			{
				for (int z = 0; z < m_Height; z++)
				{
					for (int x = 0; x < m_Width; x++)
					{
						m_Terrains[z * 32 + x] = null;
					}
				}

				return;
			}

			for (int z = 0; z < m_Height; z++)
			{
				for (int x = 0; x < m_Width; x++)
				{
					m_Terrains[z * 32 + x] = tid;
				}
			}
		}
	}
}
