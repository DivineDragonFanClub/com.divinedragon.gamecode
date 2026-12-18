using System.Runtime.CompilerServices;
using nn.hid;

namespace App
{
	public class Pad : SingletonClass<Pad>
	{
		public enum Mode
		{
			SWITCH,
			XBOX,
			XBOX_AB_SWAP,
			PS3,
			ELECOM,
			CYBER_GADGET,
			KEYBOARD
		}

		public static readonly NpadButton A = NpadButton.A;
		public static readonly NpadButton B = NpadButton.B;
		public static readonly NpadButton X = NpadButton.X;
		public static readonly NpadButton Y = NpadButton.Y;
		public static readonly NpadButton StickL = NpadButton.StickL;
		public static readonly NpadButton StickR = NpadButton.StickR;
		public static readonly NpadButton L = NpadButton.L;
		public static readonly NpadButton R = NpadButton.R;
		public static readonly NpadButton ZL = NpadButton.ZL;
		public static readonly NpadButton ZR = NpadButton.ZR;
		public static readonly NpadButton Plus = NpadButton.Plus;
		public static readonly NpadButton Minus = NpadButton.Minus;
		public static readonly NpadButton Left = NpadButton.Left;
		public static readonly NpadButton Up = NpadButton.Up;
		public static readonly NpadButton Right = NpadButton.Right;
		public static readonly NpadButton Down = NpadButton.Down;
		public static readonly NpadButton StickLLeft = NpadButton.StickLLeft;
		public static readonly NpadButton StickLUp = NpadButton.StickLUp;
		public static readonly NpadButton StickLRight = NpadButton.StickLRight;
		public static readonly NpadButton StickLDown = NpadButton.StickLDown;
		public static readonly NpadButton StickRLeft = NpadButton.StickRLeft;
		public static readonly NpadButton StickRUp = NpadButton.StickRUp;
		public static readonly NpadButton StickRRight = NpadButton.StickRRight;
		public static readonly NpadButton StickRDown = NpadButton.StickRDown;
		public static readonly NpadButton LeftSL = NpadButton.LeftSL;
		public static readonly NpadButton LeftSR = NpadButton.LeftSR;
		public static readonly NpadButton RightSL = NpadButton.RightSL;
		public static readonly NpadButton RightSR = NpadButton.RightSR;
		public static readonly NpadButton AnyButton = B | A | X | Y;
		public static readonly NpadButton AnyCross = Down | Up | Left | Right;
		public static readonly NpadButton AnyLeft = StickLLeft | Left;
		public static readonly NpadButton AnyUp = StickLUp | Up;
		public static readonly NpadButton AnyRight = StickLRight | Right;
		public static readonly NpadButton AnyDown = StickLDown | Down;
		public static readonly NpadButton SpeedUp = Y;
		private NpadId m_NpadId;
		private NpadStyle m_NpadStyle;
		private NpadState m_NpadState;
		private NpadButton m_OldButtons;
		public const int REPAT_FIRST = 10;
		public const int REPAT_CONTINUE = 4;
		private NpadButton m_RepeatButtons;
		private int m_RepeatCount;
		private int m_HoldCount;
		private Mode m_Mode;
		private VibrationManager m_Vibration;
		private ControllerSupportApplet m_ControllerSupportApplet;
		private GyroMnager m_GyroMnager;
		public Pad()
		{
			m_NpadId = NpadId.Invalid;
			m_NpadStyle = NpadStyle.Invalid;
			m_RepeatCount = 10;
			Npad.Initialize();
			Npad.SetSupportedStyleSet(NpadStyle.FullKey | NpadStyle.Handheld | NpadStyle.JoyDual);
			NpadId[] npadId = new NpadId[3];
			npadId[0] = NpadId.Handheld;
			npadId[2] = NpadId.No2;
			Npad.SetSupportedIdType(npadId);
			m_Vibration = new VibrationManager();
			m_ControllerSupportApplet = new ControllerSupportApplet(npadId);
			m_GyroMnager = new GyroMnager();
		}

		protected override void OnUpdate()
		{
			m_OldButtons = m_NpadState.buttons;
			m_NpadState.analogStickL.Clear();
			m_NpadState.analogStickR.Clear();
			m_NpadState.buttons = NpadButton.None;
			if (CheckPadState())
			{
				Npad.GetState(ref m_NpadState, m_NpadId, m_NpadStyle);
			}

			if (m_NpadState.buttons == NpadButton.None || (m_NpadState.buttons & ~m_OldButtons) != NpadButton.None)
			{
				m_RepeatButtons = NpadButton.None;
				m_RepeatCount = 10;
				m_HoldCount = 0;
			}
			else
			{
				m_RepeatCount -= GameTime.VsyncFixedCount;
				m_HoldCount += GameTime.VsyncFixedCount;
				if (m_RepeatCount < 1)
				{
					m_RepeatButtons = m_NpadState.buttons;
					m_RepeatCount = 4;
				}
				else
				{
					m_RepeatButtons = NpadButton.None;
				}
			}

			if (m_Vibration != null)
			{
				m_Vibration.Update();
			}

			if (m_GyroMnager != null)
			{
				m_GyroMnager.Update();
			}

			if (m_ControllerSupportApplet != null)
			{
				m_ControllerSupportApplet.Update();
			}

			if (SingletonClass<AmiiboManager>.Instance != null)
			{
				SingletonClass<AmiiboManager>.Instance.SetupPad(m_NpadId);
			}
		}

		private bool CheckPadState()
		{
			NpadId npadId = m_ControllerSupportApplet.GetNpadId();
			NpadStyle npadStyle = Npad.GetStyleSet(npadId);
			if (m_NpadId != npadId || m_NpadStyle != npadStyle)
			{
				if (npadStyle == NpadStyle.None)
				{
					npadId = NpadId.No1;
					npadStyle = Npad.GetStyleSet(npadId);
					if (m_NpadId == npadId && m_NpadStyle == npadStyle)
					{
						return true;
					}

					if (npadStyle == NpadStyle.None)
					{
						npadId = NpadId.Handheld;
						npadStyle = Npad.GetStyleSet(npadId);
						if (m_NpadId == npadId && m_NpadStyle == npadStyle)
						{
							return true;
						}

						if (npadStyle == NpadStyle.None)
						{
							return false;
						}
					}
				}

				m_NpadId = npadId;
				m_NpadStyle = npadStyle;
				m_Vibration.SetupPad(npadId, npadStyle);
				m_GyroMnager.SetupPad(npadId, npadStyle);
			}

			return true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool IsButton(NpadButton buttons)
		{
			if (SingletonClass<Pad>.Instance == null)
			{
				return false;
			}

			return (SingletonClass<Pad>.Instance.m_NpadState.buttons & buttons) != NpadButton.None;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool IsTrigger(NpadButton buttons)
		{
			if (SingletonClass<Pad>.Instance == null)
			{
				return false;
			}

			if ((SingletonClass<Pad>.Instance.m_NpadState.buttons & buttons) == NpadButton.None)
			{
				return false;
			}

			return (SingletonClass<Pad>.Instance.m_OldButtons & buttons) == NpadButton.None;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool IsRepeat(NpadButton buttons)
		{
			if (SingletonClass<Pad>.Instance == null)
			{
				return false;
			}

			if ((SingletonClass<Pad>.Instance.m_RepeatButtons & buttons) != NpadButton.None)
			{
				return true;
			}

			if (SingletonClass<Pad>.Instance != null && (SingletonClass<Pad>.Instance.m_NpadState.buttons & buttons) != NpadButton.None)
			{
				return (SingletonClass<Pad>.Instance.m_OldButtons & buttons) == NpadButton.None;
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickRX()
		{
			if (SingletonClass<Pad>.Instance != null)
			{
				return (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickR.x / 32767f;
			}

			return 0f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickRY()
		{
			if (SingletonClass<Pad>.Instance != null)
			{
				return (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickR.y / 32767f;
			}

			return 0f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickLX(float allowance)
		{
			float value = 0f;
			if (SingletonClass<Pad>.Instance != null)
			{
				value = (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickL.x / 32767f;
			}

			if (value > allowance)
			{
				return 1f / (1f - allowance) * (value - allowance);
			}

			if (0f - allowance > value)
			{
				return 1f / (1f - allowance) * (value + allowance);
			}

			return 0f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickLY(float allowance)
		{
			float value = 0f;
			if (SingletonClass<Pad>.Instance != null)
			{
				value = (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickL.y / 32767f;
			}

			if (value > allowance)
			{
				return 1f / (1f - allowance) * (value - allowance);
			}

			if (0f - allowance > value)
			{
				return 1f / (1f - allowance) * (value + allowance);
			}

			return 0f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickRX(float allowance)
		{
			float value = 0f;
			if (SingletonClass<Pad>.Instance != null)
			{
				value = (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickR.x / 32767f;
			}

			if (value > allowance)
			{
				return 1f / (1f - allowance) * (value - allowance);
			}

			if (0f - allowance > value)
			{
				return 1f / (1f - allowance) * (value + allowance);
			}

			return 0f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetStickRY(float allowance)
		{
			float value = 0f;
			if (SingletonClass<Pad>.Instance != null)
			{
				value = (float)SingletonClass<Pad>.Instance.m_NpadState.analogStickR.y / 32767f;
			}

			if (value > allowance)
			{
				return 1f / (1f - allowance) * (value - allowance);
			}

			if (0f - allowance > value)
			{
				return 1f / (1f - allowance) * (value + allowance);
			}

			return 0f;
		}

		static Pad()
		{
			A = NpadButton.A;
			B = NpadButton.B;
			X = NpadButton.X;
			Y = NpadButton.Y;
			StickL = NpadButton.StickL;
			StickR = NpadButton.StickR;
			L = NpadButton.L;
			R = NpadButton.R;
			ZL = NpadButton.ZL;
			ZR = NpadButton.ZR;
			Plus = NpadButton.Plus;
			Minus = NpadButton.Minus;
			Left = NpadButton.Left;
			Up = NpadButton.Up;
			Right = NpadButton.Right;
			Down = NpadButton.Down;
			StickLLeft = NpadButton.StickLLeft;
			StickLUp = NpadButton.StickLUp;
			StickLRight = NpadButton.StickLRight;
			StickLDown = NpadButton.StickLDown;
			StickRLeft = NpadButton.StickRLeft;
			StickRUp = NpadButton.StickRUp;
			StickRRight = NpadButton.StickRRight;
			StickRDown = NpadButton.StickRDown;
			LeftSL = NpadButton.LeftSL;
			LeftSR = NpadButton.LeftSR;
			RightSL = NpadButton.RightSL;
			RightSR = NpadButton.RightSR;
			AnyButton = B | A | X | Y;
			AnyCross = Down | Up | Left | Right;
			AnyLeft = StickLLeft | Left;
			AnyUp = StickLUp | Up;
			AnyRight = StickLRight | Right;
			AnyDown = StickLDown | Down;
			SpeedUp = Y;
		}
	}
}
