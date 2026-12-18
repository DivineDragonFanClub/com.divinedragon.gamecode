using UnityEngine;

namespace Combat
{
	public static class TREx
	{
		public static void SetTR(this Transform t, in TR tr)
		{
			t.SetPositionAndRotation(tr.position, tr.rotation);
		}
	}
}
