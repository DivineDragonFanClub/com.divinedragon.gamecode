using System;
using System.Collections.Generic;
using App;
using UnityEngine;

namespace Combat
{
	public sealed class AdhocAssetLoader : SingletonMonoBehaviour<AdhocAssetLoader>
	{
		private class Asset : IDisposable
		{
			public int NameHash { get; private set; }
			public string AddressablePath { get; private set; }
			public GameObject Prefab { get; private set; }

			private TResourceHandle<GameObject> m_FileHandle;
			public bool Is(int hash)
			{
				return NameHash == hash;
			}

			public Asset(string name, int hash)
			{
				AddressablePath = name;
				NameHash = hash;
				Prefab = null;
				m_FileHandle = new TResourceHandle<GameObject>();
			}

			public void Load()
			{
				m_FileHandle.LoadAsync<GameObject>(AddressablePath);
			}

			public bool IsReady()
			{
				if (m_FileHandle != null && !m_FileHandle.IsLoading())
				{
					Prefab = m_FileHandle.GetAsset<GameObject>();
					return Prefab != null;
				}

				return false;
			}

			public void Dispose()
			{
				m_FileHandle.Dispose();
				m_FileHandle = null;
			}
		}

		private List<Asset> assets = new List<Asset>(32);
		public GameObject this[string path]
		{
			get
			{
				int hash = path.GetHashCode();
				for (int i = 0; i < assets.Count; i++)
				{
					if (assets[i].Is(hash))
					{
						return assets[i].Prefab;
					}
				}

				return null;
			}
		}

		private void OnDestroy()
		{
			foreach (Asset asset in assets)
			{
				asset.Dispose();
			}
		}

		public void Add(string name)
		{
			if (name.IsNull())
			{
				return;
			}

			int hash = name.GetHashCode();
			foreach (Asset asset in assets)
			{
				if (asset.Is(hash))
				{
					return;
				}
			}

			assets.Add(new Asset(name, hash));
		}

		public void Preload()
		{
			foreach (Asset asset in assets)
			{
				asset.Load();
			}
		}

		public bool IsReady()
		{
			for (int i = assets.Count - 1; i >= 0; i--)
			{
				if (!assets[i].IsReady())
				{
					return false;
				}
			}

			return true;
		}

		public AdhocAssetLoader()
		{
		}
	}
}
