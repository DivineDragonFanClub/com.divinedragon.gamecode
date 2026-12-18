using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class Random
	{
		public enum Type
		{
			System,
			Game,
			Spot,
			Hub,
			HubItem,
			KillBonus,
			Combat,
			Num
		}

		private static Random[] s_Rand;
		private RandomSeed m_Seed;
		public static Random System
		{
			get
			{
				return s_Rand[(int)Type.System];
			}
		}

		public static Random Game
		{
			get
			{
				return s_Rand[(int)Type.Game];
			}
		}

		public static Random Combat
		{
			get
			{
				return s_Rand[(int)Type.Combat];
			}
		}

		public Vector3 insideUnitSphere
		{
			get
			{
				float y = GetF01() * 360f;
				float x = Mathf.Asin(GetF01() * 2f - 1f) * 180f / 3.1415927f;
				Quaternion rotation = Quaternion.Euler(new Vector3(x, y, 0f));
				Vector3 direction = rotation * Vector3.forward;
				return direction * Mathf.Pow(GetF01(), 0.33333334f);
			}
		}

		public Vector2 insideUnitCircle
		{
			get
			{
				float radius = GetF01();
				float angle = GetF01() * 3.1415927f;
				angle += angle;
				return new Vector2(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle));
			}
		}

		public static void InitializeAll()
		{
			s_Rand = new Random[7];
			s_Rand[(int)Type.System] = new Random();
			s_Rand[(int)Type.Game] = new Random();
			s_Rand[(int)Type.Spot] = new Random();
			s_Rand[(int)Type.Hub] = new Random();
			s_Rand[(int)Type.HubItem] = new Random();
			s_Rand[(int)Type.KillBonus] = new Random();
			s_Rand[(int)Type.Combat] = new Random();
			s_Rand[(int)Type.System].Initialize();
			s_Rand[(int)Type.Game].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
			s_Rand[(int)Type.Spot].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
			s_Rand[(int)Type.Hub].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
			s_Rand[(int)Type.HubItem].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
			s_Rand[(int)Type.KillBonus].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
			s_Rand[(int)Type.Combat].Initialize((uint)(s_Rand[(int)Type.System].GetValue() / 13 * 7));
		}

		public Random()
		{
			Initialize();
		}

		public void Initialize()
		{
			m_Seed.Initialize();
			Spin(20);
		}

		public void Initialize(uint v)
		{
			m_Seed.Initialize(v);
			Spin(20);
		}

		public Random Spin(int count)
		{
			if (0 < count)
			{
				uint seed1 = m_Seed.Seed1;
				uint seed2 = m_Seed.Seed2;
				uint seed3 = m_Seed.Seed3;
				uint seed4 = m_Seed.Seed4;
				do
				{
					uint t = seed1 ^ (seed1 << 11);
					uint next = t ^ (t >> 8) ^ seed4 ^ (seed4 >> 19);
					seed1 = seed2;
					seed2 = seed3;
					seed3 = seed4;
					seed4 = next;
					count--;
				}
				while (count != 0);
				m_Seed.Seed1 = seed1;
				m_Seed.Seed2 = seed2;
				m_Seed.Seed3 = seed3;
				m_Seed.Seed4 = seed4;
			}

			return this;
		}

		public int GetValue()
		{
			uint seed1 = m_Seed.Seed1;
			seed1 = seed1 ^ (seed1 << 11);
			m_Seed.Seed1 = m_Seed.Seed2;
			uint seed4 = m_Seed.Seed4;
			seed1 = seed1 ^ (seed1 >> 8) ^ seed4 ^ (seed4 >> 19);
			m_Seed.Seed2 = m_Seed.Seed3;
			m_Seed.Seed3 = seed4;
			m_Seed.Seed4 = seed1;
			return (int)(seed1 & 0x7fffffff);
		}

		public float GetF01()
		{
			uint v = m_Seed.Seed1;
			m_Seed.Seed1 = m_Seed.Seed2;
			uint s3 = m_Seed.Seed3;
			uint s4 = m_Seed.Seed4;
			v = v ^ (v << 11);
			v = v ^ (v >> 8) ^ s4 ^ (s4 >> 19);
			m_Seed.Seed2 = s3;
			m_Seed.Seed3 = s4;
			m_Seed.Seed4 = v;
			uint bits = (v >> 8) | 0x3f800000u;
			unsafe
			{
				return *(float*)&bits - 1f;
			}
		}

		public int GetValue(int num)
		{
			return GetValue() % num;
		}

		public int GetMinMax(int min, int max)
		{
			return GetValue() % (max - min + 1) + min;
		}

		public float GetMinMax(float min, float max)
		{
			uint v = m_Seed.Seed1;
			m_Seed.Seed1 = m_Seed.Seed2;
			uint s3 = m_Seed.Seed3;
			uint s4 = m_Seed.Seed4;
			v = v ^ (v << 11);
			v = v ^ (v >> 8) ^ s4 ^ (s4 >> 19);
			m_Seed.Seed2 = s3;
			m_Seed.Seed3 = s4;
			m_Seed.Seed4 = v;
			uint bits = (v >> 8) | 0x3f800000u;
			unsafe
			{
				return (*(float*)&bits - 1f) * (max - min) + min;
			}
		}

		public bool IsProbability100(float percent)
		{
			if (0f < percent)
			{
				int value = m_Seed.GetValue();
				return (float)(value % 100000) < percent * 1000f;
			}

			return false;
		}

		public int GetIndex(int[] ratioTable)
		{
			int total = 0;
			for (int i = 0; i < ratioTable.Length; i++)
			{
				total += ratioTable[i] * 100;
			}

			if (0 < total)
			{
				int value = GetValue() % total;
				for (int i = 0; i < ratioTable.Length; i++)
				{
					if (ratioTable[i] != 0)
					{
						value -= ratioTable[i] * 100;
						if (value < 0)
						{
							return i;
						}
					}
				}
			}

			return -1;
		}
	}
}
