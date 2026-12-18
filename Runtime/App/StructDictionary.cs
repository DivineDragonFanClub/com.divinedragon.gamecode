using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class StructDictionary<T>
		where T : StructBase
	{
		protected List<string> m_keyList;
		protected Dictionary<string, int> m_indexKey;
		protected Dictionary<int, int> m_hashKey;

		public void Clear()
		{
			m_keyList.Clear();
			m_indexKey.Clear();
			m_hashKey.Clear();
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetIndex(string key)
		{
			int value = 0;
			if (string.IsNullOrEmpty(key))
			{
				return -1;
			}

			if (!m_indexKey.TryGetValue(key, out value))
			{
				value = -1;
			}

			return value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetIndexFromHash(int hash)
		{
			int value = 0;
			if (!m_hashKey.TryGetValue(hash, out value))
			{
				value = -1;
			}

			return value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsExist()
		{
			return m_indexKey.Count != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsExist(string key)
		{
			return m_indexKey.ContainsKey(key);
		}

		[MethodImpl((MethodImplOptions)256)]
		private static string Prefixless(string key)
		{
			if (key.Length > 3 && key[1] == 'I' && key[2] == 'D' && key[3] == '_')
			{
				return key.Substring(4, key.Length - 4);
			}

			return null;
		}

		public void Add(string key, int index, int hash)
		{
			string format;
			string typeName;
			if (m_indexKey.ContainsKey(key))
			{
				typeName = typeof(T).Name;
				format = "キーが重複しています({0}, {1})";
			}
			else
			{
				m_keyList.Add(key);
				m_indexKey.Add(key, index);
				if (hash == 0)
				{
					typeName = typeof(T).Name;
					format = "ハッシュキーが不正です({0}, {1})";
				}
				else if (!m_hashKey.ContainsKey(hash))
				{
					m_hashKey.Add(hash, index);
					string text = Prefixless(key);
					if (!string.IsNullOrEmpty(text))
					{
						m_indexKey.Add(text, index);
					}

					return;
				}
				else
				{
					typeName = typeof(T).Name;
					format = "ハッシュキーが重複しています({0}, {1})";
				}
			}

			throw new System.Exception(string.Format(format, key, typeName));
		}

		public StructDictionary()
		{
			m_keyList = new List<string>();
			m_indexKey = new Dictionary<string, int>();
			m_hashKey = new Dictionary<int, int>();
		}
	}
}
