// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
namespace nn.hid
{
	public struct VibrationValue
	{
		public const int FrequencyLowDefault = 160;
		public const int FrequencyHighDefault = 320;
		public float amplitudeLow;
		public float frequencyLow;
		public float amplitudeHigh;
		public float frequencyHigh;
		public static VibrationValue Make()
{return default(VibrationValue);}
		public void Clear()
{}
		public override string ToString()
{return default(string);}	}
}
