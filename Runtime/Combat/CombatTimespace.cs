using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CombatTimespace : MonoBehaviour
	{
		private static float s_time;
		private const string EditorPrefsName = "Iron19.CombatTimespace.DebugTimeScale";
		private ReactiveProperty<float> rxDebugTimeScale;
		public HitStop HitStop { get; private set; }

		[Header("ヒットストップ中の時間の流れのカーブ")]
		public AnimationCurve HitStopSpeedCurve;
		[Header("回避中の時間の流れのカーブ")]
		public AnimationCurve EvasionSpeedCurve;
		[Header("スキル発動の停止時間")]
		public float SkillDisplayFreezeDuration;
		[HideInInspector]
		public float BossKilledHitStopTime;
		[HideInInspector]
		public float BossKilledTimeScale;
		[HideInInspector]
		public float BossKilledTimeScaleDuration;
		public EvasionSpeed EvasionSpeed { get; private set; }
		public float PresentationTimeScale { get; set; }
		public float SkillDisplayTimeScale { get; set; }
		public float UserFastForwardTimeScale { get; set; }
		public float FinalTimeScale { get; private set; }

		private bool isCombatSkipped;
		public static float SmoothDeltaTime
		{
			get
			{
				float deltaTime = UnityEngine.Time.deltaTime;
				float smoothDeltaTime = UnityEngine.Time.smoothDeltaTime;
				if (!((deltaTime - 0.033333335f) * (deltaTime - 0.033333335f) < (smoothDeltaTime - 0.033333335f) * (smoothDeltaTime - 0.033333335f)))
				{
					deltaTime = smoothDeltaTime;
				}

				return deltaTime;
			}
		}

		public static float Time
		{
			get
			{
				if (s_time > 0f)
				{
					return s_time;
				}

				return UnityEngine.Time.timeSinceLevelLoad;
			}
		}

		public float debugTimeScale
		{
			get
			{
				return rxDebugTimeScale.Value;
			}

			private set
			{
				rxDebugTimeScale.Value = value;
			}
		}

		public static float DebugTimeScale
		{
			get
			{
				return 1f;
			}

			set
			{
			}
		}

		public void MultiplyToWorldTimeScale(float scale)
		{
			PresentationTimeScale *= scale;
		}

		public IDisposable MultiplyToWorldTimeScale(float scale, float durationInScaledTime)
		{
			PresentationTimeScale *= scale;
			return Kaneko.DoLater(durationInScaledTime, delegate
			{
				MultiplyToWorldTimeScale(1f / scale);
			});
		}

		private void Reset()
		{
			PresentationTimeScale = 1f;
			SkillDisplayTimeScale = 1f;
			UserFastForwardTimeScale = 1f;
		}

		public void ResetWorldAndUserTimeScale()
		{
			PresentationTimeScale = 1f;
			SkillDisplayTimeScale = 1f;
			UserFastForwardTimeScale = 1f;
			isCombatSkipped = true;
		}

		private void Start()
		{
			s_time = 0f;
			rxDebugTimeScale.Value = 1f;
			PresentationTimeScale = 1f;
			SkillDisplayTimeScale = 1f;
			UserFastForwardTimeScale = 1f;
			HitStop = new HitStop(HitStopSpeedCurve);
			EvasionSpeed = new EvasionSpeed(EvasionSpeedCurve);
			InternalGUI();
		}

		private void InternalGUI()
		{
			if (SharedCanvas.Canvas != null)
			{
				UnityEngine.Canvas canvas = SharedCanvas.Canvas;
				Vector2 anchor = SharedCanvas.XY(16, 1);
				VerticalLayoutUI verticalLayoutUI = new VerticalLayoutUI(canvas, anchor);
				verticalLayoutUI.DefaultWidgetWidth = Screen.width - 64;
				verticalLayoutUI.Slider("Time", 0.1f, rxDebugTimeScale, 0f, 2f);
			}
		}

		private void OnDestroy()
		{
			if (HitStop != null)
			{
				HitStop.Dispose();
			}

			HitStop = null;
			App.GameTime.SetTimeScale(App.GameTime.Ch.Combat, 1f);
		}

		private void Update()
		{
			s_time += UnityEngine.Time.deltaTime;
			float finalTimeScale;
			if (!isCombatSkipped)
			{
				finalTimeScale = Mathf.Clamp(EvasionSpeed.Speed * GetCharactersTotalTimeScale() * PresentationTimeScale, 0.3f, 2f);
				finalTimeScale = finalTimeScale * (UserFastForwardTimeScale * rxDebugTimeScale.Value);
			}
			else
			{
				finalTimeScale = 1f;
			}

			FinalTimeScale = finalTimeScale;
			HitStop.Update();
			EvasionSpeed.Update();
			App.GameTime.SetTimeScale(App.GameTime.Ch.Combat, FinalTimeScale);
		}

		private static float GetCharactersTotalTimeScale()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return 1f;
			}

			Character character = instance.Characters[0];
			float num = 1f;
			if (character)
			{
				num = character.Timespace.SignalWorldTimeScale;
			}

			character = instance.Characters[1];
			if (character)
			{
				num *= character.Timespace.SignalWorldTimeScale;
			}

			return num;
		}

		public static void SimulatePhysics(float totalTime, float deltaTime = 0.05f)
		{
			using (App.PhysicsManager.Scope scope = new App.PhysicsManager.Scope(false))
			{
				for (float time = 0f; time < totalTime; time += deltaTime)
				{
					Physics.Simulate(deltaTime);
				}
			}
		}

		public CombatTimespace()
		{
			rxDebugTimeScale = new UniRx.ReactiveProperty<float>();
			SkillDisplayFreezeDuration = 0.6f;
			BossKilledHitStopTime = 1.8f;
			BossKilledTimeScale = 0.3f;
			BossKilledTimeScaleDuration = 1f;
		}
	}
}
