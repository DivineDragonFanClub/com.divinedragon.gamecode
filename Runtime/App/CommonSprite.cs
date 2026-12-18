using UnityEngine;

namespace App
{
	public class CommonSprite
	{
		private static SpriteAtlasManager s_AtlasManager;

		public static void Unload()
		{
			if (s_AtlasManager != null)
			{
				s_AtlasManager.Unload();
				s_AtlasManager = null;
			}
		}

		public static Sprite TryGet(string spriteName)
		{
			return s_AtlasManager.TryGet(spriteName);
		}

		public CommonSprite()
		{
		}
	}
}
