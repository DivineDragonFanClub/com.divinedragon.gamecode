using UnityEngine;

namespace App
{
	public class GameParam : StructData<GameParam>
	{
		public class Holder
		{
			private string m_Name;
			private GameParam m_Param;
			public Holder(string name)
			{
				m_Name = name;
				m_Param = null;
			}

			public int GetInt()
			{
				if (m_Param == null)
				{
					m_Param = StructData<GameParam>.TryGet(m_Name);
					if (m_Param == null)
					{
						return 0;
					}
				}

				return (int)m_Param.Value;
			}

			public float GetFloat()
			{
				if (m_Param == null)
				{
					m_Param = StructData<GameParam>.TryGet(m_Name);
					if (m_Param == null)
					{
						return 0f;
					}
				}

				return m_Param.Value;
			}

			public bool GetBool()
			{
				if (m_Param == null)
				{
					m_Param = StructData<GameParam>.TryGet(m_Name);
					if (m_Param == null)
					{
						return false;
					}
				}

				return m_Param.Value != 0f;
			}
		}

		public string Name { get; private set; }
		public string English { get; private set; }
		public float Value { get; private set; }
		public float Min { get; private set; }
		public float Max { get; private set; }
		public float Step { get; private set; }
		public string Enum { get; private set; }
		private float Initial { get; set; }

		public static void Load()
		{
			StructData<GameParam>.Load("Params", "パラメータ", null);
		}

		public override void OnBuild()
		{
			Initial = Value;
		}

		public static int GetInt(string name)
		{
			if (StructTemplate<GameParam>.IsExist())
			{
				GameParam param = StructData<GameParam>.TryGet(name);
				if (param != null)
				{
					return (int)param.Value;
				}

				return 0;
			}

			return 0;
		}

		public static float GetFloat(string name)
		{
			float result = 0f;
			if (StructTemplate<GameParam>.IsExist())
			{
				GameParam param = StructData<GameParam>.TryGet(name);
				if (param != null)
				{
					result = param.Value;
				}
			}

			return result;
		}

		public GameParam()
		{
			;
		}
	}
}
