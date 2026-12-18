using System.Runtime.InteropServices;

namespace App
{
	public class UnitRingPool : SingletonPool<UnitRingPool, UnitRing>
	{
		public const int MaxRingCount = 700;
		public const int MaxOwnerCount = 50;
		public const int MaxTotalCount = 750;

		public UnitRingPool() : base(0x2ee)
		{
		}
	}
}
