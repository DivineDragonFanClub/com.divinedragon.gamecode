namespace App
{
	public class ProcDescMWaitTrue : ProcDescWaitFunc
	{
		private ProcBoolMethod m_Method;
		public ProcDescMWaitTrue(ProcBoolMethod method)
		{
			m_Method = method;
			m_Type = Type.WaitFunc;
		}

		protected override bool IsWait(ProcInst inst)
		{
			return m_Method();
		}
	}
}
