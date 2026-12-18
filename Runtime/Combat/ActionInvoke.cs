using System;

namespace Combat
{
	internal sealed class ActionInvoke : State
	{
		private Action m_Func;
		public override string Name
		{
			get
			{
				return "Invoke";
			}
		}

		public ActionInvoke(Action func)
		{
			m_Func = func;
		}

		public override void OnEnter()
		{
			if (m_Func != null)
			{
				m_Func();
			}

			Exit();
		}
	}
}
