namespace App
{
	public class UnitEdit
	{
		private const int Version = 2;
		public const int MinMonth = 1;
		public const int MaxMonth = 12;
		public const int MinDay = 1;
		public const int MaxDay = 31;
		private string m_Name;
		private string m_MorphName;
		private Gender m_Gender;
		private Language.Langs m_Language;
		private byte m_BirthMonth;
		private byte m_BirthDay;
		public Gender Gender
		{
			get
			{
				return m_Gender;
			}

			set
			{
				m_Gender = value;
			}
		}

		public bool IsEnable()
		{
			return m_Gender != Gender.None;
		}

		public string GetName()
		{
			if (string.IsNullOrEmpty(m_Name))
			{
				return Mess.ReplaceStr_DefaultHeroName;
			}

			return m_Name;
		}

		public string GetName(bool isMorph)
		{
			if (isMorph)
			{
				if (string.IsNullOrEmpty(m_MorphName))
				{
					return Mess.ReplaceStr_DefaultMorphName;
				}

				return m_MorphName;
			}

			if (string.IsNullOrEmpty(m_Name))
			{
				return Mess.ReplaceStr_DefaultHeroName;
			}

			return m_Name;
		}

		public void Clear()
		{
			m_Name = null;
			m_MorphName = null;
			m_Gender = Gender.None;
			m_Language = Language.Langs.JP_Japanese;
			m_BirthMonth = 1;
			m_BirthDay = 1;
		}

		public void CopyFrom(UnitEdit src)
		{
			if (src != null)
			{
				m_Name = src.m_Name;
				m_Gender = src.m_Gender;
				m_Language = src.m_Language;
				m_BirthMonth = src.m_BirthMonth;
				m_BirthDay = src.m_BirthDay;
				m_MorphName = src.m_MorphName;
			}
		}

		public UnitEdit()
		{
			m_BirthMonth = 1;
			m_BirthDay = 1;
		}
	}
}
