using System.Collections.Generic;

namespace Viewer
{
	internal class ViewerSetting : IMenuElement
	{
		protected override DisplayType DispType { get; }

		public override float Height
		{
			get
			{
				throw new System.NotImplementedException();
			}
		}

		public ViewerSetting(DisplayType type, string name, List<IMenuElement> menuItems)
		{
			this.DispType = type;
			Name = name;
			Items = menuItems;
		}

		protected override void Update()
		{
			SubSelect = true;
		}

		public void Apply(string name, string value)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				if (Items[i].Name == name)
				{
					Items[i].Value = value;
					return;
				}
			}
		}

		public string GetValue(string name)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				if (Items[i].Name == name)
				{
					return Items[i].Value;
				}
			}

			return string.Empty;
		}
	}
}
