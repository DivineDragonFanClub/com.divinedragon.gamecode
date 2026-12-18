namespace Combat
{
	public static class FinishStyleEx
	{
		public static bool IsEnemyGroupKilled(this FinishStyle s)
		{
			return s == FinishStyle.EnemyKilled || s == FinishStyle.EnemyBossKilled || s == FinishStyle.LastBossKilled;
		}

		public static bool IsSlow(this FinishStyle s)
		{
			if (s == FinishStyle.PlayerKilled)
			{
				return true;
			}
			return s == FinishStyle.EnemyBossKilled || s == FinishStyle.LastBossKilled;
		}
	}
}
