// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Runtime.InteropServices;

namespace nn.hid
{
	public static class Vibration
	{
		[PreserveSig]
		public static int GetDeviceHandles(VibrationDeviceHandle[] pOutValues, int count, NpadId npadId, NpadStyle npadStyle){return default(int);}		[PreserveSig]
		public static void GetDeviceInfo(ref VibrationDeviceInfo pOutValue, VibrationDeviceHandle handle){}		[PreserveSig]
		public static void InitializeDevice(VibrationDeviceHandle handle){}		[PreserveSig]
		public static void SendValue(VibrationDeviceHandle handle, VibrationValue value){}		}
}
