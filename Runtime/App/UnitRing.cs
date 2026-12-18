using UnityEngine;

namespace App
{
	public class UnitRing : LinkNode<UnitRing>
	{
		public const int MaxStockCount = 99;
		private RingData m_Data;
		private Unit m_Owner;
		private byte m_StockCount;
		public override int SortKey
		{
			get
			{
				if (m_Data != null)
				{
					return m_Data.Index;
				}

				return 0;
			}
		}

		public RingData Data
		{
			get
			{
				return m_Data;
			}
		}

		public override void OnSerialize(Stream stream)
{}
		public override void OnDeserialize(Stream stream, int version)
{}
		public UnitRing()
		{
		}
	}
}
