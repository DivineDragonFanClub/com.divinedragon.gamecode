using System;

namespace Combat
{
	[Flags]
	public enum PlayFlags
	{
		ConstantSpeedPlayback = 1,
		PlayFromForwardCancel = 2,
		PlayFromRushForwardCancel = 4
	}
}
