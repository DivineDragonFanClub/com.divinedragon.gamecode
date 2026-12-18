using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using TMPro;
using UnityEngine;

namespace App
{
	public class Ut
	{
		private static uint FNV_OFFSET_BASIS_32 = 2166136261u;
		private static uint FNV_PRIME_32 = 16777619u;
		private static readonly string[] s_ValueToString = new string[256]
		{
			"0",
			"1",
			"2",
			"3",
			"4",
			"5",
			"6",
			"7",
			"8",
			"9",
			"10",
			"11",
			"12",
			"13",
			"14",
			"15",
			"16",
			"17",
			"18",
			"19",
			"20",
			"21",
			"22",
			"23",
			"24",
			"25",
			"26",
			"27",
			"28",
			"29",
			"30",
			"31",
			"32",
			"33",
			"34",
			"35",
			"36",
			"37",
			"38",
			"39",
			"40",
			"41",
			"42",
			"43",
			"44",
			"45",
			"46",
			"47",
			"48",
			"49",
			"50",
			"51",
			"52",
			"53",
			"54",
			"55",
			"56",
			"57",
			"58",
			"59",
			"60",
			"61",
			"62",
			"63",
			"64",
			"65",
			"66",
			"67",
			"68",
			"69",
			"70",
			"71",
			"72",
			"73",
			"74",
			"75",
			"76",
			"77",
			"78",
			"79",
			"80",
			"81",
			"82",
			"83",
			"84",
			"85",
			"86",
			"87",
			"88",
			"89",
			"90",
			"91",
			"92",
			"93",
			"94",
			"95",
			"96",
			"97",
			"98",
			"99",
			"100",
			"101",
			"102",
			"103",
			"104",
			"105",
			"106",
			"107",
			"108",
			"109",
			"110",
			"111",
			"112",
			"113",
			"114",
			"115",
			"116",
			"117",
			"118",
			"119",
			"120",
			"121",
			"122",
			"123",
			"124",
			"125",
			"126",
			"127",
			"128",
			"129",
			"130",
			"131",
			"132",
			"133",
			"134",
			"135",
			"136",
			"137",
			"138",
			"139",
			"140",
			"141",
			"142",
			"143",
			"144",
			"145",
			"146",
			"147",
			"148",
			"149",
			"150",
			"151",
			"152",
			"153",
			"154",
			"155",
			"156",
			"157",
			"158",
			"159",
			"160",
			"161",
			"162",
			"163",
			"164",
			"165",
			"166",
			"167",
			"168",
			"169",
			"170",
			"171",
			"172",
			"173",
			"174",
			"175",
			"176",
			"177",
			"178",
			"179",
			"180",
			"181",
			"182",
			"183",
			"184",
			"185",
			"186",
			"187",
			"188",
			"189",
			"190",
			"191",
			"192",
			"193",
			"194",
			"195",
			"196",
			"197",
			"198",
			"199",
			"200",
			"201",
			"202",
			"203",
			"204",
			"205",
			"206",
			"207",
			"208",
			"209",
			"210",
			"211",
			"212",
			"213",
			"214",
			"215",
			"216",
			"217",
			"218",
			"219",
			"220",
			"221",
			"222",
			"223",
			"224",
			"225",
			"226",
			"227",
			"228",
			"229",
			"230",
			"231",
			"232",
			"233",
			"234",
			"235",
			"236",
			"237",
			"238",
			"239",
			"240",
			"241",
			"242",
			"243",
			"244",
			"245",
			"246",
			"247",
			"248",
			"249",
			"250",
			"251",
			"252",
			"253",
			"254",
			"255"
		};

		public static float RoundDeg(float deg)
		{
			if (deg < 0f)
			{
				float f = -deg % 360f;
				return 360f - f;
			}

			return deg % 360f;
		}

		public static float MSecToFrame(float msec)
		{
			return msec * 60f / 1000f;
		}

		public static GameObject FindRootObject(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
				if (activeScene.IsValid())
				{
					GameObject[] rootGameObjects = activeScene.GetRootGameObjects();
					if (rootGameObjects.Length > 0)
					{
						for (int i = 0; i < rootGameObjects.Length; i++)
						{
							if (rootGameObjects[i].name == name)
							{
								return rootGameObjects[i].gameObject;
							}
						}
					}
				}
			}

			return null;
		}

		public static GameObject TryCreateRootObject(string name)
		{
			GameObject gameObject = FindRootObject(name);
			if (!(gameObject != null))
			{
				gameObject = new GameObject(name);
			}

			return gameObject;
		}

		public static void DestroyGameObject(GameObject gameObject)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public static void DestroyGameObject<T>(ref T component)
			where T : Component
		{
			if (component != null && component.gameObject != null)
			{
				component.gameObject.SetActive(false);
				UnityEngine.Object.Destroy(component.gameObject);
				component = null;
			}
		}

		public static void DestroyChildObject(GameObject gameObject)
		{
			if (gameObject != null)
			{
				int childCount = gameObject.transform.childCount;
				if (0 < childCount)
				{
					int index = 0;
					do
					{
						GameObject child = gameObject.transform.GetChild(index).gameObject;
						if (child != null)
						{
							child.SetActive(false);
							UnityEngine.Object.Destroy(child);
						}

						index++;
						childCount = gameObject.transform.childCount;
					}
					while (index < childCount);
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool SetLayerRecursively(Transform transform, int layer)
		{
			bool changed = transform.gameObject.layer != layer;
			if (changed)
			{
				transform.gameObject.layer = layer;
			}

			int childCount = transform.childCount;
			if (0 < childCount)
			{
				int index = 0;
				do
				{
					changed |= SetLayerRecursively(transform.GetChild(index), layer);
					index = index + 1;
					childCount = transform.childCount;
				}
				while (index < childCount);
			}

			return changed;
		}

		public static bool SetLayerRecursively(GameObject gameObject, string name)
		{
			int layer = LayerMask.NameToLayer(name);
			if (layer < 0)
			{
				return false;
			}

			return SetLayerRecursively(gameObject.transform, layer);
		}

		public static GameObject FindChildGameObject(GameObject gameObject, string childName)
		{
			if (gameObject != null)
			{
				Transform transform = Ut.FindChildTransform(gameObject.transform, childName);
				if (transform != null)
				{
					return transform.gameObject;
				}
			}

			return null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Transform FindChildTransform(Transform parent, string childName)
		{
			Transform result = null;
			if (parent != null)
			{
				result = parent.Find(childName);
				if (!(result != null))
				{
					for (int index = 0; index < parent.childCount; index++)
					{
						result = FindChildTransform(parent.GetChild(index), childName);
						if (result != null)
						{
							return result;
						}
					}

					result = null;
				}
			}

			return result;
		}

		public static T FindChildComponent<T>(GameObject gameObject, string childName)
			where T : Component
		{
			GameObject child = Ut.FindChildGameObject(gameObject, childName);
			if (child != null)
			{
				return child.TryGetComponent<T>();
			}

			return null;
		}

		public static T[] FindChildComponents<T>(GameObject gameObject)
			where T : Component
		{
			return gameObject?.GetComponentsInChildren<T>();
		}

		public static string GetStreamingAssetsPath()
		{
			string streamingAssetsPath = Application.streamingAssetsPath;
			if (streamingAssetsPath.StartsWith("rom:/"))
			{
				return "/" + streamingAssetsPath;
			}

			return streamingAssetsPath;
		}

		public static Material[] GetInstanceMaterials(Renderer render)
		{
			if (render != null)
			{
				return render.materials;
			}

			return null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Hash_FNV_1(byte[] bytes, int length)
		{
			uint hash = FNV_OFFSET_BASIS_32;
			for (int i = 0; i < length; i++)
			{
				hash = FNV_PRIME_32 * hash ^ (uint)bytes[i];
			}

			return (int)hash;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Hash_FNV_1(string name)
		{
			uint hash = 0;
			if (!string.IsNullOrEmpty(name))
			{
				hash = FNV_OFFSET_BASIS_32;
				for (int index = 0; index < name.Length; index++)
				{
					hash = FNV_PRIME_32 * hash ^ name[index];
				}
			}

			return (int)hash;
		}

		public static void SetOneShotParticle(GameObject go)
		{
			if (go)
			{
				ParticleSystem[] particleSystems = go.GetComponentsInChildren<ParticleSystem>();
				if (0 < particleSystems.Length)
				{
					for (int index = 0; index < particleSystems.Length; index++)
					{
						ParticleSystem.MainModule main = particleSystems[index].main;
						if (main.stopAction != ParticleSystemStopAction.Destroy)
						{
							main.stopAction = ParticleSystemStopAction.Destroy;
						}

						if (main.cullingMode != ParticleSystemCullingMode.AlwaysSimulate)
						{
							main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
						}
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static string ValueToString(int value)
		{
			if (value >= 0 && value < s_ValueToString.Length)
			{
				return s_ValueToString[value];
			}

			return string.Format("{0}", value);
		}

		public Ut()
		{
		}
	}
}
