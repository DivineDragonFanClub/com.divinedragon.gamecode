using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public abstract class MapInspector : ScriptUtil
	{
		public enum Kind
		{
			None,
			Turn,
			TurnAfter,
			TurnEnd,
			Area,
			Tbox,
			Door,
			Torch,
			Visit,
			Escape,
			Destroy,
			Breakdown,
			BreakdownEnemy,
			Waypoint,
			Command,
			Die,
			ReviveBefore,
			ReviveAfter,
			Fixed,
			Talk,
			BattleBefore,
			BattleTalk,
			BattleAfter,
			Pickup,
			TargetSelect,
			UnitCommandPrepare,
			UnitCommandInterrupt,
			EngageBefore,
			EngageAfter,
			Cannon,
			HelpSpot,
			Num
		}

		public virtual int X1
		{
			get
{return default;}		}

		public bool IsInside(int x, int z)
{return default;}
		public virtual int Z1
		{
			get
{return default;}		}

		public virtual int X2
		{
			get
{return default;}		}

		public virtual int Z2
		{
			get
{return default;}		}

		public virtual int Hp
		{
			get
{return default;}
			set
{}		}

		public virtual int MaxHp
		{
			get
{return default;}
			set
{}		}

		public virtual bool CanBreakable(Force.Type force)
{return default;}	}
}
