using System;
using System.Collections;
using System.Collections.Generic;

namespace App
{
	public struct BattleInfoEnum : IEnumerator<BattleInfoSide>, IEnumerator, IDisposable
	{
		private BattleInfo m_Info;
		private BattleSide.Type m_Min;
		private BattleSide.Type m_Max;
		private BattleInfoSide m_Current;
		public BattleInfoSide Current
		{
			get
			{
				return m_Current;
			}
		}

		public void Dispose()
		{
			m_Info = null;
		}

		public BattleInfoEnum GetEnumerator()
		{
			return new BattleInfoEnum(m_Info, m_Min, m_Max);
		}

		public BattleInfoEnum(BattleInfo info, BattleSide.Type min, BattleSide.Type max)
		{
			m_Info = info;
			m_Min = min;
			m_Max = max;
			m_Current = null;
		}

		public bool MoveNext()
		{
			BattleSide.Type type;
			if (m_Current == null)
			{
				type = m_Min;
				while (type <= m_Max)
				{
					if (m_Info.GetSide(type).Unit != null)
					{
						m_Current = m_Info.GetSide(type);
						return true;
					}

					type++;
				}

				return false;
			}

			type = m_Current.SideType;
			do
			{
				type++;
				if (m_Max < type)
				{
					return false;
				}
			}
			while (m_Info.GetSide(type).Unit == null);
			m_Current = m_Info.GetSide(type);
			return true;
		}

		object IEnumerator.Current
		{
			get
			{
				return m_Current;
			}
		}

		public void Reset()
		{
			m_Current = null;
		}
	}
}
