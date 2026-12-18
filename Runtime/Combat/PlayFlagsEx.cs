namespace Combat
{
	internal static class PlayFlagsEx
	{
		public static bool Any(this PlayFlags lhs, PlayFlags rhs)
		{
			return (rhs & lhs) != 0;
		}
	}
}
