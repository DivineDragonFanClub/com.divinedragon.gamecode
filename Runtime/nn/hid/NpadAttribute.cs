// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;

namespace nn.hid
{
	[Flags]
	public enum NpadAttribute
	{
		None = 0,
		IsConnected = 1,
		IsWired = 2,
		IsLeftConnected = 4,
		IsLeftWired = 8,
		IsRightConnected = 0x10,
		IsRightWired = 0x20
	}
}
