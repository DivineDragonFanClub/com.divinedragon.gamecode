using System;
using System.Runtime.InteropServices;

namespace App
{
	public abstract class MapDeployTemplate<T> : SingletonClass<T>, IMapDeploy where T : MapDeployTemplate<T>, new()
	{
		[Flags]
		public enum Flag : long
		{
			FullArea = 1L,
			Enemy = 2L,
			Appear = 4L,
			AppearAiNoMove = 0x10L,
			Route = 0x20L,
			Fixed = 0x40L,
			Idle = 0x80L,
			CostFree = 0x100L,
			DoorFree = 0x200L,
			SightFree = 0x400L,
			BlockFree = 0x1000L,
			RangeSide = 0x2000L,
			Show = 0x4000L,
			Event = 0x8000L,
			Dispos = 0x10000L,
			CostFreeSkill = 0x20000L,
			EnemyPassSkill = 0x40000L,
			Danger = 0x100000L,
			Attack = 0x1000000L,
			Rod = 0x2000000L,
			InterferenceRod = 0x4000000L,
			HealRod = 0x8000000L,
			SupportRod = 0x10000000L,
			RewarpRod = 0x20000000L,
			Engage = 0x40000000L,
			EngageHere = 0x80000000L,
			Cannon = 0x100000000L,
			Equip = 0x200000000L,
			Select = 0x400000000L,
			BasicRod = 0x800000000L,
			IgnoreSilent = 0x1000000000L,
			KeepAttackImage = 0x2000000000L,
			KeepRodImage = 0x4000000000L,
			KeepActionImage = 0x8000000000L,
			BeforeMove = 0x10000000000L,
			ClampArea = 0x20000000000L,
			IgnoreCannon = 0x40000000000L,
			FullBullet = 0x80000000000L,
			MaskFree = 0x20100L,
			MaskWeapon = 0x41E5F000000L
		}

		public void SetBufferA()
{}
		public void SetBufferB()
{}	}
}
