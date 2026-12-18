// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
namespace nn.hid
{
	public struct NpadState
	{
		public long samplingNumber;
		public NpadButton buttons;
		public AnalogStickState analogStickL;
		public AnalogStickState analogStickR;
		public NpadAttribute attributes;
		public NpadButton preButtons;
		public void Clear()
{}
		public override string ToString()
{return default(string);}	}
}
