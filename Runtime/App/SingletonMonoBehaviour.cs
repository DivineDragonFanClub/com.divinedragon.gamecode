using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		private static T s_Instance;
		private BindHolder m_Binder = new BindHolder();
		public static T Instance
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_Instance;
			}
		}

		protected virtual void Awake()
		{
			if (s_Instance == null)
			{
				s_Instance = this as T;
			}
		}

		public static GameObject Find(string name)
		{
			if (s_Instance != null)
			{
				Transform transform = s_Instance.transform.Find(name);
				if (transform != null)
				{
					return transform.gameObject;
				}
			}

			return null;
		}

		public static void Bind()
		{
			if (Instance != null)
			{
				Instance.m_Binder.Bind();
			}
		}

		public static void Unbind()
		{
			if (Instance != null)
			{
				Instance.m_Binder.Unbind();
			}
		}

		public static bool IsBind()
		{
			if (Instance != null)
			{
				return Instance.m_Binder.IsBind();
			}

			return false;
		}

		public static implicit operator bool (SingletonMonoBehaviour<T> exists)
		{
			return exists != null;
		}

		public SingletonMonoBehaviour()
		{
		}
	}
}
