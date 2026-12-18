using System;
using System.Runtime.InteropServices;

namespace App
{
	public class BattleTalkEvent : ProcBattleCallback
	{
		private Unit m_Unit;
		private Unit m_Target;
		protected BattleTalkEvent(BattleCalculator calculator, Unit unit, Unit target, Action completed) : base(calculator, completed, true)
		{
			m_Unit = unit;
			m_Target = target;
		}

		protected override void OnTick()
		{
			EventSequence.BattleTalk(this, m_Unit, m_Target);
			NextImm();
		}

		public static bool TryCreateBind(ProcInst super, BattleCalculator calculator, [Optional] Action completed)
		{
			Unit unit = calculator.GetUnit(0);
			Unit unit2 = calculator.GetUnit(1);
			return TryCreateBind(super, calculator, unit, unit2, completed);
		}

		public static bool TryCreateBind(ProcInst super, BattleCalculator calculator, Unit unit, Unit target, [Optional] Action completed)
		{
			if (calculator.GetMode() == BattleCalculator.Mode.Battle && MapInspectors.IsEnable(MapInspector.Kind.BattleTalk, unit, target))
			{
				new BattleTalkEvent(calculator, unit, target, completed).CreateBindNoDesc(GetCurrent(super));
				return true;
			}

			return false;
		}
	}
}
