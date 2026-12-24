// Viewer addition: feeds the Switch controller API (nn.hid.Npad) from the desktop keyboard and an XInput-style
// gamepad through Unity's legacy input manager, so App.Pad (and the debug viewers driven by it) work on Windows.
//
// Keyboard              Switch           Gamepad (Xbox layout)
//   Z / Enter / Space     A                A (button 0)
//   X / Backspace         B                B (button 1)
//   C                     X                X (button 2)
//   V                     Y                Y (button 3)
//   Q / E                 L / R            LB / RB (4 / 5)
//   1 / 3                 ZL / ZR          -
//   Tab                   Plus             Start (7)
//   Escape                Minus            Back (6)
//   Arrow keys            D-pad            -
//   WASD                  left stick       -
//   I J K L               right stick      -
//   F / G                 stick clicks     8 / 9
#if UNITY_EDITOR || !UNITY_SWITCH
using UnityEngine;

namespace nn.hid
{
	public static class NpadDesktopInput
	{
		private static bool Key(KeyCode a, KeyCode b = KeyCode.None, KeyCode c = KeyCode.None)
		{
			return Input.GetKey(a) || (b != KeyCode.None && Input.GetKey(b)) || (c != KeyCode.None && Input.GetKey(c));
		}

		private static int Axis(bool negative, bool positive)
		{
			return (positive ? AnalogStickState.Max : 0) - (negative ? AnalogStickState.Max : 0);
		}

		public static void Read(ref NpadState state)
		{
			NpadButton b = NpadButton.None;
			if (Key(KeyCode.Z, KeyCode.Return, KeyCode.Space) || Input.GetKey(KeyCode.JoystickButton0)) b |= NpadButton.A;
			if (Key(KeyCode.X, KeyCode.Backspace) || Input.GetKey(KeyCode.JoystickButton1)) b |= NpadButton.B;
			if (Key(KeyCode.C) || Input.GetKey(KeyCode.JoystickButton2)) b |= NpadButton.X;
			if (Key(KeyCode.V) || Input.GetKey(KeyCode.JoystickButton3)) b |= NpadButton.Y;
			if (Key(KeyCode.Q) || Input.GetKey(KeyCode.JoystickButton4)) b |= NpadButton.L;
			if (Key(KeyCode.E) || Input.GetKey(KeyCode.JoystickButton5)) b |= NpadButton.R;
			if (Key(KeyCode.Alpha1)) b |= NpadButton.ZL;
			if (Key(KeyCode.Alpha3)) b |= NpadButton.ZR;
			if (Key(KeyCode.Tab) || Input.GetKey(KeyCode.JoystickButton7)) b |= NpadButton.Plus;
			if (Key(KeyCode.Escape) || Input.GetKey(KeyCode.JoystickButton6)) b |= NpadButton.Minus;
			if (Key(KeyCode.F) || Input.GetKey(KeyCode.JoystickButton8)) b |= NpadButton.StickL;
			if (Key(KeyCode.G) || Input.GetKey(KeyCode.JoystickButton9)) b |= NpadButton.StickR;
			if (Key(KeyCode.LeftArrow)) b |= NpadButton.Left;
			if (Key(KeyCode.UpArrow)) b |= NpadButton.Up;
			if (Key(KeyCode.RightArrow)) b |= NpadButton.Right;
			if (Key(KeyCode.DownArrow)) b |= NpadButton.Down;

			state.samplingNumber++;
			state.preButtons = state.buttons;
			state.buttons = b;
			state.analogStickL.x = Axis(Key(KeyCode.A), Key(KeyCode.D));
			state.analogStickL.y = Axis(Key(KeyCode.S), Key(KeyCode.W));
			state.analogStickR.x = Axis(Key(KeyCode.J), Key(KeyCode.L));
			state.analogStickR.y = Axis(Key(KeyCode.K), Key(KeyCode.I));
		}
	}
}
#endif
