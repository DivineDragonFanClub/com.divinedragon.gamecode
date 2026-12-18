using System;

namespace Combat
{
	public abstract class State : IDisposable
	{
		public StateProgress progress;
		public abstract string Name { get; }

		public virtual void OnEnter()
		{
		}

		public State()
		{
			progress = StateProgress.Waiting;
		}

		public virtual void OnUpdate()
		{
		}

		public virtual void OnExit()
		{
		}

		public virtual void Dispose()
		{
		}

		public virtual bool AbortByInterrupt
		{
			get
			{
				return false;
			}
		}

		public void Exit()
		{
			if (progress == StateProgress.Waiting)
			{
				progress = (StateProgress)3;
				return;
			}

			progress = StateProgress.End;
		}
	}
}
