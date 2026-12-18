using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace App
{
	public class ResourceHandle : IDisposable
	{
		private string m_Path;
		private AsyncOperationHandle m_Handle;

		public ResourceHandle()
		{
			m_Path = null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsLoading()
		{
			return !m_Handle.IsDone;
		}

		public void Dispose()
		{
			Release();
		}

		public void LoadAsync<T>(string path, [Optional] Action<T> completed)
			where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			Release();
			m_Path = path;
			m_Handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<T>(m_Path);
			ResourceManager.Add(m_Path, m_Handle);
			m_Handle.Completed += handle =>
			{
				if (completed != null)
				{
					completed((T)handle.Result);
				}
			};
		}

		public void LoadSceneAsync(string path, LoadSceneMode mode = LoadSceneMode.Single)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			Release();
			m_Path = path;
			m_Handle = UnityEngine.AddressableAssets.Addressables.LoadSceneAsync(m_Path, mode, true, 100);
			ResourceManager.Add(m_Path, m_Handle);
		}

		public void UnloadSceneAsync()
		{
			if (m_Path != null && m_Handle.IsValid())
			{
				m_Handle = UnityEngine.AddressableAssets.Addressables.UnloadSceneAsync(m_Handle, true);
			}
		}

		public void Release()
		{
			if (m_Path != null)
			{
				if (m_Handle.IsValid())
				{
					ResourceManager.Release(m_Handle);
					m_Handle = default(AsyncOperationHandle);
				}

				ResourceManager.Remove(m_Path);
				m_Path = null;
			}
		}

		public T GetAsset<T>()
			where T : UnityEngine.Object
		{
			if (m_Handle.IsValid())
			{
				return m_Handle.Result as T;
			}

			return null;
		}

		public T Instantiate<T>([Optional] Transform parent)
			where T : UnityEngine.Object
		{
			T asset = GetAsset<T>();
			if (asset != null)
			{
				if (parent != null)
				{
					return UnityEngine.Object.Instantiate(asset, parent);
				}

				return UnityEngine.Object.Instantiate(asset);
			}

			return null;
		}
	}
}
