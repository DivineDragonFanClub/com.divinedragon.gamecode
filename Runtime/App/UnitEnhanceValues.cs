using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class UnitEnhanceValues
	{

		public const int Num = 11;
		private const int Version = 1;
		private int[] m_Values;
		public int this[int index]
		{
			get
			{
				return m_Values[index];
			}

			set
			{
				m_Values[index] = value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(UnitEnhanceValues values)
		{
			for (int i = 0; i < 11; i++)
			{
				m_Values[i] = values.m_Values[i];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Add(CapabilitySbyte capability, bool isNotEnhance = false)
		{
			if (isNotEnhance)
			{
				m_Values[0] += Mathf.Min(capability.Get(0), 0);
				m_Values[1] += Mathf.Min(capability.Get(1), 0);
				m_Values[2] += Mathf.Min(capability.Get(2), 0);
				m_Values[3] += Mathf.Min(capability.Get(3), 0);
				m_Values[4] += Mathf.Min(capability.Get(4), 0);
				m_Values[5] += Mathf.Min(capability.Get(5), 0);
				m_Values[6] += Mathf.Min(capability.Get(6), 0);
				m_Values[7] += Mathf.Min(capability.Get(7), 0);
				m_Values[8] += Mathf.Min(capability.Get(8), 0);
				m_Values[9] += Mathf.Min(capability.Get(9), 0);
				m_Values[10] += Mathf.Min(capability.Get(10), 0);
				return;
			}

			m_Values[0] += capability.Get(0);
			m_Values[1] += capability.Get(1);
			m_Values[2] += capability.Get(2);
			m_Values[3] += capability.Get(3);
			m_Values[4] += capability.Get(4);
			m_Values[5] += capability.Get(5);
			m_Values[6] += capability.Get(6);
			m_Values[7] += capability.Get(7);
			m_Values[8] += capability.Get(8);
			m_Values[9] += capability.Get(9);
			m_Values[10] += capability.Get(10);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Add(CapabilitySbyte capability, int decay, bool isNotEnhance = false)
		{
			if (isNotEnhance)
			{
				for (int i = 0; i < 11; i++)
				{
					sbyte value = capability.Get(i);
					if (value != 0)
					{
						sbyte decayed;
						if (value < 1)
						{
							decayed = (sbyte)Mathf.Min(value + decay, 0);
						}
						else
						{
							decayed = (sbyte)Mathf.Max(value - decay, 0);
						}

						m_Values[i] += (sbyte)Mathf.Min(decayed, 0);
					}
				}
			}
			else
			{
				for (int j = 0; j < 11; j++)
				{
					sbyte value = capability.Get(j);
					if (value != 0)
					{
						sbyte decayed;
						if (value < 1)
						{
							decayed = (sbyte)Mathf.Min(value + decay, 0);
						}
						else
						{
							decayed = (sbyte)Mathf.Max(value - decay, 0);
						}

						m_Values[j] += decayed;
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear(int value = 0)
		{
			for (int i = 0; i < 11; i++)
			{
				m_Values[i] = value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clamp(int min, int max)
		{
			m_Values[0] = Mathf.Clamp(m_Values[0], min, max);
			m_Values[1] = Mathf.Clamp(m_Values[1], min, max);
			m_Values[2] = Mathf.Clamp(m_Values[2], min, max);
			m_Values[3] = Mathf.Clamp(m_Values[3], min, max);
			m_Values[4] = Mathf.Clamp(m_Values[4], min, max);
			m_Values[5] = Mathf.Clamp(m_Values[5], min, max);
			m_Values[6] = Mathf.Clamp(m_Values[6], min, max);
			m_Values[7] = Mathf.Clamp(m_Values[7], min, max);
			m_Values[8] = Mathf.Clamp(m_Values[8], min, max);
			m_Values[9] = Mathf.Clamp(m_Values[9], min, max);
			m_Values[10] = Mathf.Clamp(m_Values[10], min, max);
		}

		public UnitEnhanceValues()
		{
			m_Values = new int[11];
		}
	}
}
