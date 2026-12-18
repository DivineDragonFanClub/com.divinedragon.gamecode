
namespace App
{
	public abstract class PokeInspector : MapInspector
	{
		private int m_MaxHp;
		private string m_HpLabel;

		public override int MaxHp
		{
			get
			{
				return m_MaxHp;
			}
		}

		public override int Hp
		{
			get
			{
				if (m_HpLabel == null)
				{
					return 0;
				}

				return SingletonClass<GameUserData>.Instance.Variable.GetNumber(m_HpLabel);
			}

			set
			{
				if (m_HpLabel != null)
				{
					SingletonClass<GameUserData>.Instance.Variable.Set(m_HpLabel, value);
				}
			}
		}

		public abstract string GetLabel();
		public abstract int GetRange();
	}
}
