using UniRx;

namespace Combat
{
	internal sealed class ActionDive : ActionBase
	{
		private CompositeDisposable compositeDisposable = new CompositeDisposable();
		public override string Name
		{
			get
			{
				return "Dive";
			}
		}

		public ActionDive(Character chr) : base(chr)
		{
			CP.WillPlay(Hash.Dive);
		}

		public override void OnEnter()
		{
			compositeDisposable.Add(CP.Signal.Subscribeジャンプ(true));
			CP.Play(Hash.Dive);
		}

		public override void OnUpdate()
		{
			if (CP.IsIdle)
			{
				Exit();
			}
		}

		public override void OnExit()
		{
			compositeDisposable.Dispose();
		}
	}
}
