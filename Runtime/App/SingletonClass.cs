using System.Runtime.CompilerServices;

namespace App
{
	public class SingletonClass<T>
		where T : SingletonClass<T>, new()
	{
		private static T s_Instance;
		private BindHolder m_Binder;

		public static T Instance
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return s_Instance;
			}
		}

		public static T CreateInstance()
		{
			if (s_Instance == null)
			{
				s_Instance = new T();
				s_Instance.OnCreate();
			}

			return s_Instance;
		}

		public static void Update()
		{
			if (Instance != null)
			{
				Instance.OnUpdate();
			}
		}

		public static void Bind()
		{
			if (Instance != null && Instance.m_Binder.Bind())
			{
				Instance.OnBind();
			}
		}

		public static bool IsBind()
		{
			if (Instance == null)
			{
				return false;
			}

			return Instance.m_Binder.IsBind();
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnBind()
		{
		}

		protected SingletonClass()
		{
			m_Binder = new BindHolder();
		}

		public static implicit operator bool (SingletonClass<T> exists)
		{
			return exists != null;
		}
	}
}
