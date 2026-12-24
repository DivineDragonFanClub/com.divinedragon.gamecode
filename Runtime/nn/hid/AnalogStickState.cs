// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
namespace nn.hid
{
	public struct AnalogStickState
	{
		public const int Max = 32767;
		public int x;
		public int y;

#if UNITY_EDITOR || !UNITY_SWITCH
#else
#endif
#if UNITY_EDITOR || !UNITY_SWITCH
#else
#endif

		public void Clear()

#if UNITY_EDITOR || !UNITY_SWITCH
{x = 0; y = 0;}
#else
{}
#endif

		public override string ToString()
{return default(string);}	}
}
