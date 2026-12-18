using System;

namespace Viewer
{
	internal class MenuAxisFloat : IMenuElement
	{
		// Initializers lost by the decomp (the binary's constructor stores both before calling the base constructor).
		protected override DisplayType DispType { get; } = DisplayType.Selecter;
		private Func<string, float[], float[]> Callback { get; }
		private float[] Axis { get; set; }
		private float IncrementValue { get; set; }

		private int m_LastChangeFrame = 1;
		private int m_ChangeFrame;
		private int m_Diff;
		public override float Height
		{
			get
			{
				return 37f;
			}
		}

		internal override string Value
		{
			get
			{
				return AxisToString(Axis);
			}

			set
			{
				Axis = StringToAxis(value);
			}
		}

		public static float[] StringToAxis(string axisStr)
		{
			System.Text.RegularExpressions.MatchCollection matches = System.Text.RegularExpressions.Regex.Matches(axisStr, "[0-9]+");
			return new float[2]
			{
				float.Parse(matches[0].Value),
				float.Parse(matches[1].Value)
			};
		}

		public static string AxisToString(float[] axis)
		{
			return string.Format("X:{0:0.00}, Z:{1:0.00}", axis[0], axis[1]);
		}

		public MenuAxisFloat(string name, Func<string, float[], float[]> callback, float[] defaultAxis, float diff)
		{
			Name = name;
			Callback = callback;
			Axis = defaultAxis;
			IncrementValue = diff;
			System.Collections.Generic.List<IMenuElement> items = new System.Collections.Generic.List<IMenuElement>();
			items.Add(new MenuHeader(Value));
			Items = items;
		}

		public override void Tick()
		{
			if (m_LastChangeFrame != m_ChangeFrame)
			{
				m_LastChangeFrame = m_ChangeFrame;
				int diff = 1;
				if (m_ChangeFrame != 1)
				{
					if (m_ChangeFrame < 11)
					{
						m_Diff = 0;
						return;
					}

					diff = 10;
					if (m_ChangeFrame < 31)
					{
						diff = 1;
					}
				}

				m_Diff = diff;
				System.Collections.Generic.List<IMenuElement> items = new System.Collections.Generic.List<IMenuElement>();
				items.Add(new MenuHeader(Value));
				Items = items;
				Axis = Callback(Name, Axis);
				return;
			}

			m_LastChangeFrame = 0;
			m_ChangeFrame = 0;
			m_Diff = 1;
		}

		public override bool Up()
		{
			m_ChangeFrame++;
			Axis[1] += IncrementValue * m_Diff;
			return true;
		}

		public override bool Down()
		{
			m_ChangeFrame++;
			Axis[1] -= IncrementValue * m_Diff;
			return true;
		}

		public override bool Right()
		{
			m_ChangeFrame++;
			Axis[0] += IncrementValue * m_Diff;
			return true;
		}

		public override bool Left()
		{
			m_ChangeFrame++;
			Axis[0] -= IncrementValue * m_Diff;
			return true;
		}
	}
}
