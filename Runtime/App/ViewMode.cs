using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class ViewMode
	{
		public enum Mode
		{
			None,
			Bmap,
			Combat,
			Kizuna,
			Hub,
			Ride,
			Gmap,
			Demo
		}

		private static float s_Transition = 0f;
		private static Mode s_Mode = Mode.None;
		private static Stack<Mode> s_Stack = new Stack<Mode>(8);
		private static SkinQuality s_BmapSkinQuality = SkinQuality.Auto;
		private static GameParam.Holder m_ModeThreshold = new GameParam.Holder("レイヤ変更閾値");
		public static float ModeThreshold
		{
			get
			{
				return m_ModeThreshold.GetFloat();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Mode GetMode()
		{
			Mode mode = s_Mode;
			if (mode == Mode.Bmap || mode == Mode.Combat)
			{
				if (s_Transition <= ModeThreshold)
				{
					return Mode.Bmap;
				}

				return Mode.Combat;
			}

			return mode;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static SkinQuality GetBmapSkinQuality()
		{
			return s_BmapSkinQuality;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetTransition()
		{
			return s_Transition;
		}

		public static void SetMode(Mode mode)
		{
			SetMode(Camera.main, mode);
		}

		public static void SetMode(Camera camera, Mode mode)
		{
			s_Mode = mode;
			if (mode == Mode.Bmap)
			{
				SetTransition(camera, 0f);
			}
			else if (mode >= Mode.Combat && mode <= Mode.Demo)
			{
				SetTransition(camera, 1f);
			}
		}

		public static void SetTransition(float transition)
		{
			SetTransition(Camera.main, transition);
		}

		private static void SetLayerCullingMask(Camera camera, string name, bool enable)
		{
			if (camera != null)
			{
				int layer = LayerMask.NameToLayer(name);
				if (layer >= 0)
				{
					int cullingMask = camera.cullingMask;
					int bit = 1 << layer;
					if (enable)
					{
						cullingMask |= bit;
					}
					else
					{
						cullingMask &= ~bit;
					}

					camera.cullingMask = cullingMask;
				}
			}
		}

		public static void SetTransition(Camera camera, float transition)
		{
			s_Transition = transition;
			Mode layerMode = GetMode();
			if (layerMode >= Mode.Combat && layerMode <= Mode.Ride)
			{
				SetLayerCullingMask(camera, "Map_Low", false);
				SetLayerCullingMask(camera, "Map_Detail", true);
				SetLayerCullingMask(camera, "Map_Common", true);
				SetLayerCullingMask(camera, "Map_Panel", false);
				SetLayerCullingMask(camera, "Map_Icon", false);
				SetLayerCullingMask(camera, "Map_Unit", false);
				SetLayerCullingMask(camera, "Combat_Render", true);
				SetLayerCullingMask(camera, "Character_Shadow", true);
			}
			else if (layerMode == Mode.Gmap)
			{
				SetLayerCullingMask(camera, "Map_Low", false);
				SetLayerCullingMask(camera, "Map_Detail", true);
				SetLayerCullingMask(camera, "Map_Common", true);
				SetLayerCullingMask(camera, "Map_Panel", true);
				SetLayerCullingMask(camera, "Map_Icon", true);
				SetLayerCullingMask(camera, "Map_Unit", true);
				SetLayerCullingMask(camera, "Combat_Render", true);
				SetLayerCullingMask(camera, "Character_Shadow", false);
			}
			else if (layerMode == Mode.Bmap)
			{
				SetLayerCullingMask(camera, "Map_Low", true);
				SetLayerCullingMask(camera, "Map_Detail", false);
				SetLayerCullingMask(camera, "Map_Common", true);
				SetLayerCullingMask(camera, "Map_Panel", true);
				SetLayerCullingMask(camera, "Map_Icon", true);
				SetLayerCullingMask(camera, "Map_Unit", true);
				SetLayerCullingMask(camera, "Combat_Render", false);
				SetLayerCullingMask(camera, "Character_Shadow", false);
			}

			PhysicsManager.SetEnable(GetMode() != Mode.Bmap);
			Mode lodMode = GetMode();
			int lodLevel;
			if (lodMode == Mode.Bmap)
			{
				lodLevel = 5;
			}
			else if (lodMode == Mode.Ride)
			{
				lodLevel = 4;
			}
			else
			{
				lodLevel = 0;
			}

			QualitySettings.maximumLODLevel = lodLevel;
			bool silhouette = false;
			bool occlusion = false;
			Mode effectMode = GetMode();
			if (effectMode == Mode.Bmap || effectMode == Mode.Gmap)
			{
				silhouette = true;
			}
			else if (effectMode == Mode.Combat || effectMode == Mode.Kizuna || effectMode == Mode.Hub)
			{
				occlusion = true;
			}

			CustomRP.Settings.SetSilhouetteVisibility(silhouette);
			CustomRP.Settings.SetOcclusionCastFlag(occlusion);
			Mode shadowMode = GetMode();
			CustomRP.Settings.ShadowPreset preset;
			if (shadowMode == Mode.Kizuna || shadowMode == Mode.Hub)
			{
				preset = CustomRP.Settings.ShadowPreset.HubDefault;
			}
			else if (shadowMode == Mode.Demo || shadowMode == Mode.Combat)
			{
				preset = CustomRP.Settings.ShadowPreset.CombatDefault;
			}
			else
			{
				preset = CustomRP.Settings.ShadowPreset.NoCast;
			}

			CustomRP.Settings.ChangeShadowPreset(preset);
			Mode skinMode = GetMode();
			CustomRP.Settings.SetSkinQualityLODEnabled(skinMode >= Mode.Kizuna && skinMode <= Mode.Ride);
			if (GetMode() == Mode.Gmap)
			{
				s_BmapSkinQuality = SkinQuality.Bone4;
			}
			else
			{
				s_BmapSkinQuality = SkinQuality.Bone2;
			}

			if (SingletonMonoBehaviour<MapEnvironment>.Instance && SingletonMonoBehaviour<MapEnvironment>.Instance.enabled && SingletonMonoBehaviour<MapEnvironment>.Instance.gameObject.scene == UnityEngine.SceneManagement.SceneManager.GetActiveScene())
			{
				SingletonMonoBehaviour<MapEnvironment>.Instance.SetTransition(transition);
			}

			if (SingletonMonoBehaviour<PostProcessManager>.Instance && SingletonMonoBehaviour<PostProcessManager>.Instance.enabled && SingletonMonoBehaviour<PostProcessManager>.Instance.gameObject.scene == UnityEngine.SceneManagement.SceneManager.GetActiveScene())
			{
				SingletonMonoBehaviour<PostProcessManager>.Instance.SetTransition(transition);
			}

			if (SingletonMonoBehaviour<MapProjection>.Instance && SingletonMonoBehaviour<MapProjection>.Instance.enabled && SingletonMonoBehaviour<MapProjection>.Instance.gameObject.scene == UnityEngine.SceneManagement.SceneManager.GetActiveScene())
			{
				SingletonMonoBehaviour<MapProjection>.Instance.Commit(GetMode());
			}

			float alphaLowThreshold = m_ModeThreshold.GetFloat();
			float alphaHighThreshold = m_ModeThreshold.GetFloat();
			float alpha = 1f;
			if (s_Mode != Mode.Gmap)
			{
				float low = alphaLowThreshold * 0.4f;
				float high = alphaHighThreshold * 0.8f;
				if (low <= s_Transition)
				{
					if (high < s_Transition)
					{
						alpha = 0f;
					}
					else
					{
						alpha = 1f - (s_Transition - low) / (high - low);
					}
				}
			}

			CustomRP.Settings.SetCustomAlpha(CustomRP.Settings.CustomAlphaType.MapUI, alpha);
			Framework.IsBoostMode();
		}

		public ViewMode()
		{
		}
	}
}
