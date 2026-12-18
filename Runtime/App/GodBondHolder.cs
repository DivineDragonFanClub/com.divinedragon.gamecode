using System.Collections.Generic;

namespace App
{
	public class GodBondHolder : LinkNode<GodBondHolder>
	{
		private const int MaxUnit = 48;
		private GodData m_Data;
		private GodRelianceS m_RelianceS;
		private Dictionary<string, GodBond> m_Bonds;
		private Pool.List<GodBond> m_Pool;

		public GodBond Get(Unit unit)
		{
			GodBond value = null;
			if (unit != null)
			{
				if (!m_Bonds.TryGetValue(unit.Pid, out value))
				{
					string pid = unit.Pid;
					GodBond godBond = m_Pool.Create();
					if (godBond != null)
					{
						godBond.Build(m_Data, m_RelianceS, pid);
						int level = m_Data.Level;
						if (level != godBond.Level)
						{
							godBond.SetLevel(level);
						}
					}

					value = godBond;
					m_Bonds.Add(unit.Pid, value);
				}
			}

			return value;
		}

		public override void OnSerialize(Stream stream)
{}
		public override void OnDeserialize(Stream stream, int version)
{}
		public GodBondHolder()
		{
			m_Bonds = new Dictionary<string, GodBond>(48);
			m_Pool = new Pool.List<GodBond>(48);
		}
	}
}
