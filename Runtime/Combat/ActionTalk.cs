using App;

namespace Combat
{
	internal sealed class ActionTalk : ActionBase
	{
		private bool isEnd;
		private BattleCalculator calc;
		public override string Name
		{
			get
			{
				return "Talk";
			}
		}

		public ActionTalk(Character chr, BattleCalculator calc) : base(chr)
		{
			this.calc = calc;
		}

		public override void OnEnter()
		{
			if (BattleTalkEvent.TryCreateBind(null, calc, delegate
			{
				isEnd = true;
			}))
			{
				return;
			}

			OnExit();
			Exit();
		}

		public override void OnUpdate()
		{
			if (isEnd)
			{
				Exit();
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			Character[] characters = CombatWorld.Instance.Characters;
			if (characters[0])
			{
				characters[0].HUD.In();
			}

			if (characters[1])
			{
				characters[1].HUD.In();
			}
		}
	}
}
