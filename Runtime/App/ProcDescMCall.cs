namespace App
{
	public class ProcDescMCall : ProcDescCallBase
	{
		private ProcVoidMethod m_Method;
		public ProcDescMCall(ProcVoidMethod method) : base(Type.Call)
		{
			m_Method = method;
		}

		protected override void ExecuteImpl(ProcInst inst)
		{
			if (m_Method != null)
			{
				m_Method();
			}
		}
	}
}
