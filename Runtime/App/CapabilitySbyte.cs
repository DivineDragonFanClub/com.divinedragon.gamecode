namespace App
{
	public class CapabilitySbyte : CapabilityBase<sbyte>
	{
		public const int Min = -120;
		public const int Max = 120;
		public CapabilitySbyte(sbyte value = 0) : base(value)
		{
		}

		public override void Add(int i, sbyte v)
		{
			Set(i, (sbyte)(Get(i) + v));
		}

		public override bool IsZero()
		{
			return Get(0) == 0 && Get(1) == 0 && Get(2) == 0 && Get(3) == 0 && Get(4) == 0 && Get(5) == 0 && Get(6) == 0 && Get(7) == 0 && Get(8) == 0 && Get(9) == 0 && Get(10) == 0;
		}

		protected override void WriteToStream(Stream stream, sbyte v)
{}
		protected override sbyte ReadFromStream(Stream stream)
{return default;}	}
}
