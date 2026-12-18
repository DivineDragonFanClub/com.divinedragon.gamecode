using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class InterpolatorTime
	{
		protected float m_Time;
		protected float m_Tick;
		protected Curve.Type m_Type;
		protected int m_Num;
		protected bool m_IsFirst;
		protected bool m_IsDirty;
		public float Time
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Time;
			}
		}

		public bool IsFirst
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_IsFirst;
			}
		}

		public bool IsStability
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Tick == m_Time;
			}
		}

		public bool IsRunning
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Tick != m_Time;
			}
		}

		public InterpolatorTime(Curve.Type type = Curve.Type.Linear, int num = 0)
		{
			m_Type = type;
			m_Num = num;
			m_Time = 0f;
			m_Tick = 0f;
			m_IsFirst = true;
			m_IsDirty = false;
		}

		public void SetCurve(Curve.Type type)
		{
			m_Type = type;
		}

		public float GetRate()
		{
			if (0f < m_Time)
			{
				return m_Tick / m_Time;
			}

			return 0f;
		}

		protected void SetTime(float time)
		{
			if (m_IsFirst)
			{
				time = 0f;
			}

			m_Tick = 0f;
			m_IsDirty = true;
			m_IsFirst = false;
			m_Time = time;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Tick(bool isFadeSkip = true)
		{
			bool isDirty = m_IsDirty;
			m_IsDirty = false;
			if (m_Tick < m_Time)
			{
				if (isFadeSkip && Fade.IsFadeOut())
				{
					m_Tick = m_Time;
					return true;
				}

				m_Tick = Mathf.Min(m_Tick + GameTime.TimeScale * (float)GameTime.VsyncFixedCount * 0.0167f, m_Time);
				return true;
			}

			return isDirty;
		}
	}
}
