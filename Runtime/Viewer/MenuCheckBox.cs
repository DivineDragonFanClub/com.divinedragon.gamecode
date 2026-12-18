using System;
using System.Runtime.InteropServices;

namespace Viewer
{
	internal class MenuCheckBox : IMenuElement
	{
		private Action<int> Callback { get; set; }
		private int InnerValue { get; set; }
		private string[] DispValue { get; }
		protected override bool HasCallback { get; } = true;

		internal override string Value
		{
			get
			{
				return DispValue[InnerValue];
			}

			set
			{
				for (int i = 0; i < DispValue.Length; i++)
				{
					if (DispValue[i] == value)
					{
						InnerValue = i;
						return;
					}
				}
			}
		}

		public override float Height
		{
			get
			{
				return 30f;
			}
		}

		protected override DisplayType DispType
		{
			get
			{
				return DisplayType.CheckBox;
			}
		}

		public MenuCheckBox(string name, int defaultValue, [Optional] Action<int> callback, [Optional] string[] dispVal)
		{
			DispValue = dispVal ?? new string[2]
			{
				"OFF",
				"ON"
			};
			Name = name;
			Callback = callback;
			InnerValue = defaultValue;
		}

		protected override void Update()
		{
			InnerValue = (InnerValue + 1) % DispValue.Length;
			if (Callback != null)
			{
				Callback(InnerValue);
			}
		}
	}
}
