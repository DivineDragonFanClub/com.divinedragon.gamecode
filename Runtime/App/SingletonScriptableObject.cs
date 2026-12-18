using UnityEngine;

namespace App
{
	public class SingletonScriptableObject<T> : ScriptableObject where T : SingletonScriptableObject<T>
	{
		private static T s_Instance;
		public static T Instance
		{
			get
			{
				return s_Instance;
			}
		}

		private void OnEnable()
		{
			if (s_Instance == null)
			{
				s_Instance = this as T;
			}
		}

		private void OnDisable()
		{
			if (s_Instance == this)
			{
				s_Instance = null;
			}
		}

		public SingletonScriptableObject()
		{
		}
	}
}
