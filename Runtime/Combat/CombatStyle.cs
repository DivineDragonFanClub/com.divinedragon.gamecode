using System;

namespace Combat
{
	[Flags]
	public enum CombatStyle
	{
		PreTalk = 1,
		DieTalk = 2,
		GetExp = 4,
		LevelUp = 8,
		StandingDie = 0x10,
		Brawl = 0x100,
		Shoot = 0x200,
		Sky = 0x800,
		Dive = 0x2000,
		RunStart = 0x4000,
		Fortress = 0x8000,
		Crosscut = 0x10000,
		ChaseArrow = 0x20000,
		ChainAttack = 0x40000,
		ChainGuard = 0x80000,
		LastBoss = 0x200000,
		DragonChange = 0x400000,
		FullBullet = 0x800000,
		RescueDraw = 0x1000000,
		Cannon = 0x2000000,
		Rod = 0x4000000,
		Dance = 0x8000000,
		EngageAttack = 0x10000000,
		JobIntro = 0x20000000,
		Training = 0x40000000,
		Eternal = int.MinValue
	}
}
