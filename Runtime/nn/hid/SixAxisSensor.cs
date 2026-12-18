// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Runtime.InteropServices;

namespace nn.hid
{
	public static class SixAxisSensor
	{
		public const int StateCountMax = 16;
		public const int HandleCountMax = 8;
		[PreserveSig]
		public static int GetHandles(SixAxisSensorHandle[] pOutValues, int count, NpadId npadId, NpadStyle npadStyle){return default(int);}		[PreserveSig]
		public static void Start(SixAxisSensorHandle handle){}		[PreserveSig]
		public static void Stop(SixAxisSensorHandle handle){}		[PreserveSig]
		public static void GetState(ref SixAxisSensorState pOutValue, SixAxisSensorHandle handle){}		}
}
