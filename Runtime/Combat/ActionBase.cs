using System.Runtime.InteropServices;

namespace Combat
{
	public abstract class ActionBase : State
	{
		protected Character CP { get; private set; }
		protected Phase m_Phase { get; private set; }

		protected ActionBase(Character chr, [Optional] Phase phase)
		{
			CP = chr;
			m_Phase = phase;
		}

		protected void SetPhaseForRush(Phase phase)
		{
			m_Phase = phase;
		}
	}
}
