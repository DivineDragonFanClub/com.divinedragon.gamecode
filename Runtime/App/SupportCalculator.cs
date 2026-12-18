namespace App
{
	public class SupportCalculator
	{
		public const int Range = 1;
		public const int MaxShowUnits = 4;
		private Unit m_Unit;
		private int m_X;
		private int m_Z;
		private int m_Hit;
		private int m_Avoid;
		private int m_Critical;
		private int m_Secure;
		private Unit[] m_ShowUnits;
		private RelianceData.Level[] m_ShowUnitLevels;
		private MapFor.RangeFunction m_RangeFunction;

		public SupportCalculator()
		{
			m_ShowUnits = new Unit[4];
			m_ShowUnitLevels = new RelianceData.Level[4];
			m_RangeFunction = new MapFor.RangeFunction(RangeFunction);
		}

		public void Clear()
		{
			m_Unit = null;
			m_Critical = 0;
			m_Secure = 0;
			m_X = -1;
			m_Z = -1;
			m_Hit = 0;
			m_Avoid = 0;
			for (int i = 0; i < 4; i++)
			{
				m_ShowUnits[i] = null;
				m_ShowUnitLevels[i] = RelianceData.Level.None;
			}
		}

		public void RangeFunction(int x, int z, int range)
		{
			RelianceData.Level level;
			Unit unitB = SingletonClass<MapImage>.Instance.Unit.GetUnitWithMind(x, z);
			if (unitB == null)
			{
				return;
			}

			Unit unitA = m_Unit;
			if (unitB == unitA)
			{
				return;
			}

			Force.Type typeB = (unitB.Force == null) ? Force.Type.Empty : unitB.Force.ForceType;
			Force.Type typeA = (unitA.Force == null) ? Force.Type.Empty : unitA.Force.ForceType;
			if (typeB != typeA)
			{
				return;
			}

			SupportData data = UnitReliance.TryGetSupportData(unitA, unitB, out level);
			if (data != null)
			{
				m_Hit += data.Hit;
				m_Avoid += data.Avoid;
				m_Critical += data.Critical;
				m_Secure += data.Secure;
				RegisterShowUnit(unitB, level);
			}
		}

		private void RegisterShowUnit(Unit unit, RelianceData.Level relianceLevel)
		{
			if (m_ShowUnits[0] == null || m_ShowUnitLevels[0] < relianceLevel)
			{
				InsertShowUnit(0, unit, relianceLevel);
				return;
			}

			if (m_ShowUnits[1] == null || m_ShowUnitLevels[1] < relianceLevel)
			{
				InsertShowUnit(1, unit, relianceLevel);
				return;
			}

			if (m_ShowUnits[2] == null || m_ShowUnitLevels[2] < relianceLevel)
			{
				InsertShowUnit(2, unit, relianceLevel);
				return;
			}

			if (m_ShowUnits[3] == null || m_ShowUnitLevels[3] < relianceLevel)
			{
				InsertShowUnit(3, unit, relianceLevel);
			}
		}

		private void InsertShowUnit(int index, Unit unit, RelianceData.Level relianceLevel)
		{
			for (int i = 2; i >= index; i--)
			{
				m_ShowUnits[i + 1] = m_ShowUnits[i];
				m_ShowUnitLevels[i + 1] = m_ShowUnitLevels[i];
			}

			m_ShowUnits[index] = unit;
			m_ShowUnitLevels[index] = relianceLevel;
		}
	}
}
