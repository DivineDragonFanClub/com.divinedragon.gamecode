using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class SingletonProcInst<T> : ProcInst where T : SingletonProcInst<T>
	{
		private static T s_Instance;

		private bool m_IsLoaded;
		public static T Instance
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_Instance;
			}
		}

		protected virtual string GlobalAssetPath
		{
			get
			{
				return null;
			}
		}

		protected sealed override void OnSingletonCreate()
		{
			if (s_Instance != null)
			{
				return;
			}

			s_Instance = (T)this;
		}

		protected sealed override void OnSingletonDispose()
		{
			if ((object)s_Instance == this)
			{
				s_Instance = null;
			}

			ReleaseGlobalAsset();
		}

		protected void LoadGlobalAssetAsync<T>()
			where T : Object
		{
			if (GlobalAssetPath != null && !m_IsLoaded)
			{
				ResourceManager.LoadGlobalAsync<T>(GlobalAssetPath);
				m_IsLoaded = true;
			}
		}

		protected void LoadGlobalAssetAsync()
		{
			LoadGlobalAssetAsync<GameObject>();
		}

		protected bool IsLoadingGlobalAsset()
		{
			if (m_IsLoaded)
			{
				return ResourceManager.IsLoading(GlobalAssetPath);
			}

			return false;
		}

		protected void ReleaseGlobalAsset()
		{
			if (m_IsLoaded)
			{
				ResourceManager.ReleaseGlobal(GlobalAssetPath);
				m_IsLoaded = false;
			}
		}

		public static implicit operator bool (SingletonProcInst<T> exists)
		{
			return exists != null;
		}

		public SingletonProcInst()
		{
		}
	}
}
