namespace Combat
{
	internal class DecoratorArgs : Decorator
	{
		public override string Name
		{
			get
{return default;}		}

		public void Set(Phase phase)
		{
			m_Phase = phase;
			m_Side = phase.AttackSide;
		}

		public DecoratorArgs()
		{
		}
	}
}
