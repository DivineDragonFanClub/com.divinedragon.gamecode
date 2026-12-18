using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class AIThink
	{
		public enum Think
		{
			None = 0,
			Cause = 1,
			Mind = 2,
			Attack = 3,
			AttackLongRange = 4,
			AttackHigh = 5,
			AttackMiddle = 6,
			AttackLow = 7,
			Move = 8,
			EntrustHeal = 1,
			EntrustAttack = 2,
			EntrustMove = 3,
			EntrustFixed = 4,
			UncontrollHeal = 1,
			UncontrollAttack = 2,
			UncontrollMove = 3,
			UncontrollFixed = 4
		}
	}
}
