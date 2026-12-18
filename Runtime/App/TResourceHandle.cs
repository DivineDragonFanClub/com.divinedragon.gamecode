using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class TResourceHandle<T> : ResourceHandle where T : UnityEngine.Object
	{
		public TResourceHandle()
		{
		}

		public T GetAsset()
		{
			return GetAsset<T>();
		}

		public void LoadAsync(string path, [Optional] Action<T> completed)
		{
			LoadAsync<T>(path, completed);
		}

		public T Instantiate(GameObject parent, [Optional] string name)
		{
			if (parent != null)
			{
				return Instantiate(parent.transform, name);
			}

			return Instantiate<T>((Transform)null);
		}

		public T Instantiate([Optional] Transform parent, [Optional] string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				parent = Ut.FindChildTransform(parent, name);
			}

			return Instantiate<T>(parent);
		}
	}
}
