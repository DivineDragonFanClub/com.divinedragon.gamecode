using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public abstract class PublicObject : SingletonMonoBehaviour<PublicObject>
	{
		[Serializable]
		public class Group
		{
			public string m_Name;
			public UnityEngine.Object[] m_Objects;
			public Group()
			{
			}
		}

		public delegate void Func<T>(string group, T obj)
			where T : UnityEngine.Object;
		private const string AssetName = "PublicObject";
		private const string AssetPath = "Assets/Share/Addressables/PublicObject.prefab";
		public Group[] m_Groups;
		private static Dictionary<string, UnityEngine.Object> s_Dictionary;

		private void ForEachImpl<T>(Func<T> func)
			where T : UnityEngine.Object
		{
			foreach (Group group in m_Groups)
			{
				foreach (UnityEngine.Object obj in group.m_Objects)
				{
					if (obj != null)
					{
						T casted = obj as T;
						if (casted != null)
						{
							func(group.m_Name, casted);
						}
					}
				}
			}
		}

		private void TryCreateDictionary()
		{
			if (s_Dictionary != null)
			{
				return;
			}

			s_Dictionary = new Dictionary<string, UnityEngine.Object>();
			ForEachImpl<UnityEngine.Object>((group, obj) =>
			{
				s_Dictionary.Add(obj.name, obj);
				s_Dictionary.Add(group + "_" + obj.name, obj);
			});
		}

		private T GetAssetImpl<T>(string name)
			where T : UnityEngine.Object
		{
			TryCreateDictionary();
			if (s_Dictionary != null && s_Dictionary.TryGetValue(name, out UnityEngine.Object obj))
			{
				T asset = obj as T;
				if (asset != null)
				{
					return asset;
				}
			}

			return null;
		}

		public static T GetAsset<T>(string name)
			where T : UnityEngine.Object
		{
			if (SingletonMonoBehaviour<PublicObject>.Instance != null)
			{
				return SingletonMonoBehaviour<PublicObject>.Instance.GetAssetImpl<T>(name);
			}

			return null;
		}

		public static T Instantiate<T>(string name, [Optional] Transform parent)
			where T : UnityEngine.Object
		{
			T original = GetAsset<T>(name);
			if (original == null)
			{
				return null;
			}

			if (parent != null)
			{
				return UnityEngine.Object.Instantiate(original, parent);
			}

			return UnityEngine.Object.Instantiate(original);
		}

		public static T Instantiate<T>(string name, GameObject parent)
			where T : UnityEngine.Object
		{
			return Instantiate<T>(name, parent ? parent.transform : null);
		}

		public static GameObject Instantiate(string name, [Optional] Transform parent)
		{
			return Instantiate<GameObject>(name, parent);
		}

		public static GameObject Instantiate(string name, GameObject parent)
		{
			return Instantiate<GameObject>(name, parent);
		}

		protected PublicObject()
		{
		}
	}
}
