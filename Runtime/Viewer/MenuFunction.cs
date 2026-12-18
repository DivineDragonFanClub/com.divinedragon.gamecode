using System;
using System.Runtime.InteropServices;

namespace Viewer
{
	internal class MenuFunction : IMenuElement
	{
		protected override DisplayType DispType { get; }
		// The binary sets HasCallback (Viewer.MenuFunction$$.ctor); the decomp put that initializer on DispType.
		protected override bool HasCallback { get; } = true;
		private Action<string> Callback { get; }

		public override float Height
		{
			get
			{
				return 37f;
			}
		}

		public MenuFunction(string name, Action<string> callback, [Optional] string value)
		{
			Name = name;
			Callback = callback;
			Value = value;
		}

		protected override void Update()
		{
			if (Callback != null)
			{
				Callback(Value ?? Name);
			}
		}
	}
}
