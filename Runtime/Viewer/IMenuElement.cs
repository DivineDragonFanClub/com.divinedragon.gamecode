using System;
using System.Collections.Generic;
using UnityEngine;

namespace Viewer
{
	internal abstract class IMenuElement
	{
		public enum DisplayType
		{
			Column,
			Selecter,
			Table,
			Color,
			CheckBox,
			Button,
			Header,
			Text,
			Slider,
			Axis
		}

		public virtual string Name { get; set; }
		protected virtual Color FontColor { get; set; }
		protected abstract DisplayType DispType { get; }
		public abstract float Height { get; }
		protected int Select { get; set; }
		protected bool SubSelect { get; set; }
		protected int LastSelect { get; set; }
		protected virtual bool HasCallback { get; }
		internal virtual string Value { get; set; }
		protected virtual float SliderMin { get; }
		private Vector2 Scroll { get; set; }

		private readonly int WindowSpace;
		protected virtual float SliderMax { get; }

		public virtual bool Up()
		{
			if (SubSelect)
			{
				return Items[Select].Up();
			}

			do
			{
				Select--;
				if (Select < 0)
				{
					Select = Items.Count - 1;
				}
			}
			while (Items[Select].DispType == DisplayType.Header);
			return true;
		}

		public virtual bool Down()
		{
			if (SubSelect)
			{
				return Items[Select].Down();
			}

			do
			{
				Select++;
				if (Items.Count <= Select)
				{
					Select = 0;
				}
			}
			while (Items[Select].DispType == (DisplayType)6);
			return true;
		}

		public virtual bool Right()
		{
			if (Items.Count == 0 || !SubSelect)
			{
				if (Items[Select].DispType != (IMenuElement.DisplayType)8)
				{
					return false;
				}
			}

			return Items[Select].Right();
		}

		public virtual bool Left()
		{
			if (Items.Count == 0 || !SubSelect)
			{
				if (Items[Select].DispType != (DisplayType)8)
				{
					return false;
				}
			}

			return Items[Select].Left();
		}

		public virtual void Tick()
		{
			if (Items.Count == 0)
			{
				return;
			}

			if (!SubSelect)
			{
				if (Items[Select].DispType != (DisplayType)8)
				{
					return;
				}
			}

			Items[Select].Tick();
		}

		public void PushA()
		{
			if (Items[Select].HasCallback)
			{
				Items[Select].Update();
				SubSelect = false;
				return;
			}

			if (SubSelect)
			{
				Items[Select].PushA();
				SubSelect = Items[Select].SubSelect;
				return;
			}

			Items[Select].LastSelect = Items[Select].Select;
			Update();
		}

		public void PushB()
		{
			IMenuElement menu;
			IMenuElement child = this;
			bool subSelect;
			do
			{
				menu = child;
				subSelect = menu.Items[menu.Select].SubSelect;
				child = menu.Items[menu.Select];
			}
			while (subSelect);
			child.Select = menu.Items[menu.Select].LastSelect;
			menu.SubSelect = false;
		}

		public Type GetActiveMenuType()
		{
			IMenuElement element = this;
			while (element.SubSelect)
			{
				element = element.Items[element.Select];
			}

			return element.GetType();
		}

		protected virtual void Update()
		{
		}

		protected virtual List<IMenuElement> Items { get; set; }

		public void Draw(int id, bool isForcus, int width = -1)
		{
			if (SubSelect)
			{
				Items[Select].Draw(id, isForcus, width);
				return;
			}

			if (width < 0)
			{
				width = UnityEngine.Screen.width / 3;
			}

			UnityEngine.Rect[] rects = new UnityEngine.Rect[2]
			{
				new UnityEngine.Rect(WindowSpace, WindowSpace, width, UnityEngine.Screen.height - WindowSpace * 2),
				new UnityEngine.Rect(UnityEngine.Screen.width - WindowSpace - width, WindowSpace, width, UnityEngine.Screen.height - WindowSpace * 2)
			};
			UnityEngine.GUI.backgroundColor = FontColor;
			UnityEngine.GUILayout.Window(id, rects[id], (int windowId) =>
			{
				float minY = 0f;
				float maxY = 0f;
				using (UnityEngine.GUILayout.ScrollViewScope scope = new UnityEngine.GUILayout.ScrollViewScope(Scroll, false, false))
				{
					DrawWindowImpl(isForcus, scope, width, out maxY, out minY);
					Scroll = scope.scrollPosition;
					if (scope.scrollPosition.y < minY)
					{
						Scroll = new UnityEngine.Vector2(0f, minY);
					}

					if (maxY < scope.scrollPosition.y)
					{
						Scroll = new UnityEngine.Vector2(0f, maxY);
					}
				}
#if UNITY_EDITOR || !UNITY_SWITCH
			}, Shown(Name));
#else
			}, Name);
#endif
		}

#if UNITY_EDITOR || !UNITY_SWITCH
		/// <summary>Editor hook (viewers package): an item row of the open menu was laid out at this rect (mouse control).</summary>
		internal static event System.Action<IMenuElement, int, Rect> ItemDrawn;

		/// <summary>Editor hook (viewers package): the mouse moved a slider row of the open menu to this value.</summary>
		internal static event System.Action<IMenuElement, int, float> SliderMoved;

		/// <summary>Viewer addition: turns a name into the text drawn for it (English preset names); the names themselves stay as the game's.</summary>
		internal System.Func<string, string> Translate { get; set; }

		private string Shown(string text) => Translate != null && !string.IsNullOrEmpty(text) ? Translate(text) : text;
#endif

		private void DrawWindowImpl(bool isForcus, GUILayout.ScrollViewScope svs, int windowWidth, out float wihdowTop, out float windowBottom)
		{
			int screenHeight = Screen.height;
			int windowSpace = WindowSpace;
			GUIStyle textAreaStyle = new GUIStyle(GUI.skin.textArea);
			textAreaStyle.fontSize = 24;
			GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
			labelStyle.fontSize = 24;
			GUIStyle smallLabelStyle = new GUIStyle(GUI.skin.label);
			smallLabelStyle.fontSize = 18;
			GUIStyle selectedValueStyle = new GUIStyle(GUI.skin.textArea);
			selectedValueStyle.fontSize = 18;
			selectedValueStyle.alignment = TextAnchor.LowerRight;
			GUIStyle valueStyle = new GUIStyle(GUI.skin.label);
			valueStyle.fontSize = 18;
			valueStyle.alignment = TextAnchor.LowerRight;
			GUIStyle selectedButtonStyle = new GUIStyle(GUI.skin.button);
			selectedButtonStyle.fontSize = 30;
			selectedButtonStyle.alignment = TextAnchor.MiddleCenter;
			selectedButtonStyle.fontStyle = FontStyle.Italic;
			GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
			buttonStyle.fontSize = 30;
			buttonStyle.alignment = TextAnchor.MiddleCenter;
			float top;
			float bottom;
			if (Items.Count < 1)
			{
				top = 0f;
				bottom = 0f;
			}
			else
			{
				int contentWidth = windowWidth - 60;
				float width = (float)(contentWidth / 2);
				float nameWidth = (float)(contentWidth / 3);
				float valueWidth = (float)(contentWidth * 2 / 3);
				top = 0f;
				bottom = top;
				int index = 0;
				do
				{
					bool selected = isForcus && index == Select;
					if ((int)DispType == 1)
					{
#if UNITY_EDITOR || !UNITY_SWITCH
						GUILayout.Label(Items[index].Shown(Items[index].Name), selected ? textAreaStyle : labelStyle, GUILayout.Width((float)contentWidth));
#else
						GUILayout.Label(Items[index].Name, selected ? textAreaStyle : labelStyle, GUILayout.Width((float)contentWidth));
#endif
					}
					else
					{
						switch ((int)Items[index].DispType)
						{
							case 4:
								using (new GUILayout.HorizontalScope(System.Array.Empty<GUILayoutOption>()))
								{
									GUILayout.Label(Items[index].Name, smallLabelStyle, GUILayout.Width(width));
									GUILayout.Label(Items[index].Value, selected ? selectedValueStyle : valueStyle, GUILayout.Width(width));
								}

								break;
							case 5:
								GUILayout.Label(Items[index].Name, selected ? selectedButtonStyle : buttonStyle, GUILayout.Width((float)contentWidth));
								break;
							case 6:
							case 7:
								GUILayout.Label(Items[index].Name, selected ? textAreaStyle : labelStyle, GUILayout.Width((float)contentWidth));
								break;
							case 8:
								using (new GUILayout.HorizontalScope(System.Array.Empty<GUILayoutOption>()))
								{
									GUI.color = Items[index].FontColor;
									if (GUI.color.a <= 0.5f)
									{
										GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, 0.5f);
									}

									GUILayout.Label(string.Format("{0}:{1}", Items[index].Name, Items[index].Value), selected ? textAreaStyle : labelStyle, GUILayout.Width(width));
									GUI.color = Color.white;
#if UNITY_EDITOR || !UNITY_SWITCH
									float shown = float.Parse(Items[index].Value);
									float moved = GUILayout.HorizontalSlider(shown, Items[index].SliderMin, Items[index].SliderMax, GUILayout.Width(width));
									if (moved != shown)
									{
										SliderMoved?.Invoke(this, index, moved);
									}
#else
									GUILayout.HorizontalSlider(float.Parse(Items[index].Value), Items[index].SliderMin, Items[index].SliderMax, GUILayout.Width(width));
#endif
								}

								break;
							default:
								using (new GUILayout.HorizontalScope(System.Array.Empty<GUILayoutOption>()))
								{
									string value = Items[index].Value;
									if (value.Contains("/"))
									{
										string[] parts = value.Split('/');
										value = parts[parts.Length - 1];
									}
#if UNITY_EDITOR || !UNITY_SWITCH
									value = Items[index].Shown(value);
#endif

									GUILayout.Label(Items[index].Name, labelStyle, GUILayout.Width(nameWidth));
									GUI.color = Items[index].FontColor;
									if (GUI.color.a <= 0.5f)
									{
										GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, 0.5f);
									}

									GUILayout.Label(value, selected ? textAreaStyle : labelStyle, GUILayout.Width(valueWidth));
									GUI.color = Color.white;
								}

								break;
						}
					}

#if UNITY_EDITOR || !UNITY_SWITCH
					ItemDrawn?.Invoke(this, index, GUILayoutUtility.GetLastRect());
#endif
					if (index <= Select)
					{
						float height = Items[index].Height;
						top = bottom;
						bottom += height;
					}

					index++;
				}
				while (index < Items.Count);
			}

			wihdowTop = top;
			windowBottom = bottom - (float)(screenHeight - windowSpace * 2 - 34);
		}

		// The decomp only had a "throw null" placeholder; body from the binary (Viewer.IMenuElement$$.ctor).
		protected IMenuElement()
		{
			FontColor = Color.white;
			WindowSpace = 20;
		}
	}
}
