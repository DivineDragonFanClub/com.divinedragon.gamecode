using System;
using UnityEngine;

namespace Viewer
{
	internal class MenuColorPicker : IMenuElement
	{
		private Action<string, Color> Callback { get; }
		protected override Color FontColor { get; set; }

		protected override DisplayType DispType
		{
			get
			{
				return DisplayType.Color;
			}
		}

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
				return string.Format("R{0},G{1},B{2}", (int)(FontColor.r * 255f), (int)(FontColor.g * 255f), (int)(FontColor.b * 255f));
			}

			set
			{
				var matches = System.Text.RegularExpressions.Regex.Matches(value, "[0-9\\.]+");
				FontColor = new Color(float.Parse(matches[0].Value), float.Parse(matches[1].Value), float.Parse(matches[2].Value), float.Parse(matches[3].Value));
				((MenuSlider)Items[0]).InnerValue = (int)(FontColor.r * 255f);
				((MenuSlider)Items[1]).InnerValue = (int)(FontColor.g * 255f);
				((MenuSlider)Items[2]).InnerValue = (int)(FontColor.b * 255f);
				((MenuSlider)Items[3]).InnerValue = (int)(FontColor.a * 255f);
			}
		}

		public MenuColorPicker(string name, Action<string, Color> callback)
		{
			Name = name;
			FontColor = Color.red;
			Callback = callback;
			System.Collections.Generic.List<IMenuElement> items = new System.Collections.Generic.List<IMenuElement>();
			items.Add(new MenuSlider("R", 1f, 0f, 255f, null));
			items.Add(new MenuSlider("G", 1f, 0f, 255f, null));
			items.Add(new MenuSlider("B", 1f, 0f, 255f, null));
			items.Add(new MenuSlider("A", 1f, 0f, 255f, null));
			Items = items;
		}

		public override void Tick()
		{
			Items[Select].Tick();
			FontColor = new Color(((MenuSlider)Items[0]).InnerValue / 255f, ((MenuSlider)Items[1]).InnerValue / 255f, ((MenuSlider)Items[2]).InnerValue / 255f, ((MenuSlider)Items[3]).InnerValue / 255f);
			if (Callback != null)
			{
				Callback(Name, FontColor);
			}
		}

		public override bool Right()
		{
			return Items[Select].Right();
		}

		public override bool Left()
		{
			return Items[Select].Left();
		}
	}
}
