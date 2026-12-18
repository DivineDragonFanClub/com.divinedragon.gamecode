namespace App
{
	public class ProcDescMTick : ProcDescTickBase
	{
		private ProcVoidMethod m_Method;
		public ProcDescMTick(ProcVoidMethod method) : base(Type.Tick)
		{
			m_Method = method;
		}

		protected override void ExecuteImpl(ProcInst inst)
		{
			m_Method();
		}
	}
}
