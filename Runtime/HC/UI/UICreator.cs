using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HC.UI
{
	public static class UICreator
	{

		public class UIResources
		{
			public Sprite standard;
			public Sprite background;
			public Sprite inputField;
			public Sprite knob;
			public Sprite checkmark;
			public Sprite dropdown;
			public Sprite mask;
			public Font font;
			public UIResources()
			{
			}
		}

		private const string kUILayerName = "UI";
		private const string kFontPath = "Arial.ttf";
		private static UIResources s_StandardResources;
		private const float kWidth = 160f;
		private const float kThickHeight = 30f;
		private const float kThinHeight = 20f;
		private static Vector2 s_ThickElementSize;
		private static Vector2 s_ThinElementSize;
		private static Vector2 s_ImageElementSize;
		private static Color s_DefaultSelectableColor;
		private static Color s_PanelColor;
		private static Color s_TextColor;
		private static int s_LoadCount;
		private static int s_LoadedCount;

		// Lost static initializers (cctor 0x7101A07380), same values as UnityEngine.UI.DefaultControls.
		static UICreator()
		{
			s_ThickElementSize = new Vector2(kWidth, kThickHeight);
			s_ThinElementSize = new Vector2(kWidth, kThinHeight);
			s_ImageElementSize = new Vector2(100f, 100f);
			s_DefaultSelectableColor = new Color(1f, 1f, 1f, 1f);
			s_PanelColor = new Color(1f, 1f, 1f, 0.392f);
			s_TextColor = new Color(50f / 255f, 50f / 255f, 50f / 255f, 1f);
		}
		public static void PreloadResources()
		{
			s_LoadCount = 0;
			s_LoadedCount = 0;
			s_StandardResources = new UIResources();
			s_StandardResources.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		}

		private static UIResources GetStandardResources()
		{
			return s_StandardResources;
		}

		private static GameObject CreateUIElementRoot(string name, Vector2 size)
		{
			GameObject gameObject = new GameObject(name);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.sizeDelta = size;
			return gameObject;
		}

		private static GameObject CreateUIObject(string name, GameObject parent)
		{
			GameObject go = new GameObject(name);
			go.AddComponent<RectTransform>();
			SetParentAndAlign(go, parent);
			return go;
		}

		private static void SetDefaultTextValues(Text lbl)
		{
			lbl.color = s_TextColor;
		}

		private static void SetDefaultColorTransitionValues(Selectable slider)
		{
			Color highlightedColor = new Color(0.882f, 0.882f, 0.882f);
			Color pressedColor = new Color(0.698f, 0.698f, 0.698f);
			Color disabledColor = new Color(0.521f, 0.521f, 0.521f);
		}

		private static void SetParentAndAlign(GameObject child, GameObject parent)
		{
			if (parent == null)
			{
				return;
			}

			child.transform.SetParent(parent.transform, false);
			SetLayerRecursively(child, parent.layer);
		}

		private static void SetLayerRecursively(GameObject go, int layer)
		{
			go.layer = layer;
			UnityEngine.Transform transform = go.transform;
			for (int index = 0; index < transform.childCount; index++)
			{
				SetLayerRecursively(transform.GetChild(index).gameObject, layer);
			}
		}

		public static Canvas CreateCanvas([Optional] GameObject parent, string name = "Canvas", string eventSystemName = "EventSystem")
		{
			GameObject gameObject = new GameObject(name);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			Canvas canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			gameObject.AddComponent<CanvasScaler>();
			gameObject.AddComponent<GraphicRaycaster>();
			CreateEventSystem(null, eventSystemName);
			if (gameObject.transform.parent as RectTransform)
			{
				RectTransform rectTransform = gameObject.transform as RectTransform;
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = Vector2.zero;
			}

			return canvas;
		}

		public static EventSystem CreateEventSystem([Optional] GameObject parent, string name = "EventSystem")
		{
			EventSystem eventSystem = null;
			EventSystem[] eventSystems = Object.FindObjectsOfType<EventSystem>();
			for (int i = 0; i < eventSystems.Length; i++)
			{
				if (eventSystems[i].name == name)
				{
					eventSystem = eventSystems[i];
					break;
				}
			}

			if (eventSystem == null)
			{
				GameObject gameObject = new GameObject(name);
				SetParentAndAlign(gameObject, parent);
				eventSystem = gameObject.AddComponent<EventSystem>();
				gameObject.AddComponent<StandaloneInputModule>();
			}

			return eventSystem;
		}

		public static Button CreateButton([Optional] GameObject parent, string name = "Button", string defaultLabel = "Button")
		{
			UIResources resources = GetStandardResources();
			GameObject root = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(root, parent);
			root.layer = LayerMask.NameToLayer("UI");
			GameObject textObject = new GameObject("Text");
			SetParentAndAlign(textObject, root);
			Image image = root.AddComponent<Image>();
			image.sprite = resources.standard;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			Button button = root.AddComponent<Button>();
			SetDefaultColorTransitionValues(button);
			Text text = textObject.AddComponent<Text>();
			text.text = defaultLabel;
			text.font = resources.font;
			text.alignment = TextAnchor.MiddleCenter;
			text.color = s_TextColor;
			RectTransform rectTransform = textObject.GetComponent<RectTransform>();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.sizeDelta = Vector2.zero;
			return button;
		}

		public static Text CreateText([Optional] GameObject parent, string name = "Text", string defaultLabel = "Text")
		{
			GameObject go = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(go, parent);
			go.layer = LayerMask.NameToLayer("UI");
			Text text = go.AddComponent<Text>();
			text.text = defaultLabel;
			SetDefaultTextValues(text);
#if UNITY_EDITOR || !UNITY_SWITCH
			// Viewer: the game's text widgets carry no font (CreateButton assigns one, CreateText does not), so the
			// SharedCanvas slider labels would be blank. Use the same builtin font as the buttons.
			if (text.font == null && s_StandardResources != null)
			{
				text.font = s_StandardResources.font;
			}
#endif
			return text;
		}

		public static Slider CreateSlider([Optional] GameObject parent, string name = "Slider")
		{
			UIResources resources = s_StandardResources;
			GameObject root = new GameObject(name);
			RectTransform rootRect = root.AddComponent<RectTransform>();
			rootRect.sizeDelta = s_ThinElementSize;
			SetParentAndAlign(root, parent);
			root.layer = LayerMask.NameToLayer("UI");
			GameObject background = CreateUIObject("Background", root);
			GameObject fillArea = CreateUIObject("\"Fill\" Area", root);
			GameObject fill = CreateUIObject("Fill", fillArea);
			GameObject handleArea = CreateUIObject("\"Handle\" Slide Area", root);
			GameObject handle = CreateUIObject("Handle", handleArea);
			Image backgroundImage = background.AddComponent<Image>();
			backgroundImage.sprite = resources.background;
			backgroundImage.type = Image.Type.Sliced;
			backgroundImage.color = s_DefaultSelectableColor;
			RectTransform backgroundRect = background.GetComponent<RectTransform>();
			backgroundRect.anchorMin = new Vector2(0f, 0.25f);
			backgroundRect.anchorMax = new Vector2(1f, 0.75f);
			backgroundRect.sizeDelta = new Vector2(0f, 0f);
			RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
			fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
			fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
			fillAreaRect.anchoredPosition = new Vector2(-5f, 0f);
			fillAreaRect.sizeDelta = new Vector2(-20f, 0f);
			Image fillImage = fill.AddComponent<Image>();
			fillImage.sprite = resources.standard;
			fillImage.type = Image.Type.Sliced;
			fillImage.color = s_DefaultSelectableColor;
			RectTransform fillRect = fill.GetComponent<RectTransform>();
			fillRect.sizeDelta = new Vector2(10f, 0f);
			RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
			handleAreaRect.sizeDelta = new Vector2(-20f, 0f);
			handleAreaRect.anchorMin = new Vector2(0f, 0f);
			handleAreaRect.anchorMax = new Vector2(1f, 1f);
			Image handleImage = handle.AddComponent<Image>();
			handleImage.sprite = resources.knob;
			handleImage.color = s_DefaultSelectableColor;
			RectTransform handleRect = handle.GetComponent<RectTransform>();
			handleRect.sizeDelta = new Vector2(20f, 0f);
			Slider slider = root.AddComponent<Slider>();
			slider.fillRect = fill.GetComponent<RectTransform>();
			slider.handleRect = handle.GetComponent<RectTransform>();
			slider.targetGraphic = handleImage;
			slider.direction = Slider.Direction.LeftToRight;
			SetDefaultColorTransitionValues(slider);
			return slider;
		}

		public static Toggle CreateToggle([Optional] GameObject parent, string name = "Toggle", string defaultLabel = "Toggle", bool isOn = true)
		{
			GameObject root = new GameObject(name);
			root.AddComponent<RectTransform>().sizeDelta = s_ThickElementSize;
			SetParentAndAlign(root, parent);
			root.layer = LayerMask.NameToLayer("UI");
			GameObject background = CreateUIObject("Background", root);
			GameObject checkmark = CreateUIObject("Checkmark", background);
			GameObject label = CreateUIObject("Label", root);
			Toggle toggle = root.AddComponent<Toggle>();
			toggle.isOn = isOn;
			Image backgroundImage = background.AddComponent<Image>();
			backgroundImage.sprite = s_StandardResources.standard;
			backgroundImage.type = Image.Type.Sliced;
			backgroundImage.color = s_DefaultSelectableColor;
			Image checkmarkImage = checkmark.AddComponent<Image>();
			checkmarkImage.sprite = s_StandardResources.checkmark;
			Text labelText = label.AddComponent<Text>();
			labelText.text = defaultLabel;
			labelText.font = s_StandardResources.font;
			labelText.color = s_TextColor;
			toggle.graphic = checkmarkImage;
			toggle.targetGraphic = backgroundImage;
			Color highlightedColor = new Color(0.882f, 0.882f, 0.882f);
			Color pressedColor = new Color(0.698f, 0.698f, 0.698f);
			Color selectedColor = new Color(0.521f, 0.521f, 0.521f);
			RectTransform backgroundRect = background.GetComponent<RectTransform>();
			backgroundRect.anchorMin = new Vector2(0f, 1f);
			backgroundRect.anchorMax = new Vector2(0f, 1f);
			backgroundRect.anchoredPosition = new Vector2(10f, -10f);
			backgroundRect.sizeDelta = new Vector2(20f, 20f);
			RectTransform checkmarkRect = checkmark.GetComponent<RectTransform>();
			checkmarkRect.anchorMin = new Vector2(0.5f, 0.5f);
			checkmarkRect.anchorMax = new Vector2(0.5f, 0.5f);
			checkmarkRect.anchoredPosition = Vector2.zero;
			checkmarkRect.sizeDelta = new Vector2(20f, 20f);
			RectTransform labelRect = label.GetComponent<RectTransform>();
			labelRect.anchorMin = new Vector2(0f, 0f);
			labelRect.anchorMax = new Vector2(1f, 1f);
			labelRect.offsetMin = new Vector2(23f, 1f);
			labelRect.offsetMax = new Vector2(-5f, -2f);
			return toggle;
		}
	}
}
