using System;
using System.Runtime.InteropServices;

namespace Viewer
{
	internal class MenuSlider : IMenuElement
	{
		protected override bool HasCallback { get; }
		private Action<string, float> Callback { get; }
		internal float InnerValue { get; set; }
		internal float IncrementValue { get; set; }
		protected override float SliderMin { get; }
		protected override float SliderMax { get; }
		private bool IsLoop { get; }

		private int m_LastChangeFrame;
		private int m_ChangeFrame;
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
				return DisplayType.Slider;
			}
		}

		internal override string Value
		{
			get
			{
				if (IncrementValue < 1f)
				{
					return string.Format("{0:0.00}", InnerValue);
				}

				return ((int)InnerValue).ToString();
			}

			set
			{
				InnerValue = float.Parse(value);
			}
		}

		public MenuSlider(string name, float inc, float min, float max, [Optional] Action<string, float> callback, bool isLoop = false)
		{
			HasCallback = true;
			Name = name;
			Callback = callback;
			InnerValue = 0f;
			IncrementValue = inc;
			SliderMin = min;
			SliderMax = max;
			IsLoop = isLoop;
		}

		public override void Tick()
		{
			if (m_LastChangeFrame == m_ChangeFrame)
			{
				m_ChangeFrame = 0;
			}
			else
			{
				m_LastChangeFrame = m_ChangeFrame;
				if (Callback != null)
				{
					Callback(Name, InnerValue);
				}
			}
		}

		public override bool Right()
		{
			int frame = m_ChangeFrame;
			m_ChangeFrame = frame + 1;
			float step = 1f;
			if (frame != 0)
			{
				if (m_ChangeFrame <= 10)
				{
					return true;
				}

				float large = 10f;
				if (m_ChangeFrame > 89)
				{
					large = 100f;
				}

				if (m_ChangeFrame > 29)
				{
					step = large;
				}
			}

			InnerValue += step * IncrementValue;
			if (InnerValue > SliderMax)
			{
				if (IsLoop)
				{
					InnerValue += SliderMin - SliderMax;
				}
				else
				{
					InnerValue = SliderMax;
				}
			}

			return true;
		}

		public override bool Left()
		{
			int frame = m_ChangeFrame;
			m_ChangeFrame = frame + 1;
			if (frame == 0 || m_ChangeFrame > 10)
			{
				float step = 1f;
				if (m_ChangeFrame > 29)
				{
					step = 10f;
				}

				InnerValue -= step * IncrementValue;
				if (InnerValue < SliderMin)
				{
					if (IsLoop)
					{
						InnerValue += SliderMax - SliderMin;
					}
					else
					{
						InnerValue = SliderMin;
					}
				}
			}

			return true;
		}
	}
}
