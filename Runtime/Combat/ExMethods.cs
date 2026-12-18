namespace Combat
{
	internal static class ExMethods
	{
		public static bool Any(this Phase.HitType lhs, Phase.HitType rhs)
		{
			return (rhs & lhs) != 0;
		}

		public static bool NoneOf(this Phase.HitType lhs, Phase.HitType rhs)
		{
			return (rhs & lhs) == 0;
		}

		public static void Change(this ref Phase.HitType self, Phase.HitType src, Phase.HitType dst)
		{
			self = (self & ~src) | dst;
		}

		public static bool Any(this Phase.Detail lhs, Phase.Detail rhs)
		{
			return (rhs & lhs) != 0;
		}

		public static bool NoneOf(this Phase.Detail lhs, Phase.Detail rhs)
		{
			return (rhs & lhs) == 0;
		}

		public static bool All(this Phase.Detail lhs, Phase.Detail rhs)
		{
			return (rhs & ~lhs) == 0;
		}
	}
}
