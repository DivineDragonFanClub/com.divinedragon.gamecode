// Stand-in generated from the decomp; GetStyleSet/GetState are wired to desktop input (NpadDesktopInput).
// Originally: no-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Runtime.InteropServices;

namespace nn.hid
{
	public static class Npad
	{
		public const int StateCountMax = 16;

		[PreserveSig]
		public static void Initialize() {}

		[PreserveSig]
		public static void SetSupportedStyleSet(NpadStyle npadStyle) {}

		[PreserveSig]
		public static void SetSupportedIdType(NpadId[] npadIds) {}

		[PreserveSig]
		public static NpadStyle GetStyleSet(NpadId npadId)
		{
#if UNITY_EDITOR || !UNITY_SWITCH
			return NpadStyle.FullKey;
#else
			return default(NpadStyle);
#endif
		}

		[PreserveSig]
		public static void GetState(ref NpadState pOutValue, NpadId npadId, NpadStyle npadStyle)
		{
#if UNITY_EDITOR || !UNITY_SWITCH
			NpadDesktopInput.Read(ref pOutValue);
#endif
		}
	}
}
