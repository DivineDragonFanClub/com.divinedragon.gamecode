namespace Combat
{
	internal static class ExCombatCameraType
	{
		public static bool IsInterrupt(this CameraSituation style)
		{
			return style == CameraSituation.SignalStart || style == CameraSituation.SkillStart || (style & CameraSituation.FinInterrupt) != 0;
		}

		public static bool IsDead(this CameraSituation style)
		{
			return style == CameraSituation.DeadBoss || style == CameraSituation.DeadPlayer;
		}
	}
}
