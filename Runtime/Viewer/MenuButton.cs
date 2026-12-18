using System;
using System.Collections;
using UniRx;

namespace Viewer
{
	internal class MenuButton : IMenuElement
	{
		protected override bool HasCallback { get; }
		public bool IsDoing { get; set; }
		public string IdelName { get; }
		public string ProcessName { get; }

		private readonly Func<IEnumerator> CallBack;
		public override float Height
		{
			get
			{
				return 40f;
			}
		}

		protected override DisplayType DispType
		{
			get
			{
				return DisplayType.Button;
			}
		}

		public override string Name
		{
			get
			{
				return IsDoing ? ProcessName : IdelName;
			}
		}

		public MenuButton(string idelName, string processName, Func<IEnumerator> buttonAction)
		{
			HasCallback = true;
			IdelName = idelName;
			ProcessName = processName;
			CallBack = buttonAction;
		}

		protected override void Update()
		{
			if (IsDoing)
			{
				return;
			}

			IsDoing = true;
			IDisposable subscribe = null;
			subscribe = Observable.FromMicroCoroutine(CallBack, false, 0).Subscribe(delegate (Unit _)
			{
				IsDoing = false;
				subscribe.Dispose();
			});
		}
	}
}
