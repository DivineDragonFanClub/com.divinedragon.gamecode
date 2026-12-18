namespace Combat
{
	public static class Bit
	{
		public static int Get(int srcValue, int bits, int shift)
		{
			return (srcValue >> shift) & ~(-1 << bits);
		}

		public static int GetSigned(int srcValue, int bits, int shift)
		{
			return (srcValue << (32 - bits - shift)) >> (32 - bits);
		}
	}
}
