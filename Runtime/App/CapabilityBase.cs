using System;
using System.Runtime.CompilerServices;

namespace App
{
	public abstract class CapabilityBase<T> : CapabilityDefinition, IDisposable
	{
		private const int Version = 0;
		private T[] m_Data;
		public T this[int i]
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[i];
			}

			set
			{
				m_Data[i] = value;
			}
		}

		public T Hp
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[0];
			}

			set
			{
				m_Data[0] = value;
			}
		}

		public T Str
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[1];
			}

			set
			{
				m_Data[1] = value;
			}
		}

		public T Tech
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[2];
			}

			set
			{
				m_Data[2] = value;
			}
		}

		public T Quick
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[3];
			}

			set
			{
				m_Data[3] = value;
			}
		}

		public T Luck
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[4];
			}

			set
			{
				m_Data[4] = value;
			}
		}

		public T Def
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[5];
			}

			set
			{
				m_Data[5] = value;
			}
		}

		public T Magic
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[6];
			}

			set
			{
				m_Data[6] = value;
			}
		}

		public T Mdef
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[7];
			}

			set
			{
				m_Data[7] = value;
			}
		}

		public T Phys
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[8];
			}

			set
			{
				m_Data[8] = value;
			}
		}

		public T Sight
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[9];
			}

			set
			{
				m_Data[9] = value;
			}
		}

		public T Move
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Data[10];
			}

			set
			{
				m_Data[10] = value;
			}
		}

		protected CapabilityBase(T value)
		{
			m_Data = new T[11];
			for (int i = 0; i < m_Data.Length; i++)
			{
				m_Data[i] = value;
			}
		}

		public void Set(int i, T v)
		{
			m_Data[i] = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public T Get(int i)
		{
			return m_Data[i];
		}

		public void Dispose()
		{
		}

		public void AddTech(T v)
		{
			Add(2, v);
		}

		public void AddQuick(T v)
		{
			Add(3, v);
		}

		public void AddDef(T v)
		{
			Add(5, v);
		}

		public void AddMdef(T v)
		{
			Add(7, v);
		}

		public void Add(CapabilityBase<T> v)
		{
			Add(0, v.Get(0));
			Add(1, v.Get(1));
			Add(2, v.Get(2));
			Add(3, v.Get(3));
			Add(4, v.Get(4));
			Add(5, v.Get(5));
			Add(6, v.Get(6));
			Add(7, v.Get(7));
			Add(8, v.Get(8));
			Add(9, v.Get(9));
			Add(10, v.Get(10));
		}

		public void Clear()
		{
			for (int i = 0; i < m_Data.Length; i++)
			{
				m_Data[i] = default(T);
			}
		}

		public abstract void Add(int i, T v);

		public abstract bool IsZero();
		protected abstract void WriteToStream(Stream stream, T v);
		protected abstract T ReadFromStream(Stream stream);
	}
}
