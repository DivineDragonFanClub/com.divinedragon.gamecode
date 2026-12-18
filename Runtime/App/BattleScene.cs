using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class BattleScene : Pool.Node
	{
		public enum Kind
		{
			None,
			Attack,
			Rod,
			Dance,
			Skill,
			GiveDirect,
			GiveDelay,
			Strip,
			Equip,
			God,
			Dead,
			EngageAttack,
			Separator,
			PushBattle,
			PushOrder,
			PushAction,
			PushAttack,
			PopAttack,
			PopAction,
			PopOrder,
			PopBattle,
			Heal,
			Num
		}

		[Flags]
		public enum Result
		{
			None = 0,
			Hit = 1,
			Critical = 2,
			Guard = 4,
			Suicide = 8,
			Efficacy = 0x10,
			Break = 0x20,
			Blow = 0x40,
			Bounce = 0x80,
			ChainAttack = 0x100,
			ChainGuard = 0x200,
			DualGuard = 0x400,
			EngageAttack = 0x800,
			Physical = 0x1000,
			Magic = 0x2000,
			Ignore = 0x4000
		}

		public class FieldResult : BitFieldTemplate32<Result>
		{
			protected override int ToInt(Result value)
			{
				return (int)value;
			}

			public FieldResult()
			{
				;
			}
		}

		private BattleSceneList m_List;
		private BattleSide.Type m_Side;
		private BattleSide.Type m_Target;
		private Kind m_Kind;
		private int m_Skill;
		private int m_Item;
		private int m_God;
		private int m_Index;
		private FieldResult m_Result;
		private BattleSide.Type m_Guardian;
		private BattleSide.ShortArray m_Hps;
		private BattleSide.SbyteArray m_Engages;
		private BattleSide.ShortArray m_Damages;

		public BattleSide.Type Side
		{
			get
			{
				return m_Side;
			}
		}

		public BattleScene()
		{
			m_Result = new FieldResult();
			m_Hps = new BattleSide.ShortArray();
			m_Engages = new BattleSide.SbyteArray();
			m_Damages = new BattleSide.ShortArray();
			Clear();
		}

		public void Clear()
		{
			m_List = null;
			m_Guardian = BattleSide.Type.None;
			m_Side = BattleSide.Type.None;
			m_Target = BattleSide.Type.None;
			m_Kind = Kind.None;
			m_Skill = 0;
			m_Item = 0;
			m_Index = 0;
			m_Result.Value = 0;
			for (int i = 0; i < 30; i++)
			{
				m_Hps[i] = 0;
				m_Engages[i] = 0;
				m_Damages[i] = 0;
			}
		}

		public override void OnEnter()
		{
			Clear();
		}

		public override void OnExit()
{}
		[MethodImpl((MethodImplOptions)256)]
		public Kind GetKind()
		{
			return m_Kind;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsResult(Result result)
		{
			return m_Result.Test(result);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetDamage(BattleSide.Type side)
		{
			if (m_Damages[side] != 0)
			{
				return m_Damages[side];
			}

			if (m_Index < 1)
			{
				return 0;
			}

			return m_List[m_Index - 1].m_Hps[side] - m_Hps[side];
		}
	}
}
