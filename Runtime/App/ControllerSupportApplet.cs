using UnityEngine.Switch;
using nn.hid;

namespace App
{
	public class ControllerSupportApplet
	{
		private enum CallState
		{
			None,
			TimerContinue,
			TimerReset,
			Immediate
		}

		private const float c_appletWaitTime = 5f;
		private Operation.OperationMode m_preOperationMode;
		private float? m_appletWaitTime;
		private NpadId[] m_npadIds;
		private bool m_isHandheldMode;
		private int m_DisableCallCount;

		public ControllerSupportApplet(NpadId[] npadId)
		{
			m_npadIds = npadId;
			NpadJoy.SetHoldType(NpadJoyHoldType.Horizontal);
		}

		public void Update()
		{
			CallState state = UpdateConnectController();
			if (state == CallState.None)
			{
				m_appletWaitTime = null;
			}
			else
			{
				if (state == CallState.TimerContinue)
				{
					if (m_appletWaitTime.HasValue)
					{
						m_appletWaitTime = UnityEngine.Mathf.MoveTowards(m_appletWaitTime.Value, 0f, GameTime.DeltaTime);
					}
					else
					{
						m_appletWaitTime = 5f;
					}
				}
				else if (state == CallState.TimerReset)
				{
					m_appletWaitTime = 5f;
				}
				else if (state == CallState.Immediate)
				{
					m_appletWaitTime = 0f;
				}

				if (m_appletWaitTime.HasValue && m_appletWaitTime.GetValueOrDefault() <= 0f)
				{
					CallControllerSupportApplet();
					m_appletWaitTime = null;
				}
			}

			m_preOperationMode = Operation.mode;
		}

		private CallState UpdateConnectController()
		{
			if (m_DisableCallCount != 0)
			{
				return CallState.None;
			}

			Operation.OperationMode mode = Operation.mode;
			Operation.OperationMode preMode = m_preOperationMode;
			NpadState state = default(NpadState);
			bool isHandheldMode = m_isHandheldMode;
			bool hasFirst = false;
			bool hasHandheld = false;
			bool hasOther = false;
			if (m_npadIds.Length >= 1)
			{
				NpadButton buttons = NpadButton.None;
				foreach (NpadId npadId in m_npadIds)
				{
					if (npadId == NpadId.Handheld && Operation.mode == Operation.OperationMode.Console)
					{
						continue;
					}

					state.Clear();
					NpadStyle style = Npad.GetStyleSet(npadId);
					Npad.GetState(ref state, npadId, style);
					if ((state.attributes & NpadAttribute.IsConnected) != NpadAttribute.None)
					{
						bool handheldMode = m_isHandheldMode;
						hasFirst |= npadId == NpadId.No1;
						NpadButton pressed = NpadButton.None;
						if ((npadId != NpadId.Handheld && handheldMode) || (npadId != NpadId.No1 && !handheldMode))
						{
							pressed = state.buttons;
						}

						buttons |= pressed;
						if (npadId == NpadId.Handheld)
						{
							hasHandheld = true;
						}
						else
						{
							hasOther |= handheldMode || npadId != NpadId.No1;
						}
					}
				}

				bool current = m_isHandheldMode;
				bool toDetached = current && !hasHandheld;
				isHandheldMode = false;
				if (!(hasFirst && toDetached))
				{
					isHandheldMode = current;
				}

				bool keep = hasFirst || !hasHandheld || isHandheldMode;
				if (!keep)
				{
					isHandheldMode = true;
				}

				if ((hasFirst && toDetached) || !keep)
				{
					m_isHandheldMode = isHandheldMode;
				}

				if (buttons != NpadButton.None)
				{
					return CallState.Immediate;
				}
			}

			if (hasOther && (hasFirst || hasHandheld))
			{
				return CallState.Immediate;
			}

			if (isHandheldMode)
			{
				hasFirst = hasHandheld;
			}

			CallState result = CallState.TimerContinue;
			if (mode != preMode && preMode == Operation.OperationMode.Handheld)
			{
				result = CallState.TimerReset;
			}

			if (hasFirst)
			{
				return CallState.None;
			}

			return result;
		}

		private void CallControllerSupportApplet()
		{
			ControllerSupportResultInfo info = default(ControllerSupportResultInfo);
			ControllerSupportArg arg = default(ControllerSupportArg);
			arg.SetDefault();
			arg.enableSingleMode = true;
			nn.Result result = ControllerSupport.Show(ref info, arg, true);
			if (result.IsSuccess())
			{
				m_isHandheldMode = info.selectedId == NpadId.Handheld;
			}
		}

		public NpadId GetNpadId()
		{
			return m_isHandheldMode ? NpadId.Handheld : NpadId.No1;
		}
	}
}
