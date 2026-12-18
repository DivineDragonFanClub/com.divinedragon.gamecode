using App;
using UnityEngine;

namespace Combat
{
	public static class SignalArgsReaderWriter_Jump
	{
		public static bool JumpIsGrounding(this AnimationEvent ev)
		{
			return Bit.Get(ev.intParameter, 1, 28) != 0;
		}

		public static float JumpLandingPoint(this AnimationEvent ev)
		{
			return (float)Bit.GetSigned(ev.intParameter, 16, 0) * 0.00390625f;
		}

		public static float JumpLandingTimeAfter(this AnimationEvent ev)
		{
			return ev.floatParameter;
		}
	}
}
