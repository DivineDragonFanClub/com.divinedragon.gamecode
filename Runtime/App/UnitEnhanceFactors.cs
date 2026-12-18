using System.Runtime.CompilerServices;

namespace App
{
	public class UnitEnhanceFactors
	{
		private const int Version = 6;
		private UnitEnhanceValues m_HubValues;
		private UnitEnhanceValues m_FoodValues;
		private UnitEnhanceValues m_ItemValues;
		public UnitEnhanceValues HubValues
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_HubValues;
			}
		}

		public UnitEnhanceValues FoodValues
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_FoodValues;
			}
		}

		public UnitEnhanceValues ItemValues
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_ItemValues;
			}
		}

		public UnitEnhanceFactors()
		{
			m_HubValues = new UnitEnhanceValues();
			m_FoodValues = new UnitEnhanceValues();
			m_ItemValues = new UnitEnhanceValues();
		}

		public void Clear()
		{
			ClearHub();
			ClearFoodValues();
			ClearItemValue();
		}

		public void ClearHub()
		{
			m_HubValues.Clear();
		}

		public void ClearFoodValues()
		{
			m_FoodValues.Clear();
		}

		public void ClearItemValue()
		{
			m_ItemValues.Clear();
		}
	}
}
