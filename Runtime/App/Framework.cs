#if UNITY_EDITOR || !UNITY_SWITCH
// Viewer adaptation of App.Framework (decomp: Assembly-CSharp/App/Framework.cs).
// Every member keeps the shipped signature so the Framework prefab extracted from the game binds to it.
// What changed, and why:
// - Switch-only APIs (UnityEngine.Switch.Utility/Notification/Performance) are gone, they do not exist on Windows.
// - Awake only runs the initializers the combat viewer needs. Account, SaveData, DLC, Net, PlayReport and the
//   debug host are skipped because they talk to Switch services. Each step is guarded so one failing system is
//   logged instead of aborting the whole boot.
// - Language is forced to US English (Language.Initialize asks the Switch for the system language).
// - Start does not create MainSequence (that would start the whole game). The viewer drives itself.
// - Update skips DLCManager for the same reason. Pad runs on desktop input (nn.hid.NpadDesktopInput).
// - The RuntimeInitializeOnLoadMethod attributes from RuntimeInitializeOnLoads.json are restored (the decomp drops them).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

namespace App
{
	public class Framework : SingletonMonoBehaviour<Framework>
	{
		private static int s_PauseCount = 0;
		private static long s_TotalMemory = 0L;
		private static int s_GCCount = 0;
		private static BindHolder s_GCBind = new BindHolder();
		private static Queue<UnityEngine.Object> s_DestoryObjects = new Queue<UnityEngine.Object>(64);
		private static object s_LockDestroy = new object ();
		private static Thread s_MainThread = null;
		private const UnityEngine.ThreadPriority LoadingPriority_Default = UnityEngine.ThreadPriority.BelowNormal;
		private const UnityEngine.ThreadPriority LoadingPriority_Loading = UnityEngine.ThreadPriority.High;
		private const int AsyncUploadTimeSlice_Default = 2;
		private const int AsyncUploadTimeSlice_Loading = 33;

		/// <summary>True once Awake finished the viewer initializers.</summary>
		public static bool IsViewerReady { get; private set; }

		public static bool IsBoostMode()
		{
			return false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void OnBeforeSceneLoadRuntimeMethod()
		{
			s_TotalMemory = SystemInfo.systemMemorySize * 1024L * 1024L;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void OnAfterSceneLoadRuntimeMethod()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void OnRuntimeMethodLoad()
		{
			System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("en-us");
		}

		public static void ResetSetting()
		{
			QualitySettings.antiAliasing = 0;
			QualitySettings.softParticles = false;
			QualitySettings.maximumLODLevel = 0;
			QualitySettings.pixelLightCount = 2;
			QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
			QualitySettings.skinWeights = SkinWeights.Unlimited;
			Shader.globalMaximumLOD = 1000;
			Application.backgroundLoadingPriority = LoadingPriority_Default;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Default;
		}

		private static void InitTotalMemory()
		{
			s_TotalMemory = SystemInfo.systemMemorySize * 1024L * 1024L;
		}

		private static void Step(string name, Action action)
		{
			try
			{
				action();
			}
			catch (Exception e)
			{
				UnityEngine.Debug.LogWarning("[CombatViewer] Framework init step '" + name + "' failed: " + e);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			s_MainThread = Thread.CurrentThread;
			UnityEngine.Object.DontDestroyOnLoad(this);
			InitTotalMemory();
			Step("Language", () => Language.SetLang(Language.Langs.US_English));
			Step("Proc", Proc.Initialize);
			// Also part of the game's Framework.Awake; combat transitions and skip use it. (Mess.Initialize is left out on
			// purpose: it loads the game's whole resident message set; the viewer loads the tables it needs itself.)
			Step("Fade", Fade.Initialize);
			Step("GameTime", GameTime.Initialize);
			Step("FileManager", FileManager.Initialize);
			Step("ResourceManager", ResourceManager.Initialize);
			Step("Random", Random.InitializeAll);
			Step("Pad", () => SingletonClass<Pad>.CreateInstance());
			// Wwise is a no-op layer in the viewer, but SoundManager still needs its Param/Loader/Player objects
			// (combat hit sounds call SoundManager.SetEnumParam).
			Step("GameSound", () =>
			{
				if (SingletonMonoBehaviour<SoundManager>.Instance != null)
				{
					GameSound.Initialize();
				}
			});
			Step("UnitRecord", UnitRecord.Initialize);
			Step("UnitPool", UnitPool.Initialize);
			Step("GodBondHolderPool", () => SingletonClass<GodBondHolderPool>.CreateInstance());
			Step("GodPool", () => SingletonClass<GodPool>.CreateInstance());
			Step("UnitRingPool", () => SingletonClass<UnitRingPool>.CreateInstance());
			Step("ResetSetting", ResetSetting);
			IsViewerReady = true;
		}

		private void OnDestroy()
		{
			Step("ResourceManager.Release", ResourceManager.Release);
			IsViewerReady = false;
		}

		private void Start()
		{
		}

		private void Update()
		{
			GameTime.Update();
			SingletonClass<Pad>.Update();
			Proc.Sweep();
			Proc.Exec(Proc.RootType.Hi);
			Proc.Exec(Proc.RootType.Def);
			Proc.Exec(Proc.RootType.Low);
		}

		private void LateUpdate()
		{
			UpdateDestroy();
		}

		public static void GCEnd()
		{
		}

		public static void GCCollectLow()
		{
			GC.Collect();
			GCEnd();
		}

		public static void AddDestroy(UnityEngine.Object obj)
		{
			if (!(obj != null))
			{
				return;
			}

			if (Thread.CurrentThread == s_MainThread)
			{
				if (obj != null)
				{
					UnityEngine.Object.Destroy(obj);
				}

				return;
			}

			lock (s_LockDestroy)
			{
				s_DestoryObjects.Enqueue(obj);
			}
		}

		private static void UpdateDestroy()
		{
			if (s_DestoryObjects.Count <= 0)
			{
				return;
			}

			lock (s_LockDestroy)
			{
				while (s_DestoryObjects.Count >= 1)
				{
					UnityEngine.Object obj = s_DestoryObjects.Dequeue();
					if (obj != null)
					{
						UnityEngine.Object.Destroy(obj);
					}
				}
			}
		}

		public Framework()
		{
		}
	}
}
#else
// Original game Framework (decomp verbatim). Uses UnityEngine.Switch APIs, so it only compiles for the Switch player.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.Switch;

namespace App
{
	public class Framework : SingletonMonoBehaviour<Framework>
	{
		private static int s_PauseCount = 0;
		private static long s_TotalMemory = 0L;
		private static int s_GCCount = 0;
		private static BindHolder s_GCBind = new BindHolder();
		private static Queue<UnityEngine.Object> s_DestoryObjects = new Queue<UnityEngine.Object>(64);
		private static object s_LockDestroy = new object ();
		private static Thread s_MainThread = null;
		private const UnityEngine.ThreadPriority LoadingPriority_Default = UnityEngine.ThreadPriority.BelowNormal;
		private const UnityEngine.ThreadPriority LoadingPriority_Loading = UnityEngine.ThreadPriority.High;
		private const int AsyncUploadTimeSlice_Default = 2;
		private const int AsyncUploadTimeSlice_Loading = 33;
		public static bool IsBoostMode()
		{
			return Performance.mode == (Performance.PerformanceMode)1;
		}

		private static void OnBeforeSceneLoadRuntimeMethod()
		{
			s_TotalMemory = UnityEngine.Switch.Utility.GetAllocatableNativeMemoryLong();
		}

		private static void OnAfterSceneLoadRuntimeMethod()
		{
			UnityEngine.Switch.Notification.notificationMessageReceived += new System.Action<UnityEngine.Switch.Notification.Message>(NotificationMessageReceived);
			CustomRP.Settings.UpdateGpuPerformanceMode();
		}

		private static void OnRuntimeMethodLoad()
		{
			System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("en-us");
		}

		public static void UpdateResolution()
		{
			_ = Performance.mode;
		}

		private static void NotificationMessageReceived(Notification.Message message)
		{
			if (message == Notification.Message.PerformanceModeChanged)
			{
				_ = Performance.mode;
				CustomRP.Settings.UpdateGpuPerformanceMode();
				RenderManager.UpdateGpuPerformanceMode();
				ViewMode.UpdateBoostMode(Performance.mode == (Performance.PerformanceMode)1);
				Canvas.ForceUpdateCanvases();
			}
		}

		public static void ResetSetting()
		{
			QualitySettings.antiAliasing = 0;
			QualitySettings.softParticles = false;
			QualitySettings.maximumLODLevel = 0;
			QualitySettings.pixelLightCount = 2;
			QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
			QualitySettings.skinWeights = SkinWeights.Unlimited;
			Shader.globalMaximumLOD = 1000;
			UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds = 0uL;
			RenderManager.Reset();
			CustomRP.Settings.ChangeShadowPreset(CustomRP.Settings.ShadowPreset_Default);
			CustomRP.Settings.SetCustomAlpha(CustomRP.Settings.CustomAlphaType.MapUI, 1f);
			Application.backgroundLoadingPriority = LoadingPriority_Default;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Default;
			PhysicsManager.Initialize();
		}

		private static void InitTotalMemory()
		{
			s_TotalMemory = UnityEngine.Switch.Utility.GetAllocatableNativeMemoryLong();
		}

		public static long GetTotalMemory()
		{
			return s_TotalMemory;
		}

		public static long GetAllocatableMemory()
		{
			return UnityEngine.Switch.Utility.GetAllocatableNativeMemoryLong();
		}

		protected override void Awake()
		{
			base.Awake();
			s_MainThread = Thread.CurrentThread;
			UnityEngine.Object.DontDestroyOnLoad(this);
			DebugManager.Initialize();
			DebugFont.Intialize();
			DebugCommandlineRom.Initialize();
			DebugUserExceptionHandler.Initialize();
			DebugHost.Setup("IRON19_ROOT");
			Language.Initialize();
			SingletonClass<Pad>.CreateInstance();
			Proc.Initialize();
			Fade.Initialize();
			GameTime.Initialize();
			FileManager.Initialize();
			ResourceManager.Initialize();
			DLCManager.Initialize();
			PlayReportManager.Initialize();
			Crc32.Initialize();
			Random.InitializeAll();
			UnitRecord.Initialize();
			UnitPool.Initialize();
			Transporter.Initialize();
			SingletonClass<GodBondHolderPool>.CreateInstance();
			SingletonClass<GodPool>.CreateInstance();
			SingletonClass<UnitRingPool>.CreateInstance();
			Mess.Initialize();
			Account.Initialize();
			Net.UnixTime.Initialize();
			SingletonClass<QualitySettingsStack>.CreateInstance();
			QualitySettingsStack.Push();
			ResetSetting();
			SaveData.Setup(Account.Uid);
		}

		private void OnDestroy()
		{
			DLCManager.Release();
			ResourceManager.Release();
			Database.Release();
			QualitySettingsStack.Pop();
			DebugHost.Cleanup();
		}

		private void Start()
		{
			MainSequence.Create();
		}

		private void UpdatePause()
		{
		}

		public static void CpuBoostOn()
		{
			Performance.SetCpuBoostMode((Performance.CpuBoostMode)1);
			Application.backgroundLoadingPriority = LoadingPriority_Loading;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Loading;
		}

		public static void CpuBoostOff()
		{
			Application.backgroundLoadingPriority = LoadingPriority_Default;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Default;
			Performance.SetCpuBoostMode((Performance.CpuBoostMode)0);
		}

		public static void CpuBoostOnForLoading()
		{
			Performance.SetCpuBoostMode((Performance.CpuBoostMode)1);
			Application.backgroundLoadingPriority = LoadingPriority_Loading;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Loading;
			CustomRP.Settings.SetRenderingFlag(false);
		}

		public static void CpuBoostOffForLoading()
		{
			CustomRP.Settings.SetRenderingFlag(true);
			Application.backgroundLoadingPriority = LoadingPriority_Default;
			QualitySettings.asyncUploadTimeSlice = AsyncUploadTimeSlice_Default;
			Performance.SetCpuBoostMode((Performance.CpuBoostMode)0);
		}

		private void Update()
		{
			SingletonClass<Pad>.Update();
			DLCManager.Update();
			GameTime.Update();
			Proc.Sweep();
			Proc.Exec(Proc.RootType.Hi);
			Proc.Exec(Proc.RootType.Def);
			Proc.Exec(Proc.RootType.Low);
		}

		private void LateUpdate()
		{
			UpdateDestroy();
		}

		public static bool IsPausing()
		{
			return false;
		}

		public static void Shoutdown()
		{
		}

		public static void GCBegin()
		{
		}

		public static void GCEnd()
		{
		}

		public static void GCCollect()
		{
			Resources.UnloadUnusedAssets();
			GC.WaitForPendingFinalizers();
			GC.Collect();
			GCEnd();
			GCCommit();
		}

		public static void GCCollectLow()
		{
			GC.Collect();
			GCEnd();
		}

		private static void GCCommit()
		{
		}

		public static void GCBind()
		{
			if (s_GCBind.Bind())
			{
				if (Fade.IsFadeOut())
				{
					GCCollect();
				}

				UnityEngine.Scripting.GarbageCollector.GCMode = UnityEngine.Scripting.GarbageCollector.Mode.Disabled;
			}
		}

		public static void GCUnbind()
		{
			if (s_GCBind.Unbind())
			{
				UnityEngine.Scripting.GarbageCollector.GCMode = UnityEngine.Scripting.GarbageCollector.Mode.Enabled;
				if (Fade.IsFadeOut())
				{
					GCCollect();
				}
			}
		}

		public static IEnumerator CollectCoroutine(float time)
		{
			yield return new WaitForSeconds(time);
			GameTime.SetTimeScale(GameTime.Ch.Pause, 0f);
			yield return null;
			GCCollectLow();
			yield return null;
			GameTime.SetTimeScale(GameTime.Ch.Pause, 1f);
		}

		public static void AddDestroy(UnityEngine.Object obj)
		{
			if (!(obj != null))
			{
				return;
			}

			if (Thread.CurrentThread == s_MainThread)
			{
				if (obj != null)
				{
					UnityEngine.Object.Destroy(obj);
				}

				return;
			}

			lock (s_LockDestroy)
			{
				s_DestoryObjects.Enqueue(obj);
			}
		}

		private static void UpdateDestroy()
		{
			if (s_DestoryObjects.Count <= 0)
			{
				return;
			}

			lock (s_LockDestroy)
			{
				while (s_DestoryObjects.Count >= 1)
				{
					UnityEngine.Object obj = s_DestoryObjects.Dequeue();
					if (obj != null)
					{
						UnityEngine.Object.Destroy(obj);
					}
				}
			}
		}

		public Framework()
		{
		}
	}
}
#endif
