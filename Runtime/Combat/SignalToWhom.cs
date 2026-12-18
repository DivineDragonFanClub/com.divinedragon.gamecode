namespace Combat
{
	internal static class SignalToWhom
	{
		public const int Player = 1;
		public const int Enemy = 2;
		public const int Optional = 4;
		public static bool IsForMe(Character CP, int targetSide)
		{
			if (targetSide != 0)
			{
				int side = targetSide >> 1;
				if (CP.Side == 0)
				{
					side = targetSide;
				}
				return (side & 1) != 0;
			}
			return true;
		}
	}
}
