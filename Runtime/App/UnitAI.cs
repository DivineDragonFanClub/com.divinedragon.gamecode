using System;

namespace App
{
	public class UnitAI
	{

		public class FlagField : BitField32
		{

			public FlagField()
			{
			}
		}

		public class RandomFlagField : BitField32
		{

			public RandomFlagField()
			{
			}
		}

		public class MoveLimitRange
		{

			private const int Version = 0;
			private byte m_Type;
			private sbyte m_X;
			private sbyte m_Z;
			private sbyte m_W;
			private sbyte m_H;

			public void Clear()
			{
				m_Type = 0;
				m_X = -1;
				m_Z = -1;
				m_W = -1;
				m_H = -1;
			}

			public MoveLimitRange()
			{
			}
		}

		private const int Version = 7;
		private FlagField m_Flag;
		private byte m_Band;
		private byte m_Active;
		private byte m_Priority;
		private byte m_HealRateA;
		private byte m_HealRateB;
		private byte m_BattleRateType;
		private byte m_ProhibitEngageAttack;
		private byte m_ProhibitRod;
		private byte m_ProhibitOverlap;
		private byte m_RerewarpCount;
		private byte m_RerewarpCountMax;
		private byte m_RerewarpLastX;
		private byte m_RerewarpLastZ;
		private string m_RerewarpEventFlag;
		private RandomFlagField m_RandomFlag;
		private MoveLimitRange m_MoveLimit;
		private byte m_VersusType;
		private byte m_BulletPattern;
		private string[] m_aSequence;
		private AIValue[] m_aValue;
		private Unit m_Unit;
		private AIThink.Think m_VsThink;

		public UnitAI(Unit unit)
		{
			m_Unit = unit;
			m_Flag = new FlagField();
			m_RandomFlag = new RandomFlagField();
			m_MoveLimit = new MoveLimitRange();
			m_aSequence = new string[4];
			m_aValue = new AIValue[16];
			for (int i = 0; i < 16; i++)
			{
				m_aValue[i] = new AIValue();
			}

			Clear();
		}

		public void Clear()
		{
			m_Flag.Value = 0;
			m_BattleRateType = 0;
			m_ProhibitEngageAttack = 0;
			m_ProhibitRod = 0;
			m_ProhibitOverlap = 0;
			m_RerewarpCount = 0;
			m_RerewarpCountMax = 0;
			m_RerewarpLastX = 0;
			m_RerewarpLastZ = 0;
			m_Band = 0;
			m_Active = 0;
			m_Priority = 0;
			m_HealRateA = 0;
			m_HealRateB = 0;
			m_BattleRateType = 0;
			m_ProhibitEngageAttack = 0;
			m_ProhibitRod = 0;
			m_RerewarpEventFlag = "";
			m_MoveLimit.Clear();
			m_VersusType = 2;
			m_BulletPattern = 0;
			for (int i = 0; i < 4; i++)
			{
				m_aSequence[i] = "AI_AC_Null";
			}

			for (int i = 0; i < 16; i++)
			{
				m_aValue[i].SetValue(-1);
			}

			m_VsThink = 0;
		}
	}
}
