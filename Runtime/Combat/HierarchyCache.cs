using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	public sealed class HierarchyCache
	{
		private Dictionary<string, Transform> dic;
		public Dictionary<string, Transform> Dic
		{
			get
			{
				return dic;
			}
		}

		public Transform this[string name]
		{
			get
			{
				Transform value = null;
				dic.TryGetValue(name, out value);
				return value;
			}
		}

		public HierarchyCache(Transform root)
		{
			dic = new Dictionary<string, Transform>(128);
			AddRange(root);
		}

		public void AddRange(Transform root)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				string key = transform.name;
				if (!dic.ContainsKey(key))
				{
					dic.Add(key, transform);
				}
			}
		}
	}
}
