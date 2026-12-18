using UnityEngine;

namespace Combat
{
	public static class IntVec3
	{

		public static Vector3 Decode(int intValue)
		{
			int x = Bit.GetSigned(intValue, 7, 0);
			int y = Bit.GetSigned(intValue, 7, 7);
			int z = Bit.GetSigned(intValue, 7, 14);
			return new Vector3((float)x * 0.015873017f, (float)y * 0.015873017f, (float)z * 0.015873017f);
		}
	}
}
