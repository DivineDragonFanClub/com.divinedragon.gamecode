using UnityEngine;

namespace Combat
{
	public static class SignalArgsReaderWriter_AttackRange
	{
		public static float AttackFarRange(this AnimationEvent ev)
		{
			return Mathf.Abs(ev.floatParameter);
		}

		public static float AttackNearRange(this AnimationEvent ev)
		{
			return Mathf.Abs((float)ev.intParameter / 10000f);
		}
	}
}
