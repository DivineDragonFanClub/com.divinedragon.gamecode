using UnityEngine;

namespace App
{
	public class GameIcon
	{
		private static SpriteAtlasManager s_Skill;
		private static SpriteAtlasManager s_Item;
		private static SpriteAtlasManager s_Efficacy;
		private static SpriteAtlasManager s_EfficacyOutline;
		private static SpriteAtlasManager s_ItemKinds;
		private static SpriteAtlasManager s_ItemOutlineKinds;
		private static SpriteAtlasManager s_GodSymbol;
		private static SpriteAtlasManager s_GodRing;
		private static SpriteAtlasManager s_System;
		private static SpriteAtlasManager s_UnitIconIndex;
		private static SpriteAtlasManager s_UnitIconPallete;

		public static void Unload()
		{
			if (s_Skill != null)
			{
				s_Skill.Unload();
				s_Skill = null;
			}

			if (s_Item != null)
			{
				s_Item.Unload();
				s_Item = null;
			}

			if (s_Efficacy != null)
			{
				s_Efficacy.Unload();
				s_Efficacy = null;
			}

			if (s_EfficacyOutline != null)
			{
				s_EfficacyOutline.Unload();
				s_EfficacyOutline = null;
			}

			if (s_ItemKinds != null)
			{
				s_ItemKinds.Unload();
				s_ItemKinds = null;
			}

			if (s_ItemOutlineKinds != null)
			{
				s_ItemOutlineKinds.Unload();
				s_ItemOutlineKinds = null;
			}

			if (s_GodSymbol != null)
			{
				s_GodSymbol.Unload();
				s_GodSymbol = null;
			}

			if (s_GodRing != null)
			{
				s_GodRing.Unload();
				s_GodRing = null;
			}

			if (s_System != null)
			{
				s_System.Unload();
				s_System = null;
			}

			if (s_UnitIconIndex != null)
			{
				s_UnitIconIndex.Unload();
				s_UnitIconIndex = null;
			}

			if (s_UnitIconPallete != null)
			{
				s_UnitIconPallete.Unload();
				s_UnitIconPallete = null;
			}
		}

		public static Sprite TryGetItem(string iconName)
		{
			if (s_Item != null)
			{
				return s_Item.TryGet(iconName);
			}

			return null;
		}

		public static Sprite TryGetItem(ItemData item)
		{
			if (item == null)
			{
				return null;
			}

			Sprite sprite = null;
			if (s_Item != null)
			{
				sprite = s_Item.TryGet(item.Icon);
			}

			if (sprite == null)
			{
				return s_System.TryGet(item.Icon);
			}

			return sprite;
		}

		public static Sprite TryGetSkill(string skillIconName)
		{
			Sprite sprite = s_Skill.TryGet(skillIconName);
			if (sprite == null)
			{
				return s_Skill.TryGet("Empty");
			}

			return sprite;
		}

		public static Sprite TryGetSystem(string iconName)
		{
			return s_System.TryGet(iconName);
		}

		public GameIcon()
		{
		}
	}
}
