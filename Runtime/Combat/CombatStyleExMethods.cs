namespace Combat
{
	internal static class CombatStyleExMethods
	{
		public static bool Any(this CombatStyle lhs, CombatStyle rhs)
		{
			return (rhs & lhs) != 0;
		}

		public static bool NoneOf(this CombatStyle lhs, CombatStyle rhs)
		{
			return (rhs & lhs) == 0;
		}

		public static bool All(this CombatStyle lhs, CombatStyle rhs)
		{
			return (rhs & ~lhs) == 0;
		}
	}
}
