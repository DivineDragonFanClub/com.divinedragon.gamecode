namespace Combat
{
	internal sealed class Deco_自爆 : Decorator
	{
		public override string Name
		{
			get
{return default;}		}

		public static bool IsAvailable(DecoratorArgs that)
		{
			Phase phase = that.m_Phase;
			if (phase.IsSelfDamage())
			{
				int hash = 1519995115;
				Character attacker = phase.Attacker;
				if (phase.IsSuicide() && phase.detail.NoneOf(Phase.Detail.StandingDie))
				{
					attacker.WillPlay(-619510315);
					hash = 1017850066;
				}

				attacker.WillPlay(hash);
			}

			return false;
		}

		public Deco_自爆()
		{
		}
	}
}
