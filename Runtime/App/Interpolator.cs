using System.Runtime.CompilerServices;

namespace App
{
	public abstract class Interpolator<T> : InterpolatorTime where T : struct
	{
		protected T m_Prev;
		protected T m_Next;
		public virtual T Value
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return default(T);
			}
		}

		public T Prev
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Prev;
			}

			set
			{
				m_Prev = value;
			}
		}

		public T Next
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Next;
			}

			set
			{
				m_Next = value;
			}
		}

		public T Goal
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (m_Tick == m_Time)
				{
					return Value;
				}

				return m_Next;
			}
		}

		protected Interpolator(Curve.Type type, int num) : base(type, num)
		{
		}

		protected abstract bool IsEqual(T a, T b);
		public virtual bool Set(T value, float time = 0f)
		{
			if (!m_IsFirst)
			{
				if (IsEqual(Next, value) && m_Time <= time)
				{
					return false;
				}

				m_Prev = Value;
				m_Next = value;
			}
			else
			{
				m_Prev = value;
				m_Next = value;
				time = 0f;
			}

			SetTime(time);
			return true;
		}

		public static implicit operator T(Interpolator<T> v)
		{
			return v.Value;
		}
	}
}
