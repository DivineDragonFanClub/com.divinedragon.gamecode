// Placeholders for Switch-only and custom-URP types that stubbed (never executed) game classes still name in
// their signatures. Values and fields follow dump.cs. Nothing here does real work on Windows.
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityEngine.Switch
{
	public static class Operation
	{
		public enum OperationMode
		{
			Handheld = 0,
			Console = 1,
		}

		public static OperationMode mode => OperationMode.Console;
	}
}
