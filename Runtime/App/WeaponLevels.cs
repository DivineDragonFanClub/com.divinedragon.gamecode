namespace App
{
	public sealed class WeaponLevels
	{
		private sbyte[] m_Levels;
		public sbyte None
		{
			get
			{
				return m_Levels[0];
			}

			private set
			{
				m_Levels[0] = value;
			}
		}

		public sbyte Sword
		{
			get
			{
				return m_Levels[1];
			}

			private set
			{
				m_Levels[1] = value;
			}
		}

		public sbyte Lance
		{
			get
			{
				return m_Levels[2];
			}

			private set
			{
				m_Levels[2] = value;
			}
		}

		public sbyte Axe
		{
			get
			{
				return m_Levels[3];
			}

			private set
			{
				m_Levels[3] = value;
			}
		}

		public sbyte Bow
		{
			get
			{
				return m_Levels[4];
			}

			private set
			{
				m_Levels[4] = value;
			}
		}

		public sbyte Dagger
		{
			get
			{
				return m_Levels[5];
			}

			private set
			{
				m_Levels[5] = value;
			}
		}

		public sbyte Magic
		{
			get
			{
				return m_Levels[6];
			}

			private set
			{
				m_Levels[6] = value;
			}
		}

		public sbyte Rod
		{
			get
			{
				return m_Levels[7];
			}

			private set
			{
				m_Levels[7] = value;
			}
		}

		public sbyte Fist
		{
			get
			{
				return m_Levels[8];
			}

			private set
			{
				m_Levels[8] = value;
			}
		}

		public sbyte Special
		{
			get
			{
				return m_Levels[9];
			}

			private set
			{
				m_Levels[9] = value;
			}
		}

		public WeaponLevel.Kind this[ItemData.Kinds kind]
		{
			get
			{
				return (WeaponLevel.Kind)m_Levels[(int)kind];
			}

			set
			{
				m_Levels[(int)kind] = (sbyte)value;
			}
		}

		public void Clear()
		{
			None = 0;
			Sword = 0;
			Lance = 0;
			Axe = 0;
			Bow = 0;
			Dagger = 0;
			Magic = 0;
			Rod = 0;
			Fist = 0;
			Special = 0;
		}

		public void Copy(WeaponLevels src)
		{
			if (src == null)
			{
				return;
			}

			None = src.None;
			Sword = src.Sword;
			Lance = src.Lance;
			Axe = src.Axe;
			Bow = src.Bow;
			Dagger = src.Dagger;
			Magic = src.Magic;
			Rod = src.Rod;
			Fist = src.Fist;
			Special = src.Special;
		}

		public void Add(WeaponLevels levels)
		{
			None = (sbyte)UnityEngine.Mathf.Max(None, levels.None);
			Sword = (sbyte)UnityEngine.Mathf.Max(Sword, levels.Sword);
			Lance = (sbyte)UnityEngine.Mathf.Max(Lance, levels.Lance);
			Axe = (sbyte)UnityEngine.Mathf.Max(Axe, levels.Axe);
			Bow = (sbyte)UnityEngine.Mathf.Max(Bow, levels.Bow);
			Dagger = (sbyte)UnityEngine.Mathf.Max(Dagger, levels.Dagger);
			Magic = (sbyte)UnityEngine.Mathf.Max(Magic, levels.Magic);
			Rod = (sbyte)UnityEngine.Mathf.Max(Rod, levels.Rod);
			Fist = (sbyte)UnityEngine.Mathf.Max(Fist, levels.Fist);
			Special = (sbyte)UnityEngine.Mathf.Max(Special, levels.Special);
		}

		public WeaponLevels()
		{
			m_Levels = new sbyte[10];
		}
	}
}
