using UnityEngine;

namespace App
{
	public sealed class GameSoundUtil
	{
		public static string GetGroundMaterialName(Vector3 pos)
		{
			GroundAttribute groundAttribute = Map.GetGroundAttribute(pos);
			if (groundAttribute != null && !string.IsNullOrEmpty(groundAttribute.Sound))
			{
				return groundAttribute.Sound;
			}

			return "";
		}

		public static string GetWeaponName(string assetWeaponName, ItemData.Kinds itemKind)
		{
			if (string.IsNullOrEmpty(assetWeaponName))
			{
				return "";
			}

			int num = assetWeaponName.IndexOf('-');
			if (num >= 0)
			{
				return assetWeaponName.Substring(0, num);
			}

			return assetWeaponName;
		}

		public static string GetDefaultWeaponNameByItemKind(ItemData.Kinds itemKind)
		{
			switch (itemKind)
			{
				case (ItemData.Kinds)1:
					return "uWep_Sw00";
				case (ItemData.Kinds)2:
					return "uWep_Lc00";
				case (ItemData.Kinds)3:
					return "uWep_Ax00";
				case (ItemData.Kinds)4:
					return "uWep_Bw00";
				case (ItemData.Kinds)5:
					return "uWep_Dg00";
				case (ItemData.Kinds)6:
					return "uWep_Mg00";
				case (ItemData.Kinds)7:
					return "uWep_Rd00";
				default:
					return "";
			}
		}

		public GameSoundUtil()
		{
		}
	}
}
