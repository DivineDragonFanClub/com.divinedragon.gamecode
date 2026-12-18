using System;
using System.Collections.Generic;

namespace App
{
	public class GodInheritedSkills
	{
		private const int Version = 2;
		private HashSet<int> m_Sids;

		public void Clear()
		{
			m_Sids.Clear();
		}

		public GodInheritedSkills()
		{
			m_Sids = new HashSet<int>();
		}
	}
}
