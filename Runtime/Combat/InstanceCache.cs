using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal sealed class InstanceCache : MonoBehaviour
	{
		private static InstanceCache s_this;
		private const string FreeTreeName = "FreedEffects";
		private const string UsedTreeName = "AliveEffects";
		private Dictionary<GameObject, GameObject> usedDic;
		private Dictionary<GameObject, Stack<GameObject>> freeDic;
		private Transform usedNode;
		private Transform freeNode;
		public static InstanceCache Instance
		{
			get
			{
				return s_this;
			}
		}

		public Transform UsedEffectRoot
		{
			get
			{
				return usedNode;
			}
		}

		private void Awake()
		{
			s_this = this;
			usedDic = new Dictionary<GameObject, GameObject>(32);
			freeDic = new Dictionary<GameObject, Stack<GameObject>>(32);
			if (GameObject.Find("AliveEffects") == null)
			{
				usedNode = new GameObject("AliveEffects").transform;
				usedNode.SetParent(base.transform);
				usedNode.tag = "Combat";
			}

			if (GameObject.Find("FreedEffects") == null)
			{
				freeNode = new GameObject("FreedEffects").transform;
				freeNode.SetParent(base.transform);
				freeNode.tag = "Combat";
			}
		}

		private void OnDestroy()
		{
			Cleanup();
			if (usedDic != null)
			{
				usedDic.Clear();
				usedDic = null;
			}

			if (freeDic != null)
			{
				freeDic.Clear();
				freeDic = null;
			}

			if (usedNode)
			{
				Kaneko.Destroy(usedNode.gameObject);
				usedNode = null;
			}

			if (freeNode)
			{
				Kaneko.Destroy(freeNode.gameObject);
				freeNode = null;
			}

			s_this = null;
		}

		public void Cleanup()
		{
			if (freeDic != null)
			{
				foreach (KeyValuePair<GameObject, Stack<GameObject>> item in freeDic)
				{
					foreach (GameObject obj in item.Value)
					{
						if (obj)
						{
							Object.Destroy(obj);
						}
					}
				}

				freeDic.Clear();
			}

			if (usedDic != null)
			{
				foreach (KeyValuePair<GameObject, GameObject> item2 in usedDic)
				{
					GameObject key = item2.Key;
					if (key)
					{
						Object.Destroy(key);
					}
				}

				usedDic.Clear();
			}
		}

		public GameObject Create(GameObject prefab, [Optional] Transform parent)
		{
			GameObject gameObject;
			if (parent == null)
			{
				parent = usedNode.transform;
			}

			Stack<GameObject> value;
			if (!freeDic.TryGetValue(prefab, out value))
			{
				freeDic.Add(prefab, new Stack<GameObject>());
			}
			else if (value.Count > 0)
			{
				gameObject = value.Pop();
				gameObject.transform.SetParent(parent);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.SetActive(true);
				AkAmbient component = gameObject.GetComponent<AkAmbient>();
				if (component)
				{
					component.useOtherObject = true;
					component.HandleEvent(gameObject);
				}

				usedDic.Add(gameObject, prefab);
				return gameObject;
			}

			gameObject = Object.Instantiate(prefab, parent);
			usedDic.Add(gameObject, prefab);
			return gameObject;
		}

		public void Delete(GameObject go)
		{
			GameObject value;
			if (!usedDic.TryGetValue(go, out value))
			{
				Object.Destroy(go);
				return;
			}

			go.transform.SetParent(freeNode.transform);
			go.SetActive(false);
			usedDic.Remove(go);
			freeDic[value].Push(go);
		}

		private void ReplayAwakeSound(GameObject go)
		{
			AkAmbient component = go.GetComponent<AkAmbient>();
			if (component)
			{
				component.useOtherObject = true;
				component.HandleEvent(go);
			}
		}

		public InstanceCache()
		{
		}
	}
}
