using System;
using System.Collections.Generic;
using App;
using UnityEngine;

namespace Chara
{
	[Serializable]
	public class CharacterViewerSettings : ScriptableObject
	{
		public string PresetName;
		public int AocType;
		public string[] Animset;
		public string WeaponName;
		public string DressName;
		public string[] AccessoryNames;
		public Color[] Colors;
		public float[] Scales;
		public int LightDegree;
		public float AnimSpeed;
		public Vector3 FreeCameraPos;
		public Vector3 FreeCameraRot;
		public int CameraType;
		public int EyeTarget;
		public string Comment { get; set; }
		public bool NeedRefresh { get; set; }
		public bool HeavyEdit { get; set; }

		public static readonly string[] ColorNameList = new string[6]
		{
			"髪色",
			"肌色",
			"Mask 100",
			"Mask 075",
			"Mask 050",
			"Mask 025"
		};
		public static readonly string[] ScaleNameList = new string[14]
		{
			"全身",
			"頭",
			"首",
			"上半身",
			"肩幅",
			"腕",
			"手首",
			"足",
			"足首",
			"腕の太さ",
			"足の太さ",
			"胸囲",
			"胸板",
			"腹の脂肪"
		};
		public static readonly string[] LookTargetList = new string[6]
		{
			"カメラ",
			"正面",
			"カメラ右",
			"カメラ左",
			"カメラ上",
			"カメラ下"
		};
		public static readonly string[] CameraTypeList = new string[4]
		{
			"兵種紹介",
			"乗り物",
			"自撮り+全身",
			"固定カメラ"
		};
		private static string[] s_AnimsetList { get; set; }
		private static string[] s_ColorPresetKeys { get; set; }
		private static Dictionary<string, Color[]> s_ColorPresets { get; set; }
		private static Dictionary<string, string> s_DressDict { get; set; }
		private static string[] s_WeaponList { get; set; }
		private static string[] s_AccessoryList { get; set; }

		public static string[] AnimsetList
		{
			get
			{
				if (s_AnimsetList == null)
				{
					CreateAnimsetList();
				}

				return s_AnimsetList;
			}
		}

		public static string[] ColorPresetKeys
		{
			get
			{
				if (s_ColorPresetKeys == null)
				{
					CreateColorPreset();
				}

				return s_ColorPresetKeys;
			}
		}

		public static Dictionary<string, Color[]> ColorPresets
		{
			get
			{
				if (s_ColorPresets == null)
				{
					CreateColorPreset();
				}

				return s_ColorPresets;
			}
		}

		public static Dictionary<string, string> DressDict
		{
			get
			{
				if (s_DressDict == null)
				{
					CreateDressDict();
				}

				return s_DressDict;
			}
		}

		public static string[] WeaponList
		{
			get
			{
				if (s_WeaponList == null)
				{
					CreateWeaponList();
				}

				return s_WeaponList;
			}
		}

		public static string[] AccessoryList
		{
			get
			{
				if (s_AccessoryList == null)
				{
					CreateAccessoryList();
				}

				return s_AccessoryList;
			}
		}

		public void Initialize()
		{
			PresetName = "個人_リュール女";
			LoadPreset();
			LightDegree = 250;
			AnimSpeed = 1f;
			FreeCameraPos = UnityEngine.Vector3.zero;
			FreeCameraRot = UnityEngine.Vector3.zero;
			EyeTarget = 0;
		}

		public int GetHash()
		{
			int num = PresetName.GetHashCode();
			num += AocType.GetHashCode();
			foreach (string item in Animset)
			{
				num += item.GetHashCode();
			}

			num += WeaponName.GetHashCode();
			num += DressName.GetHashCode();
			foreach (string accessoryName in AccessoryNames)
			{
				num += accessoryName.GetHashCode();
			}

			for (int i = 0; i < Colors.Length; i++)
			{
				UnityEngine.Color color = Colors[i];
				num += color.GetHashCode();
			}

			foreach (float scale in Scales)
			{
				num += scale.GetHashCode();
			}

			num += LightDegree.GetHashCode();
			num += AnimSpeed.GetHashCode();
			num += FreeCameraPos.GetHashCode();
			num += FreeCameraRot.GetHashCode();
			num += EyeTarget.GetHashCode();
			return num;
		}

		public int GetHeavyHash()
		{
			int num = PresetName.GetHashCode();
			num += AocType.GetHashCode();
			foreach (string anim in Animset)
			{
				num += anim.GetHashCode();
			}

			num += WeaponName.GetHashCode();
			num += DressName.GetHashCode();
			foreach (string accessoryName in AccessoryNames)
			{
				num += accessoryName.GetHashCode();
			}

			return num;
		}

		public void Validate()
		{
			if (App.StructData<App.AssetTable>.TryGet(PresetName) == null)
			{
				PresetName = "個人/リュール女";
				LoadPreset();
			}

			if (Animset != null && AccessoryNames != null && Colors != null && Scales != null)
			{
				return;
			}

			LoadPreset();
		}

		public void LoadPreset()
		{
			App.AssetTable assetTable = App.StructData<App.AssetTable>.TryGet(PresetName);
#if UNITY_EDITOR || !UNITY_SWITCH
			// Viewer: Initialize's dev default "個人_リュール女" is not a preset in the shipped table; Validate then
			// falls back to "個人/リュール女" and loads that.
			if (assetTable == null)
			{
				return;
			}

			string[] split = (assetTable.BodyAnim ?? string.Empty).Split(',');
#else
			string[] split = assetTable.BodyAnim.Split(',');
#endif
			Animset = new string[4];
			Animset[0] = split.Length > 0 ? GetIndexBodyAnimName(split[0]) : string.Empty;
			Animset[1] = split.Length > 1 ? GetIndexBodyAnimName(split[1]) : string.Empty;
			Animset[2] = split.Length > 2 ? GetIndexBodyAnimName(split[2]) : string.Empty;
			Animset[3] = split.Length > 3 ? GetIndexBodyAnimName(split[3]) : string.Empty;
			WeaponName = string.Empty;
			DressName = string.Empty;
			AccessoryNames = new string[8];
			AccessoryNames[0] = assetTable.Accessories.Count >= 1 ? GetIndexAccessoryName(assetTable.Accessories[0]) : string.Empty;
			AccessoryNames[1] = assetTable.Accessories.Count >= 2 ? GetIndexAccessoryName(assetTable.Accessories[1]) : string.Empty;
			AccessoryNames[2] = assetTable.Accessories.Count >= 3 ? GetIndexAccessoryName(assetTable.Accessories[2]) : string.Empty;
			AccessoryNames[3] = assetTable.Accessories.Count >= 4 ? GetIndexAccessoryName(assetTable.Accessories[3]) : string.Empty;
			AccessoryNames[4] = assetTable.Accessories.Count >= 5 ? GetIndexAccessoryName(assetTable.Accessories[4]) : string.Empty;
			AccessoryNames[5] = assetTable.Accessories.Count >= 6 ? GetIndexAccessoryName(assetTable.Accessories[5]) : string.Empty;
			AccessoryNames[6] = assetTable.Accessories.Count >= 7 ? GetIndexAccessoryName(assetTable.Accessories[6]) : string.Empty;
			AccessoryNames[7] = assetTable.Accessories.Count >= 8 ? GetIndexAccessoryName(assetTable.Accessories[7]) : string.Empty;
			Colors = new Color[6];
			Colors[0] = assetTable.SkinColor;
			Colors[1] = assetTable.HairColor;
			Colors[2] = assetTable.MaskColor100;
			Colors[3] = assetTable.MaskColor075;
			Colors[4] = assetTable.MaskColor050;
			Colors[5] = assetTable.MaskColor025;
			Scales = new float[14];
			Scales[0] = assetTable.ScaleAll;
			Scales[1] = assetTable.ScaleHead;
			Scales[2] = assetTable.ScaleNeck;
			Scales[3] = assetTable.ScaleTorso;
			Scales[4] = assetTable.ScaleShoulders;
			Scales[5] = assetTable.ScaleArms;
			Scales[6] = assetTable.ScaleHands;
			Scales[7] = assetTable.ScaleLegs;
			Scales[8] = assetTable.ScaleFeet;
			Scales[9] = assetTable.VolumeArms;
			Scales[10] = assetTable.VolumeLegs;
			Scales[11] = assetTable.VolumeBust;
			Scales[12] = assetTable.VolumeTorso;
			Scales[13] = assetTable.VolumeAbdomen;
			for (int i = 0; i < Scales.Length; i++)
			{
				if (Scales[i] == 0f)
				{
					Scales[i] = 1f;
				}
			}

			Comment = assetTable.Comment;
		}

		private static void CreateAnimsetList()
		{
			HashSet<string> animsets = new HashSet<string>();
			foreach (string presetName in App.AssetTable.PresetNames)
			{
				App.AssetTable table = App.StructData<App.AssetTable>.TryGet(presetName);
				if (table != null && table.BodyAnim != null)
				{
					if (table.BodyAnim.Contains(","))
					{
						foreach (string anim in table.BodyAnim.Split(','))
						{
							string key = anim.Length < 7 ? string.Empty : anim.Substring(7, 3) + "/" + anim;
							animsets.Add(key);
						}
					}
					else
					{
						string key = table.BodyAnim.Length < 7 ? string.Empty : table.BodyAnim.Substring(7, 3) + "/" + table.BodyAnim;
						animsets.Add(key);
					}
				}
			}

			List<string> list = new List<string>(animsets);
			list.Sort();
			list.Insert(0, "----");
			s_AnimsetList = list.ToArray();
		}

		private static void CreateColorPreset()
		{
			List<string> resultList = new List<string>();
			resultList.Add("----");
			Dictionary<string, UnityEngine.Color[]> resultDict = new Dictionary<string, UnityEngine.Color[]>();
			resultDict.Add("----", null);
			StructData<AssetTable>.ForEach(asset =>
			{
				if (asset.PresetName != null && (asset.PresetName.StartsWith("体型調整(男)") || asset.PresetName.StartsWith("体型調整(女)")) && asset.MaskColor100.maxColorComponent != 0f && asset.MaskColor075.maxColorComponent != 0f && asset.MaskColor050.maxColorComponent != 0f && asset.MaskColor025.maxColorComponent != 0f)
				{
					string item = asset.PresetName.Split(new char[] { '/' })[1];
					UnityEngine.Color[] colors = new UnityEngine.Color[4]
					{
						asset.MaskColor100,
						asset.MaskColor075,
						asset.MaskColor050,
						asset.MaskColor025
					};
					resultList.Add(item);
					resultDict.Add(item, colors);
				}
			});
			resultList.Add("All 255");
			resultDict.Add("All 255", new UnityEngine.Color[4] { UnityEngine.Color.white, UnityEngine.Color.white, UnityEngine.Color.white, UnityEngine.Color.white });
			UnityEngine.Color dark = new UnityEngine.Color(0.00390625f, 0.00390625f, 0.00390625f);
			resultList.Add("All 0");
			resultDict.Add("All 0", new UnityEngine.Color[4] { dark, dark, dark, dark });
			s_ColorPresetKeys = resultList.ToArray();
			s_ColorPresets = resultDict;
		}

		private static void CreateDressDict()
		{
			System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("AID_(?<country>.*)の(?<style>.*)な服(?<num>.*)");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("----", null);
			foreach (AssetTable assetTable in StructData<AssetTable>.GetList())
			{
				string key = string.Empty;
				if (string.IsNullOrEmpty(assetTable.DressModel))
				{
					continue;
				}

				if (assetTable.PresetName != null && (assetTable.PresetName.StartsWith("兵種/") || assetTable.PresetName.StartsWith("個人/")) && !assetTable.PresetName.EndsWith("竜"))
				{
					key = "コンバット/" + assetTable.PresetName;
				}

				string[] conditions = assetTable.Conditions;
				if (conditions == null || conditions.Length == 0)
				{
					continue;
				}

				if (conditions[0] == "私服")
				{
					if (conditions[1].Contains("PID_"))
					{
						if (conditions.Length < 3)
						{
							key = string.Empty;
						}
						else
						{
							key = "/" + conditions[2];
						}

						key = "拠点/ユニーク/" + conditions[1].Split('_')[1] + key;
					}
					else if (!conditions[1].Contains("水着") && !conditions[1].Contains("鍛錬着"))
					{
						if (conditions.Length < 3)
						{
							key = "拠点/紋章士/" + conditions[1];
						}
						else
						{
							System.Text.RegularExpressions.GroupCollection groups = regex.Match(conditions[1]).Groups;
							key = string.Concat(new string[] { "拠点/一般/", groups["country"].Value, groups["style"].Value, "_", conditions[2].Substring(0, 1), groups["num"].Value, "_" });
						}
					}
					else
					{
						key = "拠点/一般/" + conditions[1].Substring(4) + "/";
						if (conditions.Length <= 2)
						{
							continue;
						}

						string condition2 = conditions[2];
						if (condition2.Contains("PID_"))
						{
							key += "(";
							string[] array = condition2.Split('|');
							for (int i = 0; i < array.Length; i++)
							{
								string text = array[i];
								if (i != 0)
								{
									key += ",";
								}

								text = text.Replace(" ", string.Empty);
								if (text.Contains("PID_"))
								{
									text = text.Substring(4);
								}

								key += text;
							}

							key += ")";
						}
						else
						{
							key += conditions[2];
						}
					}
				}

				if (!(key == string.Empty) && !dictionary.ContainsKey(key))
				{
					dictionary.Add(key, assetTable.DressModel);
				}
			}

			s_DressDict = dictionary;
		}

		private static void CreateWeaponList()
		{
			List<string> list = new List<string>();
			list.Add("----");
			foreach (ItemData item in StructData<ItemData>.GetList())
			{
				list.Add(GetIndexWeaponName(item));
			}

			s_WeaponList = list.ToArray();
		}

		private static void CreateAccessoryList()
		{
			HashSet<string> set = new HashSet<string>();
			foreach (AssetTable table in StructData<AssetTable>.GetList())
			{
				foreach (AssetTable.Accessory accs in table.Accessories)
				{
					if (accs != null && accs.Model != null && accs.Model != "null")
					{
						set.Add(GetIndexAccessoryName(accs));
					}
				}
			}

			List<string> list = new List<string>(set);
			list.Sort();
			list.Insert(0, "----");
			s_AccessoryList = list.ToArray();
		}

		private static string GetIndexBodyAnimName(string bodyAnim)
		{
			if (bodyAnim.Length < 7)
			{
				return string.Empty;
			}

			string text = bodyAnim.Substring(7, 3);
			return string.Concat(text, "/", bodyAnim);
		}

		private static string GetIndexWeaponName(ItemData item)
		{
			return ItemData.GetKindName(item.Kind) + "/" + item.Iid;
		}

		public static string GetIndexAccessoryName(AssetTable.Accessory accs)
		{
			string text = accs.Model;
			string[] array = text.Split('_');
			for (int i = array.Length - 2; i >= 0; i--)
			{
				text = string.Concat(array[i], "/", text);
			}

			return string.Concat(accs.Locator, "/", text);
		}

		public CharacterViewerSettings()
		{
		}

		static CharacterViewerSettings()
		{
			ColorNameList = new string[6]
			{
				"髪色",
				"肌色",
				"Mask 100",
				"Mask 075",
				"Mask 050",
				"Mask 025"
			};
			ScaleNameList = new string[14]
			{
				"全身",
				"頭",
				"首",
				"上半身",
				"肩幅",
				"腕",
				"手首",
				"足",
				"足首",
				"腕の太さ",
				"足の太さ",
				"胸囲",
				"胸板",
				"腹の脂肪"
			};
			LookTargetList = new string[6]
			{
				"カメラ",
				"正面",
				"カメラ右",
				"カメラ左",
				"カメラ上",
				"カメラ下"
			};
			CameraTypeList = new string[4]
			{
				"兵種紹介",
				"乗り物",
				"自撮り+全身",
				"固定カメラ"
			};
		}
	}
}
