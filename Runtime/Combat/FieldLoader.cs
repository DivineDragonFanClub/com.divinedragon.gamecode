using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal class FieldLoader : MonoBehaviour
	{
		public bool IsLoading { get; set; }

		private ResourceHandle m_MapHandle;
		public static List<string> GetSceneNames()
		{
			List<string> list = new List<string>();
			foreach (ChapterData chapter in StructData<ChapterData>.GetList())
			{
				string item = string.Format("Assets/Share/Scenes/Map/{0}/{0}.unity", chapter.Field);
				if (!item.ToLower().Contains("test") && !list.Contains(item))
				{
					list.Add(item);
				}
			}

			list.Sort((string a, string b) => System.IO.Path.GetFileNameWithoutExtension(a).CompareTo(System.IO.Path.GetFileNameWithoutExtension(b)));
			return list;
		}

		public void LoadScene(string mapName, [Optional] Action callback)
		{
			IsLoading = true;
			m_MapHandle = new ResourceHandle();
			m_MapHandle.LoadSceneAsync(mapName, UnityEngine.SceneManagement.LoadSceneMode.Additive);
			Observable.FromMicroCoroutine(LoadMapImpl).Subscribe(delegate (UniRx.Unit _)
			{
				if (callback != null)
				{
					callback();
				}

				IsLoading = false;
			});
		}

		public void UnloadScene()
		{
			m_MapHandle.UnloadSceneAsync();
		}

		private static string FieldNameToPath(string fieldName)
		{
			return string.Format("Assets/Share/Scenes/Map/{0}/{0}.unity", fieldName);
		}

		public static IEnumerator LoadMapImpl()
		{
			for (int i = UnityEngine.SceneManagement.SceneManager.sceneCount - 1; i >= 0; i--)
			{
				while (i < UnityEngine.SceneManagement.SceneManager.sceneCount && !UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isLoaded)
				{
					yield return null;
				}
			}

			while (SingletonMonoBehaviour<MapSetting>.Instance == null)
			{
				yield return null;
			}
		}

		public FieldLoader()
		{
		}
	}
}
