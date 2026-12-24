using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterLod
	{
		// Blob <PrivateImplementationDetails>.FF0FDA58 from global-metadata.dat (decomp printed { 0.5f, 0.25f, 0.125f, 0.0625f, 0.03f, 0.01f })
		private static float[] LOD_VALUES = new float[6] { 0.2f, 0.05f, 0.001f, 0.0005f, 0.0001f, 0f };
		private static int MAX_LOD = 3;
		private static void Activate(Transform[] objects)
		{
			for (int i = 0; i < MAX_LOD; i++)
			{
				string text = "LOD" + i.ToString();
				for (int j = 0; j < objects.Length; j++)
				{
					if (objects[j].name == text)
					{
						objects[j].gameObject.SetActive(true);
					}
				}
			}
		}

		private static string GetBaseName(string name)
		{
			for (int i = 0; i < MAX_LOD; i++)
			{
				string text = "_LOD" + i.ToString();
				if (name.EndsWith(text))
				{
					return name.Substring(0, name.Length - text.Length);
				}
			}

			return name;
		}

		private static Renderer[] GetRenderersByLod(string key, Renderer[] renderers)
		{
			Renderer[] array = new Renderer[MAX_LOD];
			for (int i = 0; i < renderers.Length; i++)
			{
				if (renderers[i].name == key || renderers[i].name == key + "_LOD0")
				{
					array[0] = renderers[i];
					break;
				}
			}

			for (int j = 1; j < MAX_LOD; j++)
			{
				string text = key + "_LOD" + j.ToString();
				for (int k = 0; k < renderers.Length; k++)
				{
					if (renderers[k].name.EndsWith(text))
					{
						array[j] = renderers[k];
						break;
					}
				}

				if (array[j] == null)
				{
					array[j] = array[0];
				}
			}

			return array;
		}

		private static LOD[] CreateLods(Renderer[] renderers)
		{
			System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Renderer>> dictionary = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Renderer>>();
			for (int i = 0; i < renderers.Length; i++)
			{
				string baseName = GetBaseName(renderers[i].name);
				if (!dictionary.ContainsKey(baseName))
				{
					dictionary[baseName] = new System.Collections.Generic.List<Renderer>();
				}

				dictionary[baseName].Add(renderers[i]);
			}

			System.Collections.Generic.List<Renderer>[] array = new System.Collections.Generic.List<Renderer>[MAX_LOD];
			for (int j = 0; j < MAX_LOD; j++)
			{
				array[j] = new System.Collections.Generic.List<Renderer>();
			}

			System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Renderer>>.Enumerator enumerator = dictionary.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Renderer[] renderersByLod = GetRenderersByLod(enumerator.Current.Key, enumerator.Current.Value.ToArray());
				for (int k = 0; k < MAX_LOD; k++)
				{
					if (renderersByLod[k] != null)
					{
						array[k].Add(renderersByLod[k]);
					}
				}
			}

			enumerator.Dispose();
			LOD[] array2 = new LOD[6];
			array2[0] = new LOD(LOD_VALUES[0], array[0].ToArray());
			array2[1] = new LOD(LOD_VALUES[1], array[2].ToArray());
			array2[2] = new LOD(LOD_VALUES[2], null);
			array2[3] = new LOD(LOD_VALUES[3], null);
			array2[4] = new LOD(LOD_VALUES[4], array[1].ToArray());
			array2[5] = new LOD(LOD_VALUES[5], array[0].ToArray());
			return array2;
		}

		public static bool Setup(CharacterAsset asset)
		{
			GameObject instanceAsGo = asset.InstanceAsGo;
#if UNITY_EDITOR || !UNITY_SWITCH
			// Viewer: an asset that is not extracted has no instance; the game always has every bundle.
			if (instanceAsGo == null)
			{
				UnityEngine.Debug.LogWarning("[CharacterViewer] " + asset.Name + " did not load (not extracted?), skipping it.");
				return false;
			}
#endif

			Renderer[] componentsInChildren = instanceAsGo.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name.Contains("_LOD"))
				{
					LODGroup lODGroup = instanceAsGo.AddComponent<LODGroup>();
					if (!(lODGroup != null))
					{
						return false;
					}

					Transform[] componentsInChildren2 = instanceAsGo.GetComponentsInChildren<Transform>(true);
					Activate(componentsInChildren2);
					LOD[] lods = CreateLods(componentsInChildren);
					lODGroup.SetLODs(lods);
					lODGroup.RecalculateBounds();
					return true;
				}
			}

			return false;
		}

		public CharacterLod()
		{
		}
	}
}
