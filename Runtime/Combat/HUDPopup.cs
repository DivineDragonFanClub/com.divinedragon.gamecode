using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Combat
{
	public class HUDPopup : MonoBehaviour
	{
		private RectTransform m_RectTransform;
		private Vector3 m_WorldPos;
		private Vector2 m_Offset2D;
		private void Update()
		{
			if (transform.childCount != 0)
			{
				App.TextMeshAnimation animation = transform.GetComponentInChildren<App.TextMeshAnimation>();
				if (!(animation == null))
				{
					int width = Screen.width;
					int height = Screen.height;
					float offsetX = m_Offset2D.x;
					float offsetY = m_Offset2D.y;
					RectTransform rectTransform = m_RectTransform;
					Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, m_WorldPos);
					Vector3 position;
					position.x = offsetX * (float)width / 1920f + screenPoint.x;
					position.y = offsetY * (float)height / 1080f + screenPoint.y;
					position.z = 0f;
					rectTransform.position = position;
					return;
				}
			}

			gameObject.Destroy();
		}

		public HUDPopup SetWorldPosition(in Vector3 worldPos)
		{
			m_RectTransform = GetComponent<RectTransform>();
			m_WorldPos = worldPos;
			Update();
			return this;
		}

		public HUDPopup SetWorldPositionAndDisplayNumber(in Vector3 worldPos, int value)
		{
			m_RectTransform = GetComponent<RectTransform>();
			m_WorldPos = worldPos;
			Update();
			return SetText(value);
		}

		public HUDPopup Set2DOffset(float offsetX, float offsetY)
		{
			m_Offset2D.x = offsetX;
			m_Offset2D.y = offsetY;
			return this;
		}

		public HUDPopup SetText(string text)
		{
			TextMeshProUGUI[] components = GetComponentsInChildren<TextMeshProUGUI>();
			foreach (TextMeshProUGUI component in components)
			{
				component.text = text;
			}

			return this;
		}

		public HUDPopup SetText(int value)
		{
			string text = value.ToString();
			TextMeshProUGUI[] components = GetComponentsInChildren<TextMeshProUGUI>();
			foreach (TextMeshProUGUI component in components)
			{
				component.text = text;
			}

			return this;
		}

		public string GetText()
		{
			TextMeshProUGUI component = GetComponentInChildren<TextMeshProUGUI>();
			if (component)
			{
				return component.text;
			}

			return "";
		}

		public HUDPopup SetTextColor(Color color)
		{
			TextMeshProUGUI[] components = GetComponentsInChildren<TextMeshProUGUI>();
			foreach (TextMeshProUGUI component in components)
			{
				component.color = color;
			}

			return this;
		}

		public HUDPopup SetImage(string name, Sprite sprite)
		{
			Transform child = App.Ut.FindChildTransform(transform, name);
			if (child != null)
			{
				Image image = child.GetComponent<Image>();
				if (image != null)
				{
					image.sprite = sprite;
				}
			}

			return this;
		}

		public HUDPopup()
		{
		}
	}
}
