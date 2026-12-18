using UnityEngine;

namespace RootMotion
{
	public static class QuaTools
	{

		public static Quaternion RotationToLocalSpace(Quaternion space, Quaternion rotation)
		{
			return Quaternion.Inverse(Quaternion.Inverse(space) * rotation);
		}
	}
}
