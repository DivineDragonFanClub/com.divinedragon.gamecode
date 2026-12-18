using System.Runtime.CompilerServices;

namespace App
{
	public class BattleSide
	{
		public enum Type
		{
			None = -1,
			Offense,
			Defense,
			ChainOffense1,
			ChainOffense2,
			ChainOffense3,
			ChainOffense4,
			ChainOffense5,
			ChainOffense6,
			ChainOffense7,
			ChainOffense8,
			ChainOffense9,
			ChainOffense10,
			ChainOffense11,
			ChainOffense12,
			ChainOffense13,
			ChainOffense14,
			ChainOffense15,
			ChainOffense16,
			ChainOffense17,
			ChainOffense18,
			ChainOffense19,
			ChainOffense20,
			ChainOffense21,
			ChainOffense22,
			ChainOffense23,
			ChainOffense24,
			ChainDefense1,
			ChainDefense2,
			ChainDefense3,
			ChainDefense4
		}

		public class StructArray<T>
			where T : struct
		{
			private T[] m_Array;
			public T this[int i]
			{
				get
				{
					return m_Array[i];
				}

				set
				{
					m_Array[i] = value;
				}
			}

			public T this[Type type]
			{
				get
				{
					return m_Array[(int)type];
				}

				set
				{
					m_Array[(int)type] = value;
				}
			}

			protected StructArray()
			{
				m_Array = new T[30];
			}
		}

		public class ContainerArray<T>
			where T : class
		{
			private T[] m_Array;
			public T this[int i]
			{
				get
				{
					return m_Array[i];
				}

				set
				{
					m_Array[i] = value;
				}
			}

			public T this[Type type]
			{
				get
				{
					T[] array = m_Array;
					return array[(int)type];
				}

				set
				{
					this.m_Array[(int)type] = value;
				}
			}

			protected ContainerArray()
			{
				m_Array = new T[30];
				for (int i = 0; i < 30; i++)
				{
					m_Array[i] = null;
				}
			}
		}

		public class ShortArray : StructArray<short>
		{
			public ShortArray()
			{
				;
			}
		}

		public class SbyteArray : StructArray<sbyte>
		{
			public SbyteArray()
			{
				;
			}
		}

		public const int MainNum = 2;
		public const int ChainOffenseNum = 24;
		public const int ChainDefenseNum = 4;
		public const int Whole = 30;
		public const Type LinkOffense = Type.ChainOffense1;
		public const Type MainBegin = Type.Offense;
		public const Type MainEnd = Type.Defense;
		public const Type ChainOffenseMin = Type.ChainOffense1;
		public const Type ChainOffenseMax = Type.ChainOffense24;
		public const Type ChainDefenseMin = Type.ChainDefense1;
		public const Type ChainDefenseMax = Type.ChainDefense4;
		public const Type SupportBegin = Type.ChainOffense1;
		public const Type SupportEnd = Type.ChainDefense4;
		private static readonly Type[] Parents;
		private static readonly Type[] Reverses;
		private static readonly Type[] Stands;
		[MethodImpl((MethodImplOptions)256)]
		public static Type Parent(Type type)
		{
			return Parents[(int)type + 1];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Type Reverse(Type type)
		{
			return (Type)Reverse((int)type);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Reverse(int type)
		{
			return (int)Reverses[type + 1];
		}

		public BattleSide()
		{
		}
	}
}
