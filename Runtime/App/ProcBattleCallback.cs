using System;

namespace App
{
	public abstract class ProcBattleCallback : ProcInst
	{
		protected BattleCalculator m_Calculator;
		protected Action m_Completed;
		protected bool m_Skipable;
		protected ProcBattleCallback(BattleCalculator calculator, Action completed, bool skipable)
		{
			m_Calculator = calculator;
			m_Completed = completed;
			m_Skipable = skipable;
		}

		protected override void OnCreate()
		{
			if (m_Skipable)
			{
				GameSkip.PushState();
				GameSkip.Enable();
			}
		}

		protected override void OnDispose()
		{
			if (m_Skipable)
			{
				GameSkip.PopState();
			}

			if (m_Completed != null)
			{
				m_Completed();
			}
		}

		protected static ProcInst GetCurrent(ProcInst super)
		{
			if (super != null)
			{
				return super;
			}

			return MainSequence.GetCurrent();
		}
	}
}
