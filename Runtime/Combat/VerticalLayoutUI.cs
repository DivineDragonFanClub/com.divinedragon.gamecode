using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Combat
{
	internal class VerticalLayoutUI : IDisposable
	{
		public Color DefaultHighlightedColor = new Color(1f, 0.8f, 0.8f);
		public Color DefaultPressedColor = new Color(1f, 0.2f, 0.2f);
		public Color DefaultSelectedColor = new Color(1f, 0.5f, 0.5f);
		public TextAnchor DefaultTextAnchor = TextAnchor.MiddleLeft;
		public float DefaultWidgetWidth = 150f;
		public float DefaultWidgetHeight = -1f;
		public float DefaultItemMargin = 30f;
		public int DefaultFontSize = -1;
		public Color DefaultFontColor = Color.white;
		public bool UseTextOutline = true;
		private Vector3 m_InitialPosition;
		private Vector3 m_CurrentPosition;
		private Canvas m_Canvas;
		private bool m_bInitialSelected;
		public List<GameObject> m_Widgets;
		public VerticalLayoutUI(Canvas canvas, Vector3 anchor)
		{
			m_Canvas = canvas;
			m_InitialPosition = anchor;
			m_CurrentPosition = anchor;
			m_bInitialSelected = false;
			m_Widgets = new List<GameObject>();
		}

		public void Dispose()
		{
			if (m_Widgets == null)
			{
				return;
			}

			for (int i = m_Widgets.Count - 1; i >= 0; i--)
			{
				Kaneko.Destroy(m_Widgets[i]);
			}

			m_Widgets = null;
		}

		public Text Text(string text)
		{
			Text text2 = HC.UI.UICreator.CreateText(m_Canvas.gameObject, text, text);
			SetSize(text2, DefaultWidgetWidth, DefaultWidgetHeight);
			SetFontSize(text2, DefaultFontSize);
			SetTextColorAndOutline(text2, DefaultFontColor, UseTextOutline);
			text2.rectTransform.localPosition = m_CurrentPosition;
			text2.alignment = DefaultTextAnchor;
			SetPosition(text2, new Vector2(m_CurrentPosition.x, m_CurrentPosition.y));
			m_CurrentPosition.y -= DefaultItemMargin;
			m_Widgets.Add(text2.gameObject);
			return text2;
		}

		public Button Button(string text, [Optional] Action OnPressed)
		{
			Button button = HC.UI.UICreator.CreateButton(m_Canvas.gameObject, text, text);
			SetColors(button);
			SetSize(button, DefaultWidgetWidth, DefaultWidgetHeight);
			if (OnPressed != null)
			{
				button.OnClickAsObservable().Subscribe(delegate
				{
					OnPressed();
				});
			}

			SetPosition(button, new Vector2(m_CurrentPosition.x, m_CurrentPosition.y));
			m_CurrentPosition.y -= DefaultItemMargin;
			m_Widgets.Add(button.gameObject);
			return button;
		}

		public static Button MinimizeLeft(Button button)
		{
			Text componentInChildren = button.GetComponentInChildren<Text>();
			if (!(componentInChildren == null))
			{
				RectTransform component = button.GetComponent<RectTransform>();
				Vector2 sizeDelta = component.sizeDelta;
				Vector3 localPosition = component.localPosition;
				float num = componentInChildren.preferredWidth + 16f;
				SetSize(button, num, -1f);
				Vector3 localPosition2 = component.localPosition;
				SetPosition(button, new Vector2(localPosition.x + (sizeDelta.x - num) * -0.5f, localPosition2.y));
			}

			return button;
		}

		public Slider Slider(ReactiveProperty<float> property, float minValue, float maxValue, [Optional] Action<float> OnValueChanged)
		{
			Slider widget = HC.UI.UICreator.CreateSlider(m_Canvas.gameObject, "Slider");
			SetColors(widget);
			SetSize(widget, DefaultWidgetWidth, DefaultWidgetHeight);
			widget.minValue = minValue;
			widget.maxValue = maxValue;
			widget.value = property.Value;
			if (!m_bInitialSelected)
			{
				m_bInitialSelected = true;
				widget.Select();
			}

			widget.OnValueChangedAsObservable().Subscribe(delegate
			{
				if (widget.value != property.Value)
				{
					property.Value = widget.value;
					if (OnValueChanged != null)
					{
						OnValueChanged(widget.value);
					}
				}
			});
			property.Subscribe(delegate (float x)
			{
				if (widget.value != x)
				{
					widget.value = x;
				}
			});
			SetPosition(widget, new Vector2(m_CurrentPosition.x, m_CurrentPosition.y));
			m_CurrentPosition.y -= DefaultItemMargin;
			m_Widgets.Add(widget.gameObject);
			return widget;
		}

		public void Slider(string text, float textRatio, ReactiveProperty<float> property, float minValue, float maxValue, [Optional] Action<float> OnValueChanged)
		{
			Text widgetText = Text(MakeStr(text, property.Value));
			widgetText.alignment = TextAnchor.MiddleRight;
			m_CurrentPosition.y += DefaultItemMargin;
			Slider widgetSlider = Slider(property, minValue, maxValue, OnValueChanged);
			widgetSlider.OnValueChangedAsObservable().Subscribe(delegate
			{
				widgetText.text = MakeStr(text, widgetSlider.value);
			});
			float width = widgetText.rectTransform.rect.width;
			float num = (1f - textRatio) * width;
			SetRectTransformXW(widgetText, width * textRatio, num * -0.5f);
			SetRectTransformXW(widgetSlider, num, width * textRatio * 0.5f);
		}

		private static string MakeStr(string label, float value)
		{
			return StrOpe.i + label + ":" + value.ToString("F2");
		}

		public void Space(float space)
		{
			m_CurrentPosition.y -= space;
		}

		private static void SetRectTransformXW(Component com, float w, float x = 0f)
		{
			RectTransform component = com.GetComponent<RectTransform>();
			if (component == null)
			{
				return;
			}

			Vector2 sizeDelta = component.sizeDelta;
			sizeDelta.x = w;
			component.sizeDelta = sizeDelta;
			if (x != 0f)
			{
				Vector2 offsetMin = component.offsetMin;
				component.offsetMin = new Vector2(offsetMin.x + x, offsetMin.y);
				Vector2 offsetMax = component.offsetMax;
				component.offsetMax = new Vector2(offsetMax.x + x, offsetMax.y);
			}
		}

		private void SetColors(Selectable widget)
		{
			ColorBlock colors = widget.colors;
			colors.highlightedColor = DefaultHighlightedColor;
			colors.pressedColor = DefaultPressedColor;
			colors.selectedColor = DefaultSelectedColor;
			widget.colors = colors;
		}

		private void SetColors(Slider widget)
		{
			ColorBlock colors = widget.colors;
			colors.highlightedColor = DefaultPressedColor;
			colors.selectedColor = DefaultSelectedColor;
			widget.colors = colors;
		}

		private static void SetTextColorAndOutline(Text text, Color color, bool outline)
		{
			text.color = color;
			if (outline)
			{
				Outline outline2 = text.gameObject.AddComponent<Outline>();
				outline2.effectColor = Color.black;
				outline2.effectDistance = new Vector2(2f, 2f);
			}
		}

		private static void SetPosition(Component c, Vector2 v)
		{
			RectTransform component = c.GetComponent<RectTransform>();
			if (component != null)
			{
				component.localPosition = new Vector3(v.x, v.y, 0f);
			}
		}

		private static void SetSize(Component c, float width, float height)
		{
			RectTransform component = c.GetComponent<RectTransform>();
			if (component != null)
			{
				Vector2 sizeDelta = component.sizeDelta;
				if (!(width > 0f))
				{
					width = sizeDelta.x;
				}

				if (!(height > 0f))
				{
					height = sizeDelta.y;
				}

				component.sizeDelta = new Vector2(width, height);
			}
		}

		private static void SetFontSize(Text widget, int size = -1)
		{
			if (size > 0)
			{
				widget.resizeTextForBestFit = false;
				widget.fontSize = size;
				widget.verticalOverflow = VerticalWrapMode.Overflow;
			}
			else
			{
				widget.resizeTextForBestFit = true;
			}
		}
	}
}
