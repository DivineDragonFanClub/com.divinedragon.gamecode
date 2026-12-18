namespace Combat
{
	public enum CameraSituation
	{
		EnterApproach = 1,
		EnterAttack = 2,
		EnterDamage = 4,
		SignalStart = 16,
		SignalStop = 32,
		SkillStart = 64,
		SkillStop = 128,
		ChainAttack = 1024,
		ChainGuard = 2048,
		DragonChange = 65536,
		BeginChaseArrow = 131072,
		DeadPlayer = 1048576,
		DeadBoss = 2097152,
		CombatBegin = 16777216,
		CombatEnd = 67108864,
		LevelUp = 134217728,
		LongCombat = 536870912,
		Unusable = 1073741824,
		Directly = int.MinValue,
		FinInterrupt = 160
	}
}
