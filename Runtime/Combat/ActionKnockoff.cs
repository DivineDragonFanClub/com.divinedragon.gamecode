namespace Combat
{
	internal sealed class ActionKnockoff : ActionDisposerHolder
	{
		private bool played;
		public override string Name
		{
			get
			{
				return "Knockoff";
			}
		}

		public ActionKnockoff(Character chr, Phase phase, float worldHitTime) : base(chr, phase)
		{
			CombinationHit combinationHit = new CombinationHit();
			combinationHit.Calc(chr, worldHitTime, true);
			combinationHit.PlayPerfectTiming(m_ActionDisposer, () => played = true, null);
		}

		public override void OnUpdate()
		{
			if (played && CP.IsIdle)
			{
				Exit();
			}
		}
	}
}
