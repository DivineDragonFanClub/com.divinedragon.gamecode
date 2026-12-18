using System;
using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public class CharacterAssetT<T> : IDisposable where T : UnityEngine.Object
	{
		public AssetType AssetType { get; private set; }

		public static int TotalAllocCount;
		[SerializeField]
		private string name;
		protected string m_AddrPath { get; set; }

		private TResourceHandle<T> m_FileHandle;
		private T m_Object;
		private T m_InstancedObject;

		public string Name
		{
			get
			{
				return name;
			}

			set
			{
				Dispose();
				name = value;
			}
		}

		public string AddressablesPath
		{
			get
			{
				if (m_AddrPath.IsNull() && IsLoadable)
				{
					m_AddrPath = AssetName.MakeAddressablesPath(Name);
				}

				return m_AddrPath;
			}
		}

		public T Asset
		{
			get
			{
				if (m_Object == null && m_FileHandle != null)
				{
					m_Object = m_FileHandle.GetAsset();
				}

				return m_Object;
			}
		}

		public T Instanced
		{
			get
			{
				if (m_InstancedObject == null && (bool)Asset)
				{
					m_InstancedObject = UnityEngine.Object.Instantiate(Asset);
					if ((bool)m_InstancedObject)
					{
						m_InstancedObject.name = m_InstancedObject.name.Replace("(Clone)", "");
					}
				}

				return m_InstancedObject;
			}
		}

		public GameObject InstanceAsGo
		{
			get
			{
				return Instanced as GameObject;
			}
		}

		public bool IsLoadable
		{
			get
			{
				if (Name.IsNull())
				{
					return false;
				}

				if (AssetType != AssetType.BodyAnim && AssetType != AssetType.RideAnim)
				{
					return true;
				}

				return Name.StartsWith("AOC_");
			}
		}

		public static implicit operator bool (CharacterAssetT<T> a)
		{
			return a != null;
		}

		public T Instantiate(Transform parent)
		{
			if (m_InstancedObject == null && (bool)Asset)
			{
				m_InstancedObject = UnityEngine.Object.Instantiate(Asset, parent);
				if ((bool)m_InstancedObject)
				{
					m_InstancedObject.name = m_InstancedObject.name.Replace("(Clone)", "");
				}
			}

			return m_InstancedObject;
		}

		public bool IsReady()
		{
			return Asset != null;
		}

		public bool IsLoading()
		{
			if (IsLoadable)
			{
				return m_FileHandle != null && m_FileHandle.IsLoading();
			}

			return false;
		}

		public CharacterAssetT()
		{
		}

		public CharacterAssetT(AssetType assetType)
		{
			AssetType = assetType;
		}

		public void Dispose()
		{
			if ((bool)m_InstancedObject)
			{
				m_InstancedObject.Destroy();
				m_InstancedObject = null;
			}

			if (m_FileHandle != null)
			{
				m_FileHandle.Dispose();
				m_FileHandle = null;
				TotalAllocCount--;
			}

			m_AddrPath = null;
			m_Object = null;
		}

		public void LoadAsync([Optional] Action callback)
		{
			AddressablesPath.IsNull();
			if ((bool)Asset)
			{
				if (callback != null)
				{
					callback();
				}
			}
			else
			{
				m_FileHandle = new TResourceHandle<T>();
				m_FileHandle.LoadAsync(AddressablesPath, delegate
				{
					if (callback != null)
					{
						callback();
					}
				});
				TotalAllocCount++;
			}
		}

		public bool FileExists()
		{
			if (Name.IsNull())
			{
				return true;
			}

			if (!IsLoadable)
			{
				return true;
			}

			return ResourceManager.FileExists(AddressablesPath);
		}

		public void Replace(string name, T asset)
		{
			Name = name;
			m_Object = asset;
		}
	}
}
