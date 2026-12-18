using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class MapMind : SingletonClass<MapMind>
	{
		public enum Type
		{
			None,
			Fixed,
			Talk,
			Attack,
			EngageStart,
			EngageLink,
			EngageAttack,
			EngageRod,
			EngageRewarp,
			EngageCharge,
			Cannon,
			Destroy,
			Rod,
			ItemUse,
			Item,
			Trade,
			Visit,
			Breakdown,
			BreakdownEnemy,
			Escape,
			Breakthrough,
			Door,
			Torch,
			TreasureBox,
			Transporter,
			RodWarp,
			RodWarpDest,
			RodRewarp,
			RodRewarpDest,
			RodRescue,
			RodInterference,
			RodTorch,
			RodCreation,
			RodNodus,
			Dance,
			Guard,
			DragonVein,
			OverlapSkill,
			CommandSkill,
			VisionCreate,
			VisionDelete,
			GodChange,
			DestroyVillage,
			TurnEnd,
			Surrender,
			Informal,
			RodHeal,
			RodMagicShield,
			FullBullet,
			EngageWait,
			EngageSummon,
			ItemMenu,
			EnchantMenu,
			Enchant,
			Contract,
			SubMenu
		}

		public struct Target
		{
			public Unit Unit;
		}

		public class MultiTargets : List<Target>
		{
		}

		public Unit Unit
		{
			get
{return default;}		}

		public int UnitX
		{
			get
{return default;}
			set
{}		}

		public int UnitZ
		{
			get
{return default;}
			set
{}		}

		public MultiTargets MultiTarget
		{
			get
{return default;}		}
	}
}
