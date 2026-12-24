using System;
using System.Runtime.InteropServices;

namespace Viewer
{
	internal class MenuSelectBox : IMenuElement
	{
		// Initializer lost by the decomp (the binary's constructor stores 1 before calling the base constructor).
		protected override DisplayType DispType { get; } = DisplayType.Selecter;

		public override float Height
		{
			get
			{
				return Value.Length / 18 * 37 + 37;
			}
		}

		internal override string Value
		{
			get
			{
				if (Select < Items.Count)
				{
					return Items[Select].Name;
				}

				return string.Empty;
			}

			set
			{
				if (value == null)
				{
					return;
				}

				string text = value;
				if (value.Contains("/"))
				{
					text = value.Split('/')[0];
				}

				for (int i = 0; i < Items.Count; i++)
				{
					if (Items[i].Name == text)
					{
						Select = i;
						LastSelect = i;
						if (value.Contains("/"))
						{
							Items[i].Value = value.Substring(text.Length + 1);
						}

						return;
					}
				}
			}
		}

		public MenuSelectBox(string name, string[] choice, [Optional] Action<string> callback)
		{
			if (name.Contains("/"))
			{
				// The binary takes the second-to-last segment (submenus are named with a trailing slash, "個人/");
				// the decomp's parts[Length - 1] gave every group an empty label, so "個人/リュール女" never matched.
				string[] parts = name.Split('/');
				Name = parts[parts.Length - 2];
			}
			else
			{
				Name = name;
				name = string.Empty;
			}

			Items = new System.Collections.Generic.List<IMenuElement>();
			System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> groups = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();
			for (int i = 0; i < choice.Length; i++)
			{
				string item = choice[i];
				if (item.Contains("/"))
				{
					string prefix = item.Split('/')[0] + "/";
					string rest = item.Substring(prefix.Length);
					string key = name + prefix;
					if (!groups.ContainsKey(key))
					{
						groups.Add(key, new System.Collections.Generic.List<string>());
					}

					groups[key].Add(rest);
				}
				else
				{
					Items.Add(new MenuFunction(item, callback, name + item));
				}
			}

			foreach (System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>> group in groups)
			{
				Items.Add(new MenuSelectBox(group.Key, group.Value.ToArray(), callback));
			}
		}

#if UNITY_EDITOR || !UNITY_SWITCH
		/// <summary>Viewer addition: draws the choices under this box through <paramref name="translate"/>; the box's own name stays as it is.</summary>
		internal MenuSelectBox Translated(Func<string, string> translate)
		{
			if (translate == null)
				return this;
			TranslateItems(translate);
			string own = Name;
			Translate = text => text == own ? text : translate(text);
			return this;
		}

		private void TranslateItems(Func<string, string> translate)
		{
			foreach (IMenuElement item in Items)
			{
				item.Translate = translate;
				(item as MenuSelectBox)?.TranslateItems(translate);
			}
		}
#endif

		public override bool Left()
		{
			return true;
		}

		public override bool Right()
		{
			return true;
		}

		protected override void Update()
		{
			SubSelect = true;
		}
	}
}
