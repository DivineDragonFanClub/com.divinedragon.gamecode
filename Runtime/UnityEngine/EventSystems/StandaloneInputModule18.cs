namespace UnityEngine.EventSystems
{
	public class StandaloneInputModule18 : PointerInputModule
	{

		private float m_PrevActionTime;
		private Vector2 m_LastMoveVector;
		private int m_ConsecutiveMoveCount;
		private Vector2 m_LastMousePosition;
		private Vector2 m_MousePosition;
		private GameObject m_CurrentFocusedGameObject;
		[SerializeField]
		private string m_HorizontalAxis;
		[SerializeField]
		private string m_VerticalAxis;
		[SerializeField]
		private string m_SubmitButton;
		[SerializeField]
		private string m_CancelButton;
		[SerializeField]
		private float m_InputActionsPerSecond;
		[SerializeField]
		private float m_RepeatDelay;
		[SerializeField]
		private bool m_ForceModuleActive;

		protected StandaloneInputModule18()
		{
		}

		private bool ShouldIgnoreEventsOnNoFocus()
		{
			return (uint)UnityEngine.SystemInfo.operatingSystemFamily - 1 < 3;
		}

		public override void UpdateModule()
		{
			if (!eventSystem.isFocused && ShouldIgnoreEventsOnNoFocus())
			{
				return;
			}

			m_LastMousePosition = m_MousePosition;
			m_MousePosition = input.mousePosition;
		}

		public override bool IsModuleSupported()
		{
			if (!m_ForceModuleActive)
			{
				if (!input.mousePresent)
				{
					return input.touchSupported;
				}
			}

			return true;
		}

		public override bool ShouldActivateModule()
		{
			if (!base.ShouldActivateModule())
			{
				return false;
			}

			bool shouldActivate = m_ForceModuleActive;
			shouldActivate |= A();
			shouldActivate |= B();
			shouldActivate |= !UnityEngine.Mathf.Approximately(X(), 0f);
			shouldActivate |= !UnityEngine.Mathf.Approximately(Y(), 0f);
			shouldActivate |= (m_MousePosition - m_LastMousePosition).sqrMagnitude > 0f;
			shouldActivate |= input.GetMouseButtonDown(0);
			if (input.touchCount > 0)
			{
				shouldActivate = true;
			}

			return shouldActivate;
		}

		public override void ActivateModule()
		{
			if (!eventSystem.isFocused && SystemInfo.operatingSystemFamily != UnityEngine.OperatingSystemFamily.Other)
			{
				return;
			}

			base.ActivateModule();
			m_MousePosition = input.mousePosition;
			m_LastMousePosition = input.mousePosition;
			GameObject toSelect = eventSystem.currentSelectedGameObject;
			if (toSelect == null)
			{
				toSelect = eventSystem.firstSelectedGameObject;
			}

			eventSystem.SetSelectedGameObject(toSelect, GetBaseEventData());
		}

		public override void DeactivateModule()
		{
			base.DeactivateModule();
			ClearSelection();
		}

		public override void Process()
		{
			if (!eventSystem.isFocused && ShouldIgnoreEventsOnNoFocus())
				return;
			bool usedEvent = SendUpdateEventToSelectedObject();
			if (eventSystem.sendNavigationEvents)
			{
				if (!usedEvent)
					usedEvent |= SendMoveEventToSelectedObject();
				if (!usedEvent)
					SendSubmitEventToSelectedObject();
			}

			if (!ProcessTouchEvents() && input.mousePresent)
				ProcessMouseEvent(0);
		}

		private bool ProcessTouchEvents()
		{
			for (int i = 0; i < input.touchCount; i++)
			{
				Touch touch = input.GetTouch(i);
				if (touch.type == TouchType.Indirect)
					continue;
				bool pressed;
				bool released;
				PointerEventData pointerEvent = GetTouchPointerEventData(touch, out pressed, out released);
				ProcessTouchPress(pointerEvent, pressed, released);
				if (!released)
				{
					ProcessMove(pointerEvent);
					ProcessDrag(pointerEvent);
				}
				else
				{
					RemovePointerData(pointerEvent);
				}
			}

			return input.touchCount > 0;
		}

		protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
		{
			var currentOverGo = pointerEvent.pointerCurrentRaycast.gameObject;
			if (pressed)
			{
				pointerEvent.eligibleForClick = true;
				pointerEvent.delta = UnityEngine.Vector2.zero;
				pointerEvent.dragging = false;
				pointerEvent.useDragThreshold = true;
				pointerEvent.pressPosition = pointerEvent.position;
				pointerEvent.pointerPressRaycast = pointerEvent.pointerCurrentRaycast;
				DeselectIfSelectionChanged(currentOverGo, pointerEvent);
				if (pointerEvent.pointerEnter != currentOverGo)
				{
					HandlePointerExitAndEnter(pointerEvent, currentOverGo);
					pointerEvent.pointerEnter = currentOverGo;
				}

				var newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.pointerDownHandler);
				if (newPressed == null)
					newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
				float time = Time.unscaledTime;
				if (newPressed == pointerEvent.lastPress)
				{
					float diffTime = time - pointerEvent.clickTime;
					if (diffTime < 0.3f)
						++pointerEvent.clickCount;
					else
						pointerEvent.clickCount = 1;
					pointerEvent.clickTime = time;
				}
				else
				{
					pointerEvent.clickCount = 1;
				}

				pointerEvent.pointerPress = newPressed;
				pointerEvent.rawPointerPress = currentOverGo;
				pointerEvent.clickTime = time;
				pointerEvent.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);
				if (pointerEvent.pointerDrag != null)
					ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.initializePotentialDrag);
			}

			if (released)
			{
				ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerUpHandler);
				var pointerUpHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
				if (pointerEvent.pointerPress == pointerUpHandler && pointerEvent.eligibleForClick)
				{
					ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerClickHandler);
				}
				else if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
				{
					ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.dropHandler);
				}

				pointerEvent.eligibleForClick = false;
				pointerEvent.pointerPress = null;
				pointerEvent.rawPointerPress = null;
				if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
					ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.endDragHandler);
				pointerEvent.dragging = false;
				pointerEvent.pointerDrag = null;
				ExecuteEvents.ExecuteHierarchy(pointerEvent.pointerEnter, pointerEvent, ExecuteEvents.pointerExitHandler);
				pointerEvent.pointerEnter = null;
			}
		}

		protected bool SendSubmitEventToSelectedObject()
		{
			if (eventSystem.currentSelectedGameObject == null)
			{
				return false;
			}

			BaseEventData baseEventData = GetBaseEventData();
			if (A())
			{
				ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.submitHandler);
			}

			if (B())
			{
				ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.cancelHandler);
			}

			return baseEventData.used;
		}

		protected bool SendMoveEventToSelectedObject()
		{
			float time = UnityEngine.Time.unscaledTime;
			UnityEngine.Vector2 movement = UnityEngine.Vector2.zero;
			movement.x = X();
			movement.y = Y();
			if (UnityEngine.Mathf.Approximately(movement.x, 0f) && UnityEngine.Mathf.Approximately(movement.y, 0f))
			{
				m_ConsecutiveMoveCount = 0;
				return false;
			}

			bool allowAxisEvent = !input.GetButtonDown(m_HorizontalAxis) && !input.GetButtonDown(m_VerticalAxis);
			float dot = movement.x * m_LastMoveVector.x + movement.y * m_LastMoveVector.y;
			bool similarDir = dot > 0f;
			if (allowAxisEvent)
			{
				if (similarDir && m_ConsecutiveMoveCount == 1)
				{
					if (time <= m_PrevActionTime + m_RepeatDelay)
						return false;
				}
				else
				{
					if (time <= m_PrevActionTime + 1f / m_InputActionsPerSecond)
						return false;
				}
			}

			AxisEventData axisEventData = GetAxisEventData(movement.x, movement.y, 0.6f);
			if (axisEventData.moveDir != MoveDirection.None)
			{
				ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, axisEventData, ExecuteEvents.moveHandler);
				if (similarDir)
					m_ConsecutiveMoveCount++;
				else
					m_ConsecutiveMoveCount = 1;
				m_PrevActionTime = time;
				m_LastMoveVector = movement;
			}
			else
			{
				m_ConsecutiveMoveCount = 0;
			}

			return axisEventData.used;
		}

		protected void ProcessMouseEvent(int id)
		{
			var mouseData = GetMousePointerEventData(id);
			var leftButtonData = mouseData.GetButtonState(PointerEventData.InputButton.Left).eventData;
			m_CurrentFocusedGameObject = leftButtonData.buttonData.pointerCurrentRaycast.gameObject;
			ProcessMousePress(leftButtonData);
			ProcessMove(leftButtonData.buttonData);
			ProcessDrag(leftButtonData.buttonData);
			ProcessMousePress(mouseData.GetButtonState(PointerEventData.InputButton.Right).eventData);
			ProcessDrag(mouseData.GetButtonState(PointerEventData.InputButton.Right).eventData.buttonData);
			ProcessMousePress(mouseData.GetButtonState(PointerEventData.InputButton.Middle).eventData);
			ProcessDrag(mouseData.GetButtonState(PointerEventData.InputButton.Middle).eventData.buttonData);
			if (!UnityEngine.Mathf.Approximately(leftButtonData.buttonData.scrollDelta.sqrMagnitude, 0.0f))
			{
				var scrollHandler = ExecuteEvents.GetEventHandler<IScrollHandler>(leftButtonData.buttonData.pointerCurrentRaycast.gameObject);
				ExecuteEvents.ExecuteHierarchy(scrollHandler, leftButtonData.buttonData, ExecuteEvents.scrollHandler);
			}
		}

		protected bool SendUpdateEventToSelectedObject()
		{
			if (eventSystem.currentSelectedGameObject == null)
			{
				return false;
			}

			BaseEventData baseEventData = GetBaseEventData();
			ExecuteEvents.Execute<IUpdateSelectedHandler>(eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.updateSelectedHandler);
			return baseEventData.used;
		}

		protected void ProcessMousePress(MouseButtonEventData data)
		{
			PointerEventData pointerEventData = data.buttonData;
			GameObject currentOverGo = pointerEventData.pointerCurrentRaycast.gameObject;
			if (data.PressedThisFrame())
			{
				pointerEventData.eligibleForClick = true;
				pointerEventData.delta = UnityEngine.Vector2.zero;
				pointerEventData.pressPosition = pointerEventData.position;
				pointerEventData.pointerPressRaycast = pointerEventData.pointerCurrentRaycast;
				pointerEventData.useDragThreshold = true;
				pointerEventData.dragging = false;
				DeselectIfSelectionChanged(currentOverGo, pointerEventData);
				GameObject newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEventData, ExecuteEvents.pointerDownHandler);
				if (newPressed == null)
				{
					newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
				}

				float time = Time.unscaledTime;
				if (newPressed == pointerEventData.lastPress)
				{
					if (0.3f <= time - pointerEventData.clickTime)
					{
						pointerEventData.clickCount = 1;
					}
					else
					{
						pointerEventData.clickCount = pointerEventData.clickCount + 1;
					}

					pointerEventData.clickTime = time;
				}
				else
				{
					pointerEventData.clickCount = 1;
				}

				pointerEventData.pointerPress = newPressed;
				pointerEventData.rawPointerPress = currentOverGo;
				pointerEventData.clickTime = time;
				pointerEventData.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);
				if (pointerEventData.pointerDrag != null)
				{
					ExecuteEvents.Execute(pointerEventData.pointerDrag, pointerEventData, ExecuteEvents.initializePotentialDrag);
				}
			}

			if (!data.ReleasedThisFrame())
			{
				return;
			}

			ExecuteEvents.Execute(pointerEventData.pointerPress, pointerEventData, ExecuteEvents.pointerUpHandler);
			GameObject pointerUpHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
			if (pointerEventData.pointerPress == pointerUpHandler && pointerEventData.eligibleForClick)
			{
				ExecuteEvents.Execute(pointerEventData.pointerPress, pointerEventData, ExecuteEvents.pointerClickHandler);
			}
			else if (pointerEventData.pointerDrag != null && pointerEventData.dragging)
			{
				ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEventData, ExecuteEvents.dropHandler);
			}

			pointerEventData.eligibleForClick = false;
			pointerEventData.pointerPress = null;
			pointerEventData.rawPointerPress = null;
			if (pointerEventData.pointerDrag != null && pointerEventData.dragging)
			{
				ExecuteEvents.Execute(pointerEventData.pointerDrag, pointerEventData, ExecuteEvents.endDragHandler);
			}

			pointerEventData.dragging = false;
			pointerEventData.pointerDrag = null;
			if (currentOverGo != pointerEventData.pointerEnter)
			{
				HandlePointerExitAndEnter(pointerEventData, null);
				HandlePointerExitAndEnter(pointerEventData, currentOverGo);
			}
		}

		private static bool A()
		{
			return App.SingletonClass<App.Pad>.Instance != null && App.Pad.IsTrigger(App.Pad.A);
		}

		private static bool B()
		{
			return App.SingletonClass<App.Pad>.Instance != null && App.Pad.IsTrigger(App.Pad.B);
		}

		private static float X()
		{
			if (App.Pad.IsButton(App.Pad.Left))
			{
				return -1f;
			}

			float value = 0f;
			if (App.Pad.IsButton(App.Pad.Right))
			{
				value = 1f;
			}

			return value;
		}

		private static float Y()
		{
			if (App.Pad.IsButton(App.Pad.Up))
			{
				return 1f;
			}

			float value = 0f;
			if (App.Pad.IsButton(App.Pad.Down))
			{
				value = -1f;
			}

			return value;
		}
	}
}
