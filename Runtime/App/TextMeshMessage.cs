using System;
using TMPro;
using UnityEngine;

namespace App
{
	public abstract class TextMeshMessage : MonoBehaviour
	{
		public enum Targets
		{
			Self,
			Children
		}

		public Targets m_Target;
		public string m_Label;
		public string m_File;
		public void Open()
		{
			if (string.IsNullOrEmpty(m_Label))
			{
				return;
			}

			if (!string.IsNullOrEmpty(m_File))
			{
				Mess.Load(m_File);
			}

			string text = Mess.Get(m_Label);
			if (!string.IsNullOrEmpty(text))
			{
				if (m_Target == Targets.Children)
				{
					TextMeshProUGUI[] componentsInChildren = GetComponentsInChildren<TextMeshProUGUI>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].text = text;
					}
				}
				else if (m_Target == Targets.Self)
				{
					TextMeshProUGUI component = GetComponent<TextMeshProUGUI>();
					if (component != null)
					{
						component.text = text;
					}
				}
			}

			if (!string.IsNullOrEmpty(m_File))
			{
				Mess.Free(m_File);
			}
		}

		private void OnEnable()
		{
			Open();
			Language.LangChanged += UpdateLangage;
		}

		private void OnDisable()
		{
			Language.LangChanged -= UpdateLangage;
		}

		private void UpdateLangage()
		{
			Open();
		}

		protected TextMeshMessage()
		{
		}
	}
}
