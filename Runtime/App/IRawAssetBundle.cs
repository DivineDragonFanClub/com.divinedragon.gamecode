using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace App
{
	public abstract class IRawAssetBundle<T> : IDisposable where T : UnityEngine.Object
	{
		private AsyncOperationHandle<T> m_Handle;
		private T m_Asset;
		public T Asset
		{
			get
			{
				return m_Asset;
			}
		}

		public IRawAssetBundle(string path)
		{
			Load(path);
		}

		public void Dispose()
		{
			Unload();
		}

		protected virtual void OnLoad()
		{
		}

		protected virtual void OnUnload()
		{
		}

		protected bool Load(string path)
		{
			Unload();
			if (m_Asset == null)
			{
				m_Handle = Addressables.LoadAssetAsync<T>(path);
				if (m_Handle.IsValid())
				{
					m_Handle.WaitForCompletion();
					m_Asset = m_Handle.Result;
				}
			}

			bool result = m_Asset != null;
			if (result)
			{
				OnLoad();
			}

			return result;
		}

		protected void Unload()
		{
			if (m_Asset != null)
			{
				OnUnload();
				m_Asset = null;
			}

			if (m_Handle.IsValid())
			{
				Addressables.Release(m_Handle);
				m_Handle = default(AsyncOperationHandle<T>);
			}
		}
	}
}
