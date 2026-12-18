// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Custom;

namespace CustomRP
{
	public class Settings
	{
		public enum ShadowPreset
		{
			Undefined = -1,
			NoCast,
			CombatDefault,
			HubDefault,
			HubEats_Morning,
			HubEats_Day,
			HubEats_Evening,
			HubEats_Night,
			HubMascot,
			_Count
		}

		public enum CustomAlphaType
		{
			MapUI
		}

		public enum CustomEVType
		{
			Map
		}

		public static readonly ShadowPreset ShadowPreset_Default ;
		private static ShadowPreset s_CurrentShadowPreset ;
		private static float m_SkinQualityLOD1 ;
		private static float m_SkinQualityLOD2 ;
		private static bool m_SkinQualityLODEnabled ;
		public static bool IsGpuPerformanceModeBoost()
{return default(bool);}
		public static void ChangeShadowPreset(ShadowPreset preset)
{}
		public static void SetSilhouetteVisibility(bool visibility)
{}
		public static int GetSilhouetteColorGroup(int index)
{return default(int);}
		public static void SetOcclusionCastFlag(bool visibility)
{}
		public static void SetRenderScale(float scale)
{}
		public static float GetCustomAlpha(CustomAlphaType type)
{return default(float);}
		public static void SetCustomAlpha(CustomAlphaType type, float alpha)
{}
		public static float GetCustomEV(CustomEVType type)
{return default(float);}
		public static void SetCustomEV(CustomEVType type, float ev)
{}
		public static float GetSkinQualityLOD1()
{return default(float);}
		public static float GetSkinQualityLOD2()
{return default(float);}
		public static void SetSkinQualityLODEnabled(bool enabled)
{}
		public static bool IsSkinQualityLODEnabled()
{return default(bool);}
		public Settings()
{}
		static Settings()
{}	}
}
