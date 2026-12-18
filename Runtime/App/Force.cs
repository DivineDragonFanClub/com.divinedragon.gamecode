using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class Force
	{
		public enum Type
		{
			Player = 0,
			Enemy = 1,
			Ally = 2,
			Absent = 3,
			Dead = 4,
			Lost = 5,
			Temporary = 6,
			Empty = 7,
			Num = 8,
			F1st = 0,
			F2nd = 1,
			F3rd = 2,
			MapNum = 3,
			UsedNum = 7
		}

		private Unit m_Head;
		private Unit m_Tail;
		private Type m_Type;
		public Unit First
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Head;
			}

			set
			{
				m_Head = value;
			}
		}

		public Type ForceType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Type;
			}
		}

		public void Initialize(Type type)
		{
			m_Head = null;
			m_Tail = null;
			m_Type = type;
		}

		public void JoinLast(Unit unit)
		{
			unit.Force = this;
			if (m_Tail == null)
			{
				m_Head = unit;
			}
			else
			{
				m_Tail.Next = unit;
				unit.Prev = m_Tail;
			}

			m_Tail = unit;
		}

		public Unit GetUnitFromPerson(PersonData person)
		{
			for (Unit unit = m_Head; unit != null; unit = unit.Next)
			{
				if (unit.Person == person && !unit.GetStatus().Test(Unit.Status.Summon | Unit.Status.Vision | Unit.Status.Guest))
				{
					return unit;
				}
			}

			return null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool IsOnMap(Unit unit)
		{
			if (unit == null)
			{
				return false;
			}

			Force force = unit.Force;
			if (force == null)
			{
				return false;
			}

			return ((uint)force.m_Type & 31u) < 3u;
		}

		public Force()
		{
		}
	}
}
