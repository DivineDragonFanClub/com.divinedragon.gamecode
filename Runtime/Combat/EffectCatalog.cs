using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class EffectCatalog : SingletonMonoBehaviour<EffectCatalog>
	{
		[SerializeField]
		private GameObject[] EffectPrefab;
		private int[] m_HashTable;
		protected override void Awake()
		{
			base.Awake();
			Canvas component = GetComponent<Canvas>();
			if (component)
			{
				component.renderMode = RenderMode.ScreenSpaceOverlay;
			}

			m_HashTable = new int[EffectPrefab.Length];
			for (int i = 0; i < EffectPrefab.Length; i++)
			{
				m_HashTable[i] = EffectPrefab[i].name.GetHashCode();
			}
		}

		public static GameObject Create(string name, [Optional] Transform parent)
		{
			EffectCatalog instance = SingletonMonoBehaviour<EffectCatalog>.Instance;
			if (instance != null)
			{
				int hashCode = name.GetHashCode();
				for (int i = 0; i < instance.EffectPrefab.Length; i++)
				{
					GameObject gameObject = instance.EffectPrefab[i];
					if (gameObject != null && hashCode == instance.m_HashTable[i])
					{
						return EffectHandle.Create(gameObject, parent, false);
					}
				}
			}

			return null;
		}

		public static GameObject Create(string name, Vector3 pos)
		{
			GameObject gameObject = Create(name, null);
			if (gameObject)
			{
				gameObject.transform.position = pos;
			}

			return gameObject;
		}

		public static GameObject Create(string name, Vector3 pos, Vector3 dir)
		{
			GameObject gameObject = Create(name, null);
			if (gameObject)
			{
				gameObject.transform.SetPositionAndForward(pos, dir);
			}

			return gameObject;
		}

		public static GameObject Create(string name, TR tr)
		{
			GameObject gameObject = Create(name, null);
			if (gameObject)
			{
				gameObject.transform.SetTR(tr);
			}

			return gameObject;
		}

		public EffectCatalog()
		{
		}
	}
}
