namespace App
{
	public class UnitBaseCapability : CapabilitySbyte
	{
		public void Set(int i, int v)
		{
			base.Set(i, (sbyte)v);
		}

		public UnitBaseCapability() : base(0)
		{
		}
	}
}
