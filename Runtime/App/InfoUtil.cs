using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace App
{
	public class InfoUtil
	{

		public const int SKILL_SLOT_MAX = 10;
		private static readonly StringBuilder s_EmptyStringBuilder = new StringBuilder();
		public static void TrySetText(TextMeshProUGUI tmp, string str)
		{
			if (tmp != null)
			{
				string text = string.IsNullOrEmpty(str) ? "" : str;
				if (tmp.text != text)
				{
					tmp.SetText(text, true);
				}
			}
		}

		public static void TrySetText(TextMeshProUGUI tmp, int value)
		{
			if (tmp != null)
			{
				string text = Ut.ValueToString(value);
				if (tmp.text != text)
				{
					tmp.SetText(text, true);
				}
			}
		}

		public static void TrySetColor(TextMeshProUGUI tmp, Color color)
		{
			if (tmp != null)
			{
				tmp.color = color;
			}
		}

		public static void TrySetSprite(Image image, Sprite spr)
		{
			if (image != null)
			{
				image.sprite = spr;
			}
		}

		public static void TrySetActive(GameObject obj, bool isActive)
		{
			if (obj != null)
			{
				obj.SetActive(isActive);
			}
		}

		public static void TrySetActive(Component c, bool isActive)
		{
			if (c != null)
			{
				c.gameObject.SetActive(isActive);
			}
		}

		public static void TrySetColorToItemIcons(GameObject itemRoot, bool isValid, Color blendColor)
		{
			Color blended = GetItemIconColor(isValid) * blendColor;
			Color color = GetItemIconColor(isValid);
			Image rootImage;
			if (itemRoot.TryGetComponent<Image>(out rootImage))
			{
				rootImage.color = blended;
			}

			Image icon = Ut.FindChildComponent<Image>(itemRoot, "Icon");
			if (icon != null)
			{
				icon.color = color;
			}

			Image equip = Ut.FindChildComponent<Image>(itemRoot, "Equip");
			if (equip != null)
			{
				equip.color = blended;
			}
		}

		public static Color GetItemIconColor(bool isValid)
		{
			if (isValid)
			{
				return SingletonScriptableObject<GameColor>.Instance.文字デフォルト;
			}

			return SingletonScriptableObject<GameColor>.Instance.文字不可;
		}

		public static void TrySetItemIconBase(GameObject itemRoot, ItemData item, bool isValid, bool isEquip, bool isDrop, bool isEnchant)
		{
			if (itemRoot == null)
			{
				return;
			}

			Color blendColor;
			if (item == null)
			{
				Sprite blankSprite = CommonSprite.TryGet("FrmItemBlank");
				Image frameImage;
				if (itemRoot.TryGetComponent<Image>(out frameImage))
				{
					frameImage.sprite = blankSprite;
				}

				GameObject iconObject = Ut.FindChildGameObject(itemRoot, "Icon");
				if (iconObject != null)
				{
					iconObject.SetActive(false);
				}

				GameObject equipObject = Ut.FindChildGameObject(itemRoot, "Equip");
				if (equipObject != null)
				{
					equipObject.SetActive(false);
				}

				blendColor = SingletonScriptableObject<GameColor>.Instance.文字デフォルト;
			}
			else
			{
				string spriteName = isEquip ? "FrmItemEquip" : "FrmItem";
				Sprite frameSprite = CommonSprite.TryGet(spriteName);
				Image frameImage;
				if (itemRoot.TryGetComponent<Image>(out frameImage))
				{
					frameImage.sprite = frameSprite;
				}

				GameObject iconObject = Ut.FindChildGameObject(itemRoot, "Icon");
				if (iconObject != null)
				{
					iconObject.SetActive(true);
				}

				Sprite itemSprite = GameIcon.TryGetItem(item);
				Image iconImage = Ut.FindChildComponent<Image>(itemRoot, "Icon");
				if (iconImage != null)
				{
					iconImage.sprite = itemSprite;
				}

				GameObject equipObject = Ut.FindChildGameObject(itemRoot, "Equip");
				if (equipObject != null)
				{
					equipObject.SetActive(isEquip);
				}

				blendColor = SingletonScriptableObject<GameColor>.Instance.文字デフォルト;
				if (item.Flag.Test(ItemData.Flags.Engage))
				{
					blendColor = SingletonScriptableObject<GameColor>.Instance.エンゲージ技コマンド;
				}
				else if (isEnchant)
				{
					blendColor = SingletonScriptableObject<GameColor>.Instance.SkillE;
				}
				else if (isDrop)
				{
					blendColor = SingletonScriptableObject<GameColor>.Instance.緑文字コマンド;
				}
			}

			TrySetColorToItemIcons(itemRoot, isValid, blendColor);
		}

		public static string AddDamageString(string baseStr, int damage, int count)
		{
			if (baseStr.Length != 0)
			{
				baseStr = string.Concat(baseStr, " + ");
			}

			string str;
			if (count < 2)
			{
				str = string.Format("{0}", damage);
			}
			else
			{
				str = string.Format("{0}^{1}", damage, count);
			}

			return string.Concat(baseStr, str);
		}

		public static int GetBattleAtkParam(BattleSide.Type sideType, BattleSceneList sceneList, out int totalDamage, out List<string> damageList)
		{
			BattleSide.Type reverse = BattleSide.Reverse(sideType);
			totalDamage = 0;
			damageList = new List<string>();
			int count = 0;
			if (sceneList.Count > 0)
			{
				int repeat = 1;
				int lastDamage = 9999;
				for (int i = 0; i < sceneList.Count; i++)
				{
					BattleScene scene = sceneList[i];
					if ((uint)((int)scene.GetKind() - 1) < 2)
					{
						if (BattleSide.Parent(scene.Side) == sideType)
						{
							if (!scene.IsResult(BattleScene.Result.ChainAttack))
							{
								int damage = scene.GetDamage(reverse);
								totalDamage += damage;
								count++;
								if (lastDamage == damage)
								{
									repeat++;
								}
								else if (lastDamage == 9999)
								{
									repeat = 1;
									lastDamage = damage;
								}
								else
								{
									damageList.Add(AddDamageString("", Mathf.Abs(lastDamage), repeat));
									repeat = 1;
									lastDamage = damage;
								}
							}
						}
					}
				}

				if (count != 0)
				{
					damageList.Add(AddDamageString("", Mathf.Abs(lastDamage), repeat));
				}
			}

			return count;
		}

		public static void SetUnitName(Unit unit, TextMeshProUGUI text)
		{
			HelpItemCharaName helpCharaName = null;
			if (unit == null)
			{
				return;
			}

			if (text == null)
			{
				return;
			}

			string name;
			if (unit.IsHeroEngaging())
			{
				name = Mess.Get("MPID_God_Prefix", unit.GodUnit.GetName());
			}
			else
			{
				name = unit.GetName();
			}

			TrySetText(text, name);
			if (text.gameObject.TryGetComponent<HelpItemCharaName>(out helpCharaName))
			{
				helpCharaName.SetData(unit);
			}
		}

		public static void SetGodName(Unit unit, GodUnit god, GameObject root, TextMeshProUGUI text)
		{
			HelpItemGodName helpGodName = null;
			if (god == null)
			{
				if (root != null)
				{
					root.SetActive(false);
				}
			}
			else if (unit != null && unit.IsHeroEngaging())
			{
				if (root != null)
				{
					root.SetActive(false);
				}
			}
			else
			{
				GodData data = god.InfoData;
				if (root != null)
				{
					root.SetActive(true);
				}

				TrySetText(text, GodUnit.GetName(data));
				if (text.gameObject.TryGetComponent<HelpItemGodName>(out helpGodName))
				{
					helpGodName.SetData(data);
				}
			}
		}

		public static void SetHpStock(Unit unit, GameObject root, Image[] stocks, Sprite[] sprites, Force.Type force)
		{
			if (unit != null)
			{
				int count = unit.ExtraHpStockCount + unit.PlainHpStockCount;
				if (count != 0)
				{
					if (root != null)
					{
						root.SetActive(true);
					}

					int godIndex = unit.ExtraHpStockCountMax + unit.PlainHpStockCountMax;
					for (int i = 0; i < stocks.Length; i++)
					{
						if (stocks[i])
						{
							if (stocks[i] != null)
							{
								stocks[i].gameObject.SetActive(i < count);
							}

							if (i < count)
							{
								int spriteIndex;
								if ((int)unit.GetGodState(godIndex) == 1)
								{
									spriteIndex = 1;
								}
								else if (force == Force.Type.Player)
								{
									spriteIndex = 2;
								}
								else if (force == Force.Type.Ally)
								{
									MapSituation situation = SingletonClass<MapSituation>.Instance;
									Force.Type? group = null;
									if (situation != null)
									{
										group = situation.GetGroup(Force.Type.Ally);
									}

									spriteIndex = (group == Force.Type.Player) ? 2 : 0;
								}
								else
								{
									spriteIndex = 0;
								}

								stocks[i].sprite = sprites[spriteIndex];
							}
						}

						godIndex--;
					}

					return;
				}
			}

			if (root != null)
			{
				root.SetActive(false);
			}
		}

		public static bool GetChainAtkParam(BattleSide.Type sideType, BattleInfo info, out string damageStr, out int hit, out int crit)
		{
			if (info.ChainAttackSide == sideType)
			{
				int count = info.ChainAttackCount;
				hit = info.ChainAttackHit;
				crit = info.ChainAttackCritical;
				if (0 < count)
				{
					int damage = info.ChainAttackDamage;
					damageStr = AddDamageString("", damage, count);
					return true;
				}
			}
			else
			{
				hit = 0;
				crit = 0;
			}

			damageStr = "";
			return false;
		}

		public static void SetBattleAtkTitle(bool isHeal, TextMeshProUGUI text, [Optional] HelpItemFixedText help)
		{
			TrySetText(text, Mess.Get(isHeal ? "MID_COMBAT_INFO_Recovery" : "MID_SYS_Dmg"));
			if (help)
			{
				help.m_MID = isHeal ? "MID_H_COMBAT_INFO_Recovery" : "MID_H_COMBAT_INFO_Dmg";
			}
		}

		public InfoUtil()
		{
		}

		static InfoUtil()
		{
			s_EmptyStringBuilder = new StringBuilder();
		}
	}
}
