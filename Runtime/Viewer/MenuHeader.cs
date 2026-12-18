namespace Viewer
{
	internal class MenuHeader : IMenuElement
	{
		private readonly bool m_Selectable;
		private readonly string m_Name;
		public override float Height
		{
			get
			{
				return 37f;
			}
		}

		protected override DisplayType DispType
		{
			get
			{
				return m_Selectable ? DisplayType.Text : DisplayType.Header;
			}
		}

		protected override bool HasCallback
		{
			get
			{
				return true;
			}
		}

		public override string Name
		{
			get
			{
				string first = "";
				string second = m_Name;
				if (m_Selectable)
				{
					first = m_Name;
					second = " >>";
				}

				return first + second;
			}
		}

		protected override void Update()
		{
		}

		public MenuHeader(string name, bool selectable = false)
		{
			m_Selectable = selectable;
			m_Name = name;
		}
	}
}
