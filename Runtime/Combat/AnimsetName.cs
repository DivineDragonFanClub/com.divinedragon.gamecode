namespace Combat
{
	internal static class AnimsetName
	{
		public static string ChangeNML(string aoc, char c)
		{
			return StrOpe.i + aoc.Substring(0, aoc.Length - 1) + c.ToString();
		}
	}
}
