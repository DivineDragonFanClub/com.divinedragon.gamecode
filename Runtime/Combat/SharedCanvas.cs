using UnityEngine;

namespace Combat
{
	public class SharedCanvas : MonoBehaviour
	{
		private static SharedCanvas s_this;
		private Canvas m_Canvas;
		private EditorPrefs_Bool m_bShown;
		public static SharedCanvas Instance
		{
			get
			{
				return s_this;
			}
		}

		public static Canvas Canvas
		{
			get
			{
				if ((object)s_this != null)
				{
					return s_this.GetCanvas();
				}

				return null;
			}
		}

		public static bool IsShown
		{
			get
			{
				if (s_this == null || s_this.m_Canvas == null)
				{
					return false;
				}

				return s_this.m_Canvas.isActiveAndEnabled;
			}
		}

		private Canvas GetCanvas()
		{
			if (m_Canvas == null)
			{
				m_Canvas = HC.UI.UICreator.CreateCanvas(null, "SharedCanvas", "EventSystem");
				m_Canvas.gameObject.SetActive(m_bShown.Value);
			}

			return m_Canvas;
		}

		private void Awake()
		{
			ReplaceInputModule();
			s_this = this;
		}

		private void OnDestroy()
		{
			if (m_Canvas != null && m_Canvas.gameObject != null)
			{
				Kaneko.Destroy(m_Canvas.gameObject);
			}

			s_this = null;
		}

		public void ForceDestroyCanvas()
		{
			if (m_Canvas != null && m_Canvas.gameObject != null)
			{
				m_Canvas.name = "del";
				Kaneko.Destroy(m_Canvas.gameObject);
				m_Canvas = null;
			}
		}

		public static bool ReplaceInputModule()
		{
			UnityEngine.EventSystems.EventSystem eventSystem = UnityEngine.Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
			if (eventSystem == null)
			{
				return false;
			}

			if (!(eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule18>() != null))
			{
				UnityEngine.EventSystems.StandaloneInputModule component = eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
				if (component)
				{
					Kaneko.DestroyComponent(component);
				}

				eventSystem.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule18>();
			}

			return true;
		}

		public void Show(bool v)
		{
			m_bShown.Value = v;
			Canvas canvas = s_this?.GetCanvas();
			canvas.gameObject.SetActive(v);
			if (v)
			{
				Reconnect();
			}
		}

		private void Reconnect()
		{
			UnityEngine.UI.Selectable[] selectables = m_Canvas.GetComponentsInChildren<UnityEngine.UI.Selectable>();
			if (selectables == null || selectables.Length < 2)
			{
				return;
			}

			UnityEngine.UI.Navigation navigation = default(UnityEngine.UI.Navigation);
			UnityEngine.UI.Navigation navigation2 = default(UnityEngine.UI.Navigation);
			for (int i = 0; i < selectables.Length; i++)
			{
				UnityEngine.UI.Selectable selectable = selectables[i];
				if (i != 0)
				{
					navigation = selectable.navigation;
					navigation.mode = UnityEngine.UI.Navigation.Mode.Explicit;
					navigation.selectOnUp = selectables[i - 1];
					selectable.navigation = navigation;
				}

				if (i < selectables.Length - 1)
				{
					navigation2 = selectable.navigation;
					navigation2.mode = UnityEngine.UI.Navigation.Mode.Explicit;
					navigation2.selectOnDown = selectables[i + 1];
					selectable.navigation = navigation2;
				}
			}

			selectables[1].Select();
			selectables[0].Select();
		}

		public void ClearCanvas()
		{
			Canvas canvas = null;
			if ((object)s_this != null)
			{
				canvas = s_this.GetCanvas();
			}

			int childCount = canvas.transform.childCount;
			for (int i = childCount - 1; i >= 0; i--)
			{
				Canvas current = null;
				if ((object)s_this != null)
				{
					current = s_this.GetCanvas();
				}

				current.transform.GetChild(i).gameObject.Destroy();
			}
		}

		public static int FromLeft(int margin)
		{
			return margin - Screen.width / 2;
		}

		public static int FromRight(int margin)
		{
			return Screen.width / 2 - margin;
		}

		public static int FromTop(int margin)
		{
			return Screen.height / 2 - margin;
		}

		public static int FromBottom(int margin)
		{
			return margin - Screen.height / 2;
		}

		public static float X(float value, float div = 32f)
		{
			return (float)Screen.width * value / div - (float)(Screen.width / 2);
		}

		public static float Y(float value, float div = 18f)
		{
			return (float)(-Screen.height) * value / div + (float)(Screen.height / 2);
		}

		public static Vector2 XY(int x, int y)
		{
			Vector2 result = default(Vector2);
			result.x = (float)x * (float)Screen.width * 0.03125f - (float)(Screen.width / 2);
			result.y = (float)y * (float)(-Screen.height) / 18f + (float)(Screen.height / 2);
			return result;
		}

		public SharedCanvas()
		{
#if UNITY_EDITOR || !UNITY_SWITCH
			m_bShown = new EditorPrefs_Bool("Iron19.SharedCanvasShown", true); // viewer: shown by default (game: false)
#else
			m_bShown = new EditorPrefs_Bool("Iron19.SharedCanvasShown", false);
#endif
		}
	}
}
