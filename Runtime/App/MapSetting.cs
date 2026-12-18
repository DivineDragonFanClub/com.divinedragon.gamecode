using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace App
{
	[Serializable]
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public abstract class MapSetting : SingletonMonoBehaviour<MapSetting>
	{
		[SerializeField]
		private MapTerrain m_MapTerrain;
		private List<MapObject> m_ObjectList = new List<MapObject>();
		private Dictionary<string, MapObject> m_ObjectDictionary = new Dictionary<string, MapObject>();
		private static MapBackupList s_BackupList = new MapBackupList();
		private MapTerrain m_MapDevelop;
		public static MapTerrain MapTerrain
		{
			get
			{
				if (SingletonMonoBehaviour<MapSetting>.Instance != null)
				{
					return SingletonMonoBehaviour<MapSetting>.Instance.m_MapTerrain;
				}

				return null;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		private void Start()
		{
			CustomRP.Settings.SetCustomEV(CustomRP.Settings.CustomEVType.Map, 0f);
			UpdateLODGroup();
			int count = GameParam.GetInt("ヒープ確保数");
			int size = GameParam.GetInt("ヒープ確保サイズ");
			if (count * size > 0)
			{
				object[] heap = new object[count];
				for (int i = 0; i < count; i++)
				{
					heap[i] = new byte[size << 10];
				}
			}

			CommitMapObject();
		}

		private void Update()
		{
		}

		private void Inactive()
		{
			GameObject[] rootGameObjects = gameObject.scene.GetRootGameObjects();
			foreach (GameObject root in rootGameObjects)
			{
				string name = root.name;
				if (name != null && (name == "CameraSet" || name == "LightSet" || name == "PostProcessSet"))
				{
					root.SetActive(false);
				}
			}
		}

		private void ChangedActiveScene(Scene current, Scene next)
		{
			if (!(gameObject.scene == next))
			{
				Inactive();
				return;
			}

			GameObject[] rootGameObjects = gameObject.scene.GetRootGameObjects();
			foreach (GameObject root in rootGameObjects)
			{
				string name = root.name;
				if (name != null)
				{
					if (name == "LightSet" || name == "PostProcessSet")
					{
						root.SetActive(true);
					}
					else if (name == "CameraSet")
					{
						root.SetActive(!root.scene.name.StartsWith("EmblemZone"));
					}
				}
			}

			if (SingletonMonoBehaviour<MapProjection>.Instance != null)
			{
				SingletonMonoBehaviour<MapProjection>.Instance.Commit();
			}
		}

		private void OnEnable()
		{
			SceneManager.activeSceneChanged += ChangedActiveScene;
		}

		private void OnDisable()
		{
			SceneManager.activeSceneChanged -= ChangedActiveScene;
		}

		private void CommitMapObject()
		{
			m_ObjectList.Clear();
			m_ObjectDictionary.Clear();
			MapObject[] componentsInChildren = GetComponentsInChildren<MapObject>();
			foreach (MapObject mapObject in componentsInChildren)
			{
				string key = mapObject.CalcSerializeKey();
				if (!string.IsNullOrEmpty(key) && !m_ObjectDictionary.ContainsKey(key))
				{
					m_ObjectList.Add(mapObject);
					m_ObjectDictionary.Add(key, mapObject);
				}
			}
		}

		public void UpdateLODGroup()
		{
			GameUserData instance = SingletonClass<GameUserData>.Instance;
			GameUserData.Sequences? sequence = null;
			if (instance != null)
			{
				sequence = new GameUserData.Sequences? (instance.Sequence);
			}

			LODGroup[] componentsInChildren = GetComponentsInChildren<LODGroup>();
			foreach (LODGroup lodGroup in componentsInChildren)
			{
				bool crossFade = ((int)sequence.GetValueOrDefault() & -2) == (int)GameUserData.Sequences.Hub && sequence.HasValue;
				lodGroup.fadeMode = crossFade ? LODFadeMode.CrossFade : LODFadeMode.None;
				lodGroup.animateCrossFading = crossFade;
				LOD[] lods = lodGroup.GetLODs();
				if (lods != null)
				{
					int? length = new int? (lods.Length);
					for (int i = 0; length.HasValue && i < length.GetValueOrDefault(); i++)
					{
						lods[i].fadeTransitionWidth = 0.1f;
						length = new int? (lods.Length);
					}
				}

				lodGroup.SetLODs(lods);
			}
		}

		protected MapSetting()
		{
		}
	}
}
