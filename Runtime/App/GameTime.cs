using System;
using System.Collections.Generic;

namespace App
{
	public class GameTime
	{
		public enum Ch
		{
			Game,
			Combat,
			Scene,
			Pause,
			Debug,
			Num
		}

		private static readonly float DefaultFixedDeltaTime;
		private static float[] LocalTimeScale;
		private static Stack<int> s_VsyncStack;
		private const int Version = 0;
		private static int s_PlayTime;
		private static int s_WatchTime;
		private const int MaxTime = 1843199744;
		private const int TimeUnit = 512;
		private const float TimeInv = 0.001953125f;
		public const float MaxTimeFloat = 11309732f / (float)Math.PI;
		private static bool IsWatching { get; set; }

		public static float DeltaTime
		{
			get
			{
				return UnityEngine.Time.deltaTime;
			}
		}

		public static float UnscaledDeltaTime
		{
			get
			{
				return UnityEngine.Mathf.Min(UnityEngine.Time.unscaledDeltaTime, UnityEngine.Time.maximumDeltaTime);
			}
		}

		public static float TimeScale
		{
			get
			{
				return UnityEngine.Time.timeScale;
			}
		}

		public static int VsyncDeltaCount
		{
			get
			{
				return (int)((UnityEngine.Time.deltaTime + 0.008333334f) * 60f);
			}
		}

		public static int VsyncFixedCount
		{
			get
			{
				return UnityEngine.QualitySettings.vSyncCount;
			}
		}

		public static float VsyncFixedTime
		{
			get
			{
				return (float)UnityEngine.QualitySettings.vSyncCount * 0.016666668f;
			}
		}

		public static void Initialize()
		{
			LocalTimeScale = new float[5];
			LocalTimeScale[0] = 1f;
			LocalTimeScale[1] = 1f;
			LocalTimeScale[2] = 1f;
			LocalTimeScale[3] = 1f;
			LocalTimeScale[4] = 1f;
		}

		public static float SetTimeScale(Ch ch, float scale)
		{
			float old = LocalTimeScale[(int)ch];
			LocalTimeScale[(int)ch] = scale;
			UpdateTimeScale();
			return old;
		}

		private static void UpdateTimeScale()
		{
			float scale = LocalTimeScale[0] * LocalTimeScale[1] * LocalTimeScale[2] * LocalTimeScale[3] * LocalTimeScale[4];
			UnityEngine.Time.timeScale = scale;
			UnityEngine.Time.fixedDeltaTime = scale * DefaultFixedDeltaTime;
		}

		public static void SetVsyncCount(int count)
		{
			UnityEngine.QualitySettings.vSyncCount = count;
			float limit;
			if (StructTemplate<GameParam>.IsExist() && 0f < (limit = GameParam.GetFloat("フレームスキップ限界率")))
			{
				float maxDelta = limit * (float)count / 60f;
				UnityEngine.Time.maximumDeltaTime = maxDelta;
				UnityEngine.Time.maximumParticleDeltaTime = maxDelta;
			}
		}

		public static void Update()
		{
			float delta = UnityEngine.Mathf.Min(UnityEngine.Time.unscaledDeltaTime, UnityEngine.Time.maximumDeltaTime);
			if (0f < delta)
			{
				int units = (int)(delta * 512f);
				s_PlayTime = UnityEngine.Mathf.Min(s_PlayTime + units, MaxTime);
				if (IsWatching)
				{
					s_WatchTime = UnityEngine.Mathf.Min(s_WatchTime + units, MaxTime);
				}
			}
		}

		public GameTime()
		{
		}

		static GameTime()
		{
			DefaultFixedDeltaTime = UnityEngine.Time.fixedDeltaTime;
			LocalTimeScale = null;
			s_VsyncStack = new Stack<int>(8);
			s_PlayTime = 0;
			s_WatchTime = 0;
			IsWatching = false;
		}
	}
}
