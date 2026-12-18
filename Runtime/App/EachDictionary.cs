using System.Collections.Generic;

namespace App
{
	public class EachDictionary<TKey, TValue>
		where TValue : class
	{
		private Dictionary<TKey, Dictionary<TKey, TValue>> m_Dictionary;

		public bool TryGetValue(TKey keyA, TKey keyB, out TValue data)
		{
			Dictionary<TKey, TValue> value;
			if (!m_Dictionary.TryGetValue(keyA, out value))
			{
				data = null;
				return false;
			}

			return value.TryGetValue(keyB, out data);
		}
	}
}
