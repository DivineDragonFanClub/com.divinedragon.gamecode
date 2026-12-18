namespace Combat
{
	public static class HitStopUtility
	{
		public static float CalcHitStopBaseTime(Phase phase)
		{
			float damageRatio = phase.DamageRatio;
			if (damageRatio < 0.1f)
			{
				return 0.21666667f;
			}
			if (damageRatio < 0.5f)
			{
				return (damageRatio * 0.4f + 1f) * 0.21666667f;
			}
			return 0.40083334f;
		}
	}
}
