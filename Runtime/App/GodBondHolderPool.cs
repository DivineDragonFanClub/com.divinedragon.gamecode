using System.Collections.Generic;

namespace App
{
	public class GodBondHolderPool : SingletonPool<GodBondHolderPool, GodBondHolder>
	{

		public GodBondHolderPool() : base(64)
		{
		}
	}
}
