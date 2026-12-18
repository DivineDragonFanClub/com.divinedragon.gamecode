using System.Runtime.InteropServices;
using UniRx;

namespace Combat
{
	public abstract class ActionDisposerHolder : ActionBase
	{
		protected CompositeDisposable m_ActionDisposer { get; private set; }

		protected ActionDisposerHolder(Character chr, [Optional] Phase phase) : base(chr, phase)
		{
			m_ActionDisposer = new CompositeDisposable();
		}

		public override void OnExit()
		{
			base.OnExit();
		}

		public override void Dispose()
		{
			m_ActionDisposer.Dispose();
		}
	}
}
