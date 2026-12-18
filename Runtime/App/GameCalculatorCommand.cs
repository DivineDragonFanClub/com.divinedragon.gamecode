using System.Collections.Generic;

namespace App
{
	public class GameCalculatorCommand : CalculatorCommand
	{
		private int m_Index;
		private string m_Header;
		private bool m_IsReverse;
		public override string Header
		{
			get
			{
				return m_Header;
			}
		}

		protected virtual float GetImpl(Unit unit)
		{
			return base.Get(null);
		}

		protected virtual float GetImpl(BattleInfoSide side)
		{
			if (side.Unit != null)
			{
				return GetImpl(side.Unit);
			}

			return GetInvalid();
		}

		protected virtual void SetImpl(Unit unit, float value)
		{
			base.Set(value, null);
		}

		protected virtual void SetImpl(BattleInfoSide side, float value)
		{
			if (side.Unit != null)
			{
				SetImpl(side.Unit, value);
				return;
			}

			base.Set(value, null);
		}

		protected virtual float FuncImpl(Unit unit, List<float> args)
		{
			return base.Func(args, null);
		}

		protected virtual float FuncImpl(BattleInfoSide side, List<float> args)
		{
			if (side.Unit != null)
			{
				return FuncImpl(side.Unit, args);
			}

			return GetInvalid();
		}

		protected virtual float FuncImpl(Unit unit, string arg)
		{
			return base.Func(arg, null);
		}

		protected virtual float FuncImpl(BattleInfoSide side, string arg)
		{
			if (side.Unit != null)
			{
				return FuncImpl(side.Unit, arg);
			}

			return GetInvalid();
		}

		protected virtual float GetInvalid()
		{
			return 0f;
		}

		public override float Get(object obj)
		{
			if (obj is Unit)
			{
				return GetImpl((Unit)obj);
			}

			if (obj is BattleInfoSide)
			{
				return GetImpl((BattleInfoSide)obj);
			}

			return base.Get(obj);
		}

		public override float Get(object obj1, object obj2)
		{
			if (m_Index == 1)
			{
				return Get(obj2);
			}

			if (m_Index == 0)
			{
				return Get(obj1);
			}

			return base.Get(obj1, obj2);
		}

		public override void Set(float value, object obj)
		{
			if (obj is Unit)
			{
				SetImpl((Unit)obj, value);
				return;
			}

			if (obj is BattleInfoSide)
			{
				SetImpl((BattleInfoSide)obj, value);
				return;
			}

			base.Set(value, obj);
		}

		public override void Set(float value, object obj1, object obj2)
		{
			if (m_Index == 1)
			{
				Set(value, obj2);
				return;
			}

			if (m_Index == 0)
			{
				Set(value, obj1);
				return;
			}

			base.Set(value, obj1, obj2);
		}

		public override float Func(List<float> args, object obj)
		{
			if (obj is Unit)
			{
				return FuncImpl((Unit)obj, args);
			}

			if (obj is BattleInfoSide)
			{
				return FuncImpl((BattleInfoSide)obj, args);
			}

			return base.Func(args, obj);
		}

		public override float Func(List<float> args, object obj1, object obj2)
		{
			if (m_Index == 1)
			{
				return Func(args, obj2);
			}

			if (m_Index == 0)
			{
				return Func(args, obj1);
			}

			return base.Func(args, obj1, obj2);
		}

		public override float Func(string arg, object obj)
		{
			if (obj is Unit)
			{
				return FuncImpl((Unit)obj, arg);
			}

			if (obj is BattleInfoSide)
			{
				return FuncImpl((BattleInfoSide)obj, arg);
			}

			return base.Func(arg, obj);
		}

		public override float Func(string arg, object obj1, object obj2)
		{
			if (m_Index == 1)
			{
				return Func(arg, obj2);
			}

			if (m_Index == 0)
			{
				return Func(arg, obj1);
			}

			return base.Func(arg, obj1, obj2);
		}

		public GameCalculatorCommand()
		{
			m_Header = "";
		}
	}
}
