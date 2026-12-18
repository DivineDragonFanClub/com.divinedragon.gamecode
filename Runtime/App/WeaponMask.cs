using System;
using System.Runtime.CompilerServices;

namespace App
{
	public sealed class WeaponMask : BitFieldTemplate32<WeaponMask.Flag>
	{
		[Flags]
		public enum Flag
		{
			None = 1,
			Sword = 2,
			Lance = 4,
			Axe = 8,
			Bow = 0x10,
			Dagger = 0x20,
			Magic = 0x40,
			Rod = 0x80,
			Fist = 0x100,
			Special = 0x200
		}

		public bool Exist
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Value != 0;
			}
		}

		public WeaponMask()
		{
			m_Value = 0;
		}

		public WeaponMask(int f)
		{
			m_Value = f;
		}

		public WeaponMask(Flag f)
		{
			m_Value = (int)f;
		}

		protected override int ToInt(Flag value)
		{
			return (int)value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(ItemData.Kinds kind)
		{
			return ((m_Value >> (int)kind) & 1) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(ItemData.Kinds kind)
		{
			m_Value |= 1 << (int)kind;
		}
	}
}
