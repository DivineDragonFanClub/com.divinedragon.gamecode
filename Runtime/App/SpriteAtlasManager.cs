using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace App
{
	public class SpriteAtlasManager
	{
		private TResourceHandle<SpriteAtlas> m_Handle;
		private SpriteAtlas m_SpriteAtlas;
		private readonly Dictionary<string, Sprite> m_CacheTable = new Dictionary<string, Sprite>();

		public void Unload()
		{
			ClearCache();
			m_SpriteAtlas = null;
			if (m_Handle != null)
			{
				m_Handle.Release();
				m_Handle = null;
			}
		}

		public Sprite TryGet(string name)
		{
			if (m_SpriteAtlas == null)
			{
				return null;
			}

			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			Sprite value;
			if (!m_CacheTable.TryGetValue(name, out value))
			{
				return null;
			}

			return value;
		}

		public void ClearCache()
		{
			if (m_CacheTable.Count > 0)
			{
				foreach (Sprite sprite in m_CacheTable.Values)
				{
					if (sprite != null)
					{
						Object.Destroy(sprite);
					}
				}

				m_CacheTable.Clear();
			}
		}

		public SpriteAtlasManager()
		{
		}
	}
}
