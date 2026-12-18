using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class GameVariable
	{
		public struct Value
		{
			public int Number;
			public string String;
			public Value(int num)
			{
				Number = num;
				String = null;
			}

			public override string ToString()
			{
				if (String != null)
				{
					return String;
				}

				return Number.ToString();
			}
		}

		private const byte Type_Number = 0;
		private const byte Type_String = 1;
		private const int Version = 0;
		private const int VersionForOnline = 0;
		private int m_Capacity;
		private Dictionary<string, Value> m_Dictionary;
		private HashSet<string> m_Rewindable;
		private List<string> m_Monitors;

		public GameVariable(int capacity)
		{
			m_Dictionary = new Dictionary<string, Value>(capacity);
			m_Rewindable = new HashSet<string>();
			m_Monitors = new List<string>(capacity);
			m_Capacity = capacity;
		}

		public bool Entry(string key, int num = 0)
		{
			bool result = !m_Dictionary.ContainsKey(key);
			if (result)
			{
				EntryImpl(key, new Value(num), true);
			}

			return result;
		}

		private void EntryImpl(string key, Value value, bool rewindable)
		{
			if (rewindable)
			{
				m_Rewindable.Add(key);
				MapHistory.Variable(key);
			}

			m_Dictionary.Add(key, value);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetNumber(string key)
		{
			Value value;
			if (!m_Dictionary.TryGetValue(key, out value))
			{
				return 0;
			}

			return value.Number;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool GetBool(string key)
		{
			Value value;
			return m_Dictionary.TryGetValue(key, out value) && value.Number != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public string GetString(string key)
		{
			Value value;
			if (!m_Dictionary.TryGetValue(key, out value))
			{
				return null;
			}

			return value.String;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(string key, bool enable)
		{
			if (enable)
			{
				if (!m_Dictionary.ContainsKey(key))
				{
					return;
				}

				if (m_Rewindable.Contains(key))
				{
					MapHistory.Variable(key);
				}

				Value value = m_Dictionary[key];
				value = new Value(1);
				m_Dictionary[key] = value;
			}
			else
			{
				if (!m_Dictionary.ContainsKey(key))
				{
					return;
				}

				if (m_Rewindable.Contains(key))
				{
					MapHistory.Variable(key);
				}

				Value value = m_Dictionary[key];
				value = new Value(0);
				m_Dictionary[key] = value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(string key, int num)
		{
			if (m_Dictionary.ContainsKey(key))
			{
				if (m_Rewindable.Contains(key))
				{
					MapHistory.Variable(key);
				}

				Value value = m_Dictionary[key];
				value = new Value(num);
				m_Dictionary[key] = value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetNumber(string key, int num)
		{
			if (m_Dictionary.ContainsKey(key))
			{
				if (m_Rewindable.Contains(key))
				{
					MapHistory.Variable(key);
				}

				Value value = m_Dictionary[key];
				value = new Value(num);
				m_Dictionary[key] = value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsExist(string key)
		{
			return m_Dictionary.ContainsKey(key);
		}
	}
}
