namespace Combat
{
	internal static class CharacterGameStatusEx
	{
		public static bool IsValid(this CharacterGameStatus gs)
		{
			return gs != null && gs.Unit != null;
		}
	}
}
