using UnityEngine;

namespace Combat
{
	public static class Quantizer
	{

		public static Vector3 FItoVec3(float f, int i)
		{
			int bitmask = i & 3;
			float a = (float)(i >> 17) / 16383f;
			float b = (float)((i << 15) >> 17) / 16383f;
			float tmp = a;
			float y = 1f;
			if (bitmask == 1)
			{
				tmp = 1f;
				y = a;
			}

			float z = b;
			if (bitmask != 2)
			{
				z = tmp;
				a = y;
			}

			y = 1f;
			if (bitmask != 2)
			{
				y = b;
			}

			Vector3 vec = default(Vector3);
			vec.x = a * f;
			vec.y = z * f;
			vec.z = y * f;
			return vec;
		}

		public static FXZ ItoFXZ(int i)
		{
			FXZ result = default(FXZ);
			result.z = (float)(short)i * 0.0009765625f;
			result.x = (float)(i >> 16) * 0.0009765625f;
			return new FXZ(result.x, result.z);
		}
	}
}
