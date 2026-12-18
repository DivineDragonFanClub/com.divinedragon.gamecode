using System;

namespace Combat
{
	internal sealed class ActionInvoke2<T> : State
	{
		private Action<T> m_Func;
		private T m_Arg;
		public override string Name
		{
			get
			{
				return "Invoke2";
			}
		}

		public ActionInvoke2(T arg, Action<T> func)
		{
			m_Arg = arg;
			m_Func = func;
		}

		public override void OnEnter()
		{
			if (m_Func != null)
			{
				m_Func(m_Arg);
			}

			Exit();
		}
	}
}
