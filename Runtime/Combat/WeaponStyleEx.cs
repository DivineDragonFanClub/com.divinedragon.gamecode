namespace Combat
{
	internal static class WeaponStyleEx
	{

		public static bool IsHit(this WeaponStyle s)
		{
			return s == WeaponStyle.Hit;
		}

		public static char ToNML(this WeaponStyle s)
		{
			if (s == WeaponStyle.Shoot)
			{
				return 'L';
			}
			if (s == WeaponStyle.Magic)
			{
				return 'M';
			}
			return 'N';
		}
	}
}
