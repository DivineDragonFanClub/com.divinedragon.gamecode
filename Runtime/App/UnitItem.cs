using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class UnitItem : IDisposable
	{
		[Flags]
		public enum Flags
		{
			Equipped = 1,
			Drop = 2,
			SkipLog = 4
		}

		public const int NoItemIndex = 0;
		public const int EngageStockIndex = 2;
		private const int Version = 5;
		private int m_Index;
		private ItemData m_Item;
		private byte m_Endurance;
		private byte m_RefineLevel;
		private Flags m_Flags;
		private GodData m_Engrave;
		private GodUnit m_GodUnit;
		private static int s_EnchantHash;
		public ItemData.Kinds Kind
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Item.Kind;
			}
		}

		public ItemData.UseTypes UseType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Item.UseType;
			}
		}

		public ItemData.RodTypes RodType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Item.RodType;
			}
		}

		public string Iid
		{
			get
			{
				return m_Item.Iid;
			}
		}

		public int Index
		{
			get
			{
				return m_Index;
			}
		}

		public bool IsEquipped
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return (m_Flags & Flags.Equipped) != 0;
			}

			set
			{
				if (value)
				{
					m_Flags |= Flags.Equipped;
				}
				else
				{
					m_Flags &= ~Flags.Equipped;
				}
			}
		}

		public bool IsDrop
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return (m_Flags & Flags.Drop) != 0;
			}

			set
			{
				if (value)
				{
					m_Flags |= Flags.Drop;
				}
				else
				{
					m_Flags &= ~Flags.Drop;
				}
			}
		}

		public bool IsEnchant
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				int enchantHash = s_EnchantHash;
				if (enchantHash != 0 && m_Item.GetEnchantHash() == enchantHash)
				{
					return true;
				}

				return false;
			}
		}

		public int RefineLevel
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_RefineLevel;
			}

			set
			{
				m_RefineLevel = (byte)value;
			}
		}

		public UnitItem()
		{
			m_Item = StructData<ItemData>.TryGet(0);
			m_Index = 0;
			m_Endurance = 0;
			m_RefineLevel = 0;
			m_Flags = 0;
			m_Engrave = null;
			m_GodUnit = null;
		}

		public UnitItem(ItemData item)
		{
			New(item);
		}

		public UnitItem(string iid)
		{
			if (string.IsNullOrEmpty(iid))
			{
				Clear();
			}
			else
			{
				New(StructData<ItemData>.Get(iid));
			}
		}

		public void Dispose()
		{
			m_Item = StructData<ItemData>.TryGet(0);
			m_Index = 0;
			m_Endurance = 0;
			m_RefineLevel = 0;
			m_Flags = 0;
			m_Engrave = null;
			m_GodUnit = null;
		}

		public static implicit operator ItemData(UnitItem p)
		{
			ItemData item = null;
			if ((object)p != null)
			{
				item = p.m_Item;
			}

			return item;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void New(ItemData item)
		{
			Clear();
			if (item != null)
			{
				m_Item = item;
				m_Index = item.Index;
				m_Endurance = item.Endurance;
				m_GodUnit = null;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void New(UnitItem unitItem)
		{
			Clear();
			m_Item = unitItem.m_Item;
			m_Index = unitItem.m_Index;
			m_Endurance = unitItem.m_Endurance;
			m_RefineLevel = unitItem.m_RefineLevel;
			m_Flags = unitItem.m_Flags;
			m_Engrave = unitItem.m_Engrave;
			m_GodUnit = unitItem.m_GodUnit;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			m_Item = StructData<ItemData>.TryGet(0);
			m_Index = 0;
			m_Endurance = 0;
			m_RefineLevel = 0;
			m_Flags = 0;
			m_Engrave = null;
			m_GodUnit = null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsEmpty()
		{
			return m_Index == 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public ItemData GetData()
		{
			return m_Item;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsWeapon()
		{
			return m_Item.IsWeapon();
		}

		[MethodImpl((MethodImplOptions)256)]
		public CapabilitySbyte GetEnhance()
		{
			if (m_GodUnit != null)
			{
				CapabilitySbyte enhance = m_GodUnit.TryGetGodWeaponRefineResultEnhance(m_Item.Iid);
				if (enhance != null)
				{
					return enhance;
				}
			}

			return m_Item.Enhance;
		}

		public bool IsRefined()
		{
			return m_RefineLevel != 0;
		}

		public bool IsEngraved()
		{
			return m_Engrave != null;
		}

		public GodData GetEngrave()
		{
			return m_Engrave;
		}

		public GodUnit GetEngageWeaponGod()
		{
			return m_GodUnit;
		}

		public void SetEngageWeaponGod(GodUnit godUnit)
		{
			m_GodUnit = godUnit;
			UpdateEngageWeaponParam();
		}

		public void UpdateEngageWeaponParam()
		{
			if (m_GodUnit == null)
			{
				return;
			}

			GodWeaponRefineResult result = m_GodUnit.TryGetGodWeaponRefineResult(m_Item.Iid);
			if (result == null)
			{
				return;
			}

			result.Clear();
			CapabilitySbyte enhance = result.m_Enhance;
			enhance.Add(m_Item.Enhance);
			m_GodUnit.AddGodWeaponRefineEnhance(m_Item.Iid, enhance);
			SkillArray equipSkills = result.m_EquipSkills;
			if (m_Item.EquipSkills != null)
			{
				equipSkills.Add(m_Item.EquipSkills);
			}

			string skillId = m_GodUnit.GetGodWeaponRefineSkill(m_Item.Iid);
			if (!string.IsNullOrEmpty(skillId))
			{
				equipSkills.Add(skillId, (SkillData.Categorys)4);
			}

			SkillArray enchantSkills = result.m_EnchantSkills;
			if (equipSkills != null)
			{
				enchantSkills.Add(equipSkills);
			}

			SkillArray itemEnchantSkills = m_Item.GetEnchantSkills(0);
			if (itemEnchantSkills != null)
			{
				enchantSkills.Add(itemEnchantSkills);
			}
		}

		public void Deserialize(Stream stream)
		{
			int version = stream.ReadInt();
			if (stream.ReadBool())
			{
				m_Item = stream.ReadData<ItemData>();
				m_Endurance = stream.ReadByte();
				m_RefineLevel = stream.ReadByte();
				if (version >= 1 && version <= 3)
				{
					stream.ReadByte();
				}

				if (version < 2)
				{
					if (stream.ReadBool())
					{
						m_Flags |= (Flags)1;
					}
					else
					{
						m_Flags &= ~(Flags)1;
					}

					if (stream.ReadBool())
					{
						m_Flags |= (Flags)2;
					}
					else
					{
						m_Flags &= ~(Flags)2;
					}

					if (stream.ReadBool())
					{
						m_Flags |= (Flags)4;
					}
					else
					{
						m_Flags &= ~(Flags)4;
					}

					stream.ReadBool();
				}
				else
				{
					m_Flags = (Flags)stream.ReadInt();
					if (version > 2)
					{
						m_Engrave = stream.ReadData<GodData>();
					}
				}

				if (m_Item != null)
				{
					m_Index = m_Item.Index;
					return;
				}

				m_Item = StructData<ItemData>.TryGet(0);
			}
			else
			{
				m_Item = StructData<ItemData>.TryGet(0);
			}

			m_Index = 0;
			m_Endurance = 0;
			m_RefineLevel = 0;
			m_Flags = 0;
			m_Engrave = null;
			m_GodUnit = null;
		}

		public Color GetFontColor(bool isActive)
		{
			if ((m_Flags & Flags.Drop) == 0)
			{
				int enchantHash = s_EnchantHash;
				if (enchantHash != 0 && m_Item.GetEnchantHash() == enchantHash)
				{
					if (isActive)
					{
						return GameColor.Instance.SkillE;
					}

					return GameColor.Instance.SkillE * GameColor.Instance.文字不可;
				}

				if (m_Item == null)
				{
					if (isActive)
					{
						return GameColor.Instance.文字デフォルト;
					}

					return GameColor.Instance.文字不可;
				}

				if (!m_Item.Flag.Test(ItemData.Flags.Engage))
				{
					if (isActive)
					{
						return GameColor.Instance.文字デフォルト;
					}

					return GameColor.Instance.文字不可;
				}

				if (isActive)
				{
					return GameColor.Instance.エンゲージ技コマンド;
				}

				return GameColor.Instance.エンゲージ技コマンド不可;
			}

			if (isActive)
			{
				return GameColor.Instance.緑文字コマンド;
			}

			return GameColor.Instance.緑文字コマンド * GameColor.Instance.文字不可;
		}

		public static bool operator ==(UnitItem lhs, UnitItem rhs)
		{
			if ((object)lhs == (object)rhs)
			{
				return true;
			}

			if ((object)lhs != null && (object)rhs != null)
			{
				return lhs.EqualsImpl(rhs);
			}

			return false;
		}

		public static bool operator !=(UnitItem lhs, UnitItem rhs)
		{
			if ((object)lhs == (object)rhs)
			{
				return false;
			}

			if ((object)lhs != null && (object)rhs != null)
			{
				return !lhs.EqualsImpl(rhs);
			}

			return true;
		}

		public override bool Equals(object rhsObj)
		{
			if (rhsObj is UnitItem unitItem)
			{
				return EqualsImpl(unitItem);
			}

			return false;
		}

		public override int GetHashCode()
		{
			int hash = 0;
			if (m_Engrave != null)
			{
				hash = m_Engrave.Index << 15;
			}

			return hash | (m_Endurance << 24) | m_Index | (m_RefineLevel << 20);
		}

		private bool EqualsImpl(UnitItem rhs)
		{
			if (m_Index != rhs.m_Index || m_Endurance != rhs.m_Endurance || m_RefineLevel != rhs.m_RefineLevel || m_Engrave != rhs.m_Engrave)
			{
				return false;
			}

			bool flag = s_EnchantHash != 0 && m_Item.GetEnchantHash() == s_EnchantHash;
			bool flag2 = s_EnchantHash != 0 && rhs.m_Item.GetEnchantHash() == s_EnchantHash;
			return flag == flag2;
		}
	}
}
