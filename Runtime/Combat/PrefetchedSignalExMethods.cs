namespace Combat
{
	public static class PrefetchedSignalExMethods
	{
		public static bool IsNull(this PrefetchedSignal a)
		{
			if (a != null)
			{
				return a.isInternalNull;
			}

			return true;
		}

		public static bool IsNotNull(this PrefetchedSignal a)
		{
			if (a != null)
			{
				return !a.isInternalNull;
			}

			return false;
		}
	}
}
