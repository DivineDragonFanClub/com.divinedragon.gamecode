namespace App
{
	public class UnitItemList
	{
		public const int EngageItemMax = 3;
		public const int ItemMax = 8;
		private const int Version = 2;
		private UnitItem[] m_UnitItems;
		public UnitItem this[int index]
		{
			get
			{
				return m_UnitItems[index];
			}
		}

		public UnitItemList()
		{
			m_UnitItems = new UnitItem[8];
			m_UnitItems[0] = new UnitItem();
			m_UnitItems[1] = new UnitItem();
			m_UnitItems[2] = new UnitItem();
			m_UnitItems[3] = new UnitItem();
			m_UnitItems[4] = new UnitItem();
			m_UnitItems[5] = new UnitItem();
			m_UnitItems[6] = new UnitItem();
			m_UnitItems[7] = new UnitItem();
		}

		public void Clear()
		{
			for (int i = 0; i < 8; i++)
			{
				m_UnitItems[i].Clear();
			}
		}

		private int GetEmptyIndex()
		{
			for (int i = 0; i < 8; i++)
			{
				if (m_UnitItems[i].Index == 0)
				{
					return i;
				}
			}

			return -1;
		}

		public int Add(ItemData item)
		{
			if (item != null)
			{
				int index = GetEmptyIndex();
				if (index >= 0)
				{
					m_UnitItems[index].New(item);
					return index;
				}
			}

			return -1;
		}

		public int Add(UnitItem unitItem)
		{
			if (unitItem == null)
			{
				return -1;
			}

			int index = GetEmptyIndex();
			if (index < 0)
			{
				return -1;
			}

			m_UnitItems[index].New(unitItem);
			return index;
		}

		public void Move(int from, int to)
		{
			UnitItem unitItem = m_UnitItems[from];
			if (from < to)
			{
				for (int i = from; i < to; i++)
				{
					m_UnitItems[i] = m_UnitItems[i + 1];
				}
			}
			else if (to < from)
			{
				for (int i = from; i > to; i--)
				{
					m_UnitItems[i] = m_UnitItems[i - 1];
				}
			}

			m_UnitItems[to] = unitItem;
		}

		public void Equip(int index)
		{
			int equipped = GetIndexEquipped();
			if (equipped != -1)
			{
				m_UnitItems[equipped].IsEquipped = false;
			}

			m_UnitItems[index].IsEquipped = true;
		}

		public bool IsEquipped()
		{
			return GetIndexEquipped() >= 0;
		}

		public UnitItem GetEquipped()
		{
			int index = GetIndexEquipped();
			if (index < 0)
			{
				return null;
			}

			return m_UnitItems[index];
		}

		public int GetIndexEquipped()
		{
			for (int i = 0; i < 8; i++)
			{
				if (m_UnitItems[i].IsEquipped)
				{
					return i;
				}
			}

			return -1;
		}

		private int FindItem(ItemData item)
		{
			for (int i = 0; i < 8; i++)
			{
				if (m_UnitItems[i].GetData() == item)
				{
					return i;
				}
			}

			return -1;
		}

		public void PutEngageItem(GodUnit godUnit, bool engaged)
		{
			ItemData item = StructData<ItemData>.TryGet(2);
			if (item == null)
			{
				return;
			}

			int count = 0;
			if (godUnit == null || !engaged)
			{
				for (int i = 0; i < 8; i++)
				{
					UnitItem unitItem = m_UnitItems[i];
					if (unitItem.GetData().Flag.Test(ItemData.Flags.Engage))
					{
						m_UnitItems[i].Clear();
					}
				}
			}
			else
			{
				System.Collections.Generic.List<ItemData> engageItems = godUnit.GetEngageItems();
				for (int i = 0; i < 8; i++)
				{
					UnitItem unitItem = m_UnitItems[i];
					if (unitItem.GetData().Flag.Test(ItemData.Flags.Engage))
					{
						if (engageItems.IndexOf(m_UnitItems[i].GetData()) < 0)
						{
							m_UnitItems[i].Clear();
						}
					}
				}

				for (int i = 0; i < engageItems.Count; i++)
				{
					int index = FindItem(engageItems[i]);
					if (index < 0)
					{
						index = Add(engageItems[i]);
					}

					if (index >= 0)
					{
						UnitItem engageUnitItem = m_UnitItems[index];
						engageUnitItem.SetEngageWeaponGod(godUnit);
						engageUnitItem.UpdateEngageWeaponParam();
						count++;
					}
				}

				if (count > 2)
				{
					return;
				}
			}

			for (; count < 3; count++)
			{
				Add(item);
			}
		}

		public void Deserialize(Stream stream)
		{
			int version = stream.ReadInt();
			int count = 5;
			if (version >= 2)
			{
				count = stream.ReadByte();
				if (count == 0)
				{
					return;
				}
			}

			for (int i = 0; i < count; i++)
			{
				m_UnitItems[i].Deserialize(stream);
			}

			if (version == 0)
			{
				UnitItem unitItem = new UnitItem();
				unitItem.Deserialize(stream);
			}
		}
	}
}
