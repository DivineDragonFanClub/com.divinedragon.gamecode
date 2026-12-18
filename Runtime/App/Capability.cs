namespace App
{
	public class Capability : CapabilityBase<byte>
	{
		public const int Min = 0;
		public const int Max = 255;
		public Capability(byte value = 0) : base(value)
		{
		}

		public override void Add(int i, byte v)
		{
			Set(i, (byte)(Get(i) + v));
		}

		public override bool IsZero()
		{
			return Get(0) == 0 && Get(1) == 0 && Get(2) == 0 && Get(3) == 0 && Get(4) == 0 && Get(5) == 0 && Get(6) == 0 && Get(7) == 0 && Get(8) == 0 && Get(9) == 0 && Get(10) == 0;
		}

		protected override void WriteToStream(Stream stream, byte v)
{}
		protected override byte ReadFromStream(Stream stream)
{return default;}	}
}
