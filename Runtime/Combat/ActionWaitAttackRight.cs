namespace Combat
{
	internal sealed class ActionWaitAttackRight : ActionBase
	{
		public override string Name
		{
			get
			{
				return "Waiting...";
			}
		}

		public ActionWaitAttackRight(Character chr, Phase phase) : base(chr, phase)
		{
		}

		public override void OnEnter()
		{
			if (CP.Record.AttackRight == CP.Side)
			{
				Exit();
				OnExit();
			}
		}

		public override void OnUpdate()
		{
			if (CP.Record.AttackRight == CP.Side)
			{
				Exit();
			}
		}

		public override void OnExit()
		{
			CP.Record.PhaseArray.Next();
			if (CP.WeaponStyle == WeaponStyle.Hit)
			{
				CP.Observable.OnFocusPlayer.OnNext(UniRx.Unit.Default);
			}
		}
	}
}
