using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CombatInput : MonoBehaviour
	{
		public Vector2 CameraPan { get; private set; }
		public Vector2 CameraTruck { get; private set; }
		public bool KeepAForDebug { get; set; }

		private bool IsEnabled
		{
			get
			{
				return CombatWorld.Instance?.Skip.IsWaiting ?? false;
			}
		}

		private void Update()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return;
			}

			CombatConfig config = instance.Config;
			Vector2 stick;
			stick.x = App.Pad.GetStickRX();
			stick.y = App.Pad.GetStickRY();
			if (stick.sqrMagnitude > 1f)
			{
				float magnitude = stick.magnitude;
				stick.x = stick.x / magnitude;
				stick.y = stick.y / magnitude;
			}

			App.GameConfig gameConfig = App.SingletonClass<App.GameConfig>.Instance;
			if (gameConfig != null)
			{
				if (gameConfig.BattleCameraReverseHorizontal)
				{
					stick.x = -stick.x;
				}

				if (gameConfig.BattleCameraReverseVertical)
				{
					stick.y = -stick.y;
				}
			}

			Vector2 target;
			target.x = stick.x * config.ScalePan.x;
			target.y = stick.y * config.ScalePan.y;
			Vector2 delta;
			delta.x = CameraPan.x - target.x;
			delta.y = CameraPan.y - target.y;
			float maxDelta = config.SpeedPan.Evaluate(delta.magnitude);
			CameraPan = Vector2.MoveTowards(CameraPan, target, maxDelta);
			CombatWorld world = CombatWorld.Instance;
			if ((object)world == null)
			{
				return;
			}

			if (!world.Skip.IsWaiting)
			{
				return;
			}

			if (App.SingletonProcInst<App.HelpProc>.Instance != null)
			{
				return;
			}

			if (!instance.Record.CombatStyle.Any(CombatStyle.JobIntro))
			{
				float userFastForwardTimeScale = App.Pad.IsButton(App.Pad.A) ? 2f : (KeepAForDebug ? 2f : 1f);
				instance.Timespace.UserFastForwardTimeScale = userFastForwardTimeScale;
			}

			if (App.Pad.IsTrigger(App.Pad.B | App.Pad.Plus))
			{
				instance.Skip.Skip();
			}
		}

		public CombatInput()
		{
			CameraPan = UnityEngine.Vector2.zero;
			CameraTruck = UnityEngine.Vector2.zero;
		}
	}
}
