using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Combat;
using UnityEngine;

namespace App
{
	[ExecuteInEditMode]
	public abstract class UnitModel : MonoBehaviour, IGameColorValidate
	{
		private enum LoadMode
		{
			None,
			Loading,
			Done
		}

		[Flags]
		public enum ColorFlags
		{
			Fixed = 1,
			Danager = 2,
			Enemy = 4,
			Ally = 8,
			Dirty = 0x10
		}

		[Flags]
		public enum DirtyFlags
		{
			Speed = 1,
			Animation = 2,
			Renderer = 4,
			Shine = 8,
			Alpha = 0x10,
			Bright = 0x20
		}

		public class ResourceHandle : IDisposable
		{
			public ResourceGameObject BodyPrefab;
			public ResourceGameObject HeadPrefab;
			public ResourceGameObject RidePrefab;
			public ResourceGameObject LeftHandPrefab;
			public ResourceGameObject RightHandPrefab;
			public ResourceAnimatorController BodyAnim;
			public ResourceAnimatorController RideAnim;
			public List<ResourceGameObject> AccPrefabs;
			public List<string> AccLocators;
			public void Dispose()
			{
				Release();
			}

			public void LoadAsync(AssetTable.Result result)
			{
				Release();
				BodyPrefab.LoadAsync(GetAssetPath(BodyFolder(result.BodyModel), result.BodyModel, new string[] { GetFooter(result.BodyModel), "Prefabs" }));
				HeadPrefab.LoadAsync(GetAssetPath(HeadFolder(result.HeadModel), result.HeadModel, new string[] { null, "Prefabs" }));
				RidePrefab.LoadAsync(GetAssetPath(BodyFolder(result.RideModel), result.RideModel, new string[] { GetFooter(result.RideModel), "Prefabs" }));
				LeftHandPrefab.LoadAsync(GetAssetPath("Item/Wep", result.LeftHand, Array.Empty<string>()));
				RightHandPrefab.LoadAsync(GetAssetPath("Item/Wep", result.RightHand, Array.Empty<string>()));
				if (!string.IsNullOrWhiteSpace(result.BodyAnim))
				{
					BodyAnim.LoadAsync(StrOpe.i + "Unit/Anim/UnitAnims/" + result.BodyAnim);
				}

				if (!string.IsNullOrWhiteSpace(result.RideAnim))
				{
					RideAnim.LoadAsync(StrOpe.i + "Unit/Anim/UnitAnims/" + result.RideAnim);
				}

				AccLocators.Clear();
				AccPrefabs.Clear();
				for (int i = 0; i < result.Accessories.Count; i++)
				{
					string path = GetAssetPath(AccFolder(result.Accessories[i].Model), result.Accessories[i].Model, new string[] { GetFooter(result.Accessories[i].Model), "Prefabs" });
					ResourceGameObject prefab = new ResourceGameObject();
					prefab.LoadAsync(path);
					AccLocators.Add(result.Accessories[i].Locator);
					AccPrefabs.Add(prefab);
				}
			}

			public bool IsLoading()
			{
				if (BodyPrefab.IsLoading())
				{
					return true;
				}

				if (HeadPrefab.IsLoading() || RidePrefab.IsLoading() || LeftHandPrefab.IsLoading() || RightHandPrefab.IsLoading() || BodyAnim.IsLoading() || RideAnim.IsLoading())
				{
					return true;
				}

				for (int i = 0; i < AccPrefabs.Count; i++)
				{
					if (AccPrefabs[i].IsLoading())
					{
						return true;
					}
				}

				return false;
			}

			public void Release()
			{
				BodyPrefab.Release();
				HeadPrefab.Release();
				RidePrefab.Release();
				LeftHandPrefab.Release();
				RightHandPrefab.Release();
				BodyAnim.Release();
				RideAnim.Release();
				for (int i = 0; i < AccPrefabs.Count; i++)
				{
					AccPrefabs[i].Release();
				}

				AccPrefabs.Clear();
				AccLocators.Clear();
			}

			public ResourceHandle()
			{
				BodyPrefab = new ResourceGameObject();
				HeadPrefab = new ResourceGameObject();
				RidePrefab = new ResourceGameObject();
				LeftHandPrefab = new ResourceGameObject();
				RightHandPrefab = new ResourceGameObject();
				BodyAnim = new ResourceAnimatorController();
				RideAnim = new ResourceAnimatorController();
				AccPrefabs = new List<ResourceGameObject>();
				AccLocators = new List<string>();
			}
		}

		private Unit m_Unit;
		private GodUnit m_GodUnit;
		private ResourceHandle m_HandleA;
		private ResourceHandle m_HandleB;
		private ResourceHandle m_Handle;
		private List<Material> m_Materials;
		private List<Renderer> m_Renderers;
		public Color m_HairColor;
		public Color m_SkinColor;
		public Color m_MaskColor100;
		public Color m_MaskColor075;
		public Color m_MaskColor050;
		public Color m_MaskColor025;
		private GameObject m_Root;
		private Vector3 m_RootScale;
		private Vector3 m_WingScale;
		private LoadMode m_LoadMode;
		private Combat.CharacterJoint m_Joint;
		private ProportionParameters m_ProportionParameters;
		private GameObject m_LeftHandObject;
		private GameObject m_RightHandObject;
		private SkinQuality m_SkinQuality;
		private SkinnedMeshRenderer[] m_SkinnedMeshRenderers;
		private Animator[] m_Animators;
		private UnitAnim.Types m_PlayAnim;
		private UnitAnim.Types m_IdleAnim;
		private UnitAnim.Times m_PlayTime;
		private ItemData m_EquipItem;
		private ItemData m_ForceItem;
		private int m_ModelHash;
		private int m_EquipHash;
		private float m_Speed;
		private float m_Alpha;
		private float m_MapAlpha;
		private bool m_IsVisible;
		private ColorFlags m_ColorFlags;
		private DirtyFlags m_DirtyFlags;
		private InterpolatorFloat m_InterpolatorShine;
		private InterpolatorFloat m_InterpolatorFader;
		private InterpolatorFloat m_InterpolatorGoder;
		private GameObject m_Head;
		private GameObject m_Body;
		private GameObject m_Ride;
		private Transform m_WingL;
		private Transform m_WingR;
		private Transform m_Trans;
		private AssetTable.Sound m_Sound;

		public static UnitModel Create(string name, Unit unit, GodUnit godUnit, GameObject parent)
		{
			UnityEngine.GameObject go = PublicObject.Instantiate<UnityEngine.GameObject>("UnitModel", parent);
			UnitModel model = null;
			if (go != null)
			{
				go.name = name;
				UnitModel component = go.GetComponent<UnitModel>();
				if (component != null)
				{
					component.m_Unit = unit;
					component.m_GodUnit = godUnit;
					component.m_InterpolatorShine.Set(0f, 0f);
					component.m_InterpolatorFader.Set(1f, 0f);
					component.m_InterpolatorGoder.Set(1f, 0f);
					model = component;
				}
			}

			return model;
		}

		private void GodChange(float time, float alpha, string name)
		{
			if (m_InterpolatorGoder.Goal != alpha)
			{
				m_InterpolatorGoder.Set(alpha, time);
				m_DirtyFlags |= (DirtyFlags)0x10;
				if (0f < time)
				{
					MapEffect.Play(name, this);
				}
			}
		}

		public void GodIn(float time)
		{
			GodChange(time, 1f, "紋章士On");
		}

		public void GodOut(float time)
		{
			GodChange(time, 0f, "紋章士Off");
		}

		private void SetMaterialFloat(string name, float value)
		{
			throw null;
		}

		private void SetMaterialColor(string name, Color color)
		{
			System.Collections.Generic.List<UnityEngine.Material>.Enumerator enumerator = m_Materials.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UnityEngine.Material material = enumerator.Current;
				if (material != null)
				{
					material.SetColor(name, color);
				}
			}

			enumerator.Dispose();
		}

		private void SetMaterialColor(string material, string name, Color color)
		{
			foreach (Material material2 in m_Materials)
			{
				if (material2 != null)
				{
					if (material2.name.StartsWith(material))
					{
						material2.SetColor(name, color);
					}
				}
			}
		}

		private void SetMaterialAlpha(float alpha)
		{
			if (alpha == 1f)
			{
				CustomRP.MaterialUtils.Instance.DisableDitherAlpha(m_Materials);
			}
			else
			{
				CustomRP.MaterialUtils.Instance.EnableDitherAlpha(m_Materials);
			}

			CustomRP.MaterialUtils.Instance.SetDitherAlphaValue(m_Materials, alpha);
		}

		private void CommitModel()
		{
			Animator animator = null;
			if (m_Handle.BodyPrefab.GetAsset() != null)
			{
				if (m_Handle.RidePrefab.GetAsset() != null)
				{
					m_Ride = m_Handle.RidePrefab.Instantiate(gameObject, null);
					m_Body = m_Handle.BodyPrefab.Instantiate(m_Ride, "c_ride_loc");
					m_Root = m_Ride;
				}
				else
				{
					m_Body = m_Handle.BodyPrefab.Instantiate(gameObject, null);
					m_Ride = null;
					m_Root = m_Body;
				}

				if (m_Handle.HeadPrefab.GetAsset() != null)
				{
					m_Head = m_Handle.HeadPrefab.Instantiate(m_Root, "c_head_loc");
				}

				if (m_Handle.LeftHandPrefab.GetAsset() != null)
				{
					m_LeftHandObject = m_Handle.LeftHandPrefab.Instantiate(m_Root, "l_wpn1_loc");
				}

				if (m_Handle.RightHandPrefab.GetAsset() != null)
				{
					m_RightHandObject = m_Handle.RightHandPrefab.Instantiate(m_Root, "r_wpn1_loc");
				}

				if (m_Ride != null && m_WingScale != Vector3.one)
				{
					m_WingL = Ut.FindChildTransform(m_Ride.transform, "l_wing1_ride_jnt");
					m_WingR = Ut.FindChildTransform(m_Ride.transform, "r_wing1_ride_jnt");
				}
				else
				{
					m_WingL = null;
					m_WingR = null;
				}

				m_Trans = null;
				if (m_Trans == null)
				{
					m_Trans = Ut.FindChildTransform(m_Root.transform, "c_trans_ride");
				}

				if (m_Trans == null)
				{
					m_Trans = Ut.FindChildTransform(m_Root.transform, "c_trans");
				}

				for (int i = 0; i < m_Handle.AccPrefabs.Count; i++)
				{
					Transform rootTransform = m_Root.transform;
					GameObject acc = m_Handle.AccPrefabs[i].Instantiate(m_Root, m_Handle.AccLocators[i]);
					CommitAccSkin(rootTransform, acc);
				}

				if (m_Body.TryGetComponent<Animator>(out animator))
				{
					animator.gameObject.AddComponent<UnitSignal>().SetModel(this);
				}
			}
			else
			{
				m_Root = null;
			}

			SetAnimatorController(m_Body, m_Handle.BodyAnim.GetAsset());
			SetAnimatorController(m_Ride, m_Handle.RideAnim.GetAsset());
			Ut.SetLayerRecursively(gameObject, "Map_Unit");
			m_Joint = GetComponent<Combat.CharacterJoint>();
			m_Animators = GetComponentsInChildren<Animator>();
			foreach (Animator item in m_Animators)
			{
				item.keepAnimatorControllerStateOnDisable = true;
			}

			m_DirtyFlags |= DirtyFlags.Alpha;
			CommitRenader();
			CommitProportion();
			CommitColor(m_ColorFlags);
		}

		private void CommitRenader()
		{
			m_Renderers.Clear();
			m_Materials.Clear();
			m_SkinnedMeshRenderers = null;
			if (m_Root != null)
			{
				UnityEngine.Renderer[] renderers = m_Root.GetComponentsInChildren<UnityEngine.Renderer>();
				foreach (UnityEngine.Renderer renderer in renderers)
				{
					m_Renderers.Add(renderer);
					UnityEngine.Material[] materials = renderer.materials;
					foreach (UnityEngine.Material material in materials)
					{
						m_Materials.Add(material);
					}
				}

				m_SkinnedMeshRenderers = m_Root.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>();
				UpdateVisible(m_IsVisible);
			}
		}

		private static string GetRelativePath(Transform root, Transform transform)
		{
			string path = transform.name;
			while (true)
			{
				transform = transform.parent;
				if (!(transform != null))
				{
					break;
				}

				if (transform == root)
				{
					return path;
				}

				StrOpe sb = StrOpe.i + transform.name + "/" + path;
				path = sb;
			}

			return path;
		}

		private void CommitAccSkin(Transform root, GameObject acc)
		{
			if (acc != null)
			{
				Transform meshGP = acc.transform.Find("meshGP");
				if (meshGP != null)
				{
					SkinnedMeshRenderer[] renderers = meshGP.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
					if (renderers.Length != 0)
					{
						for (int i = 0; i < renderers.Length; i++)
						{
							SkinnedMeshRenderer renderer = renderers[i];
							if (renderer.rootBone)
							{
								if (renderer.bones != null && renderer.bones.Length != 0)
								{
									string path = GetRelativePath(acc.transform, renderer.rootBone);
									Transform newRoot = root.Find(path);
									if (newRoot)
									{
										renderer.rootBone = newRoot;
										Transform[] bones = new Transform[renderer.bones.Length];
										for (int j = 0; j < renderer.bones.Length; j++)
										{
											Transform bone = root.Find(GetRelativePath(acc.transform, renderer.bones[j]));
											if (bone != null)
											{
												bones[j] = bone;
											}
										}

										renderer.bones = bones;
									}
								}
							}
						}

						Transform trans = acc.transform.Find("c_trans");
						if (trans != null)
						{
							UnityEngine.Object.Destroy(trans.gameObject);
						}
					}
				}
			}
		}

		private void SetAnimatorController(GameObject go, RuntimeAnimatorController controller)
		{
			if (controller != null)
			{
				UnityEngine.Animator animator = GetAnimator(go);
				if (animator != null)
				{
					animator.runtimeAnimatorController = controller;
				}
			}
		}

		public Animator GetAnimator(GameObject go)
		{
			if (go != null)
			{
				return go.TryGetComponent<Animator>();
			}

			return null;
		}

		private static string GetFolderName(string name)
		{
			string[] parts = name.Split('_');
			if (parts.Length < 2)
			{
				return null;
			}

			if (parts[0] == "oWep")
			{
				return "oWep/All/Prefabs";
			}

			if (parts[0] == "AOC")
			{
				string[] sub = parts[1].Split('-');
				if (sub.Length > 1)
				{
					return sub[0] + "/" + sub[1];
				}
			}

			if (parts.Length < 2)
			{
				return null;
			}

			return parts[1];
		}

		private static string GetAssetPath(string root, string name, params string[] subs)
		{
			if (root == null || name == null)
			{
				return null;
			}

			StrOpe sb = StrOpe.i + root + "/" + GetFolderName(name) + "/";
			if (subs != null && 0 < subs.Length)
			{
				for (int i = 0; i < subs.Length; i++)
				{
					if (!string.IsNullOrEmpty(subs[i]))
					{
						sb += subs[i] + "/";
					}
				}
			}

			sb += name;
			return sb;
		}

		private static string GetFooter(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return "";
			}

			return name.Substring(name.LastIndexOf('_') + 1);
		}

		private static string HeadFolder(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			if (name.StartsWith("o"))
			{
				if (name.StartsWith("oHair"))
				{
					return "Unit/Model/oHair";
				}

				return "Unit/Model/oHead";
			}

			if (name.StartsWith("g"))
			{
				if (name.StartsWith("gHair"))
				{
					return "Unit/Model/gHair";
				}

				return "Unit/Model/gHead";
			}

			return null;
		}

		private static string BodyFolder(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			if (name.StartsWith("o"))
			{
				if (name.StartsWith("oDress"))
				{
					return "Unit/Model/oDress";
				}

				return "Unit/Model/oBody";
			}

			if (name.StartsWith("g"))
			{
				if (name.StartsWith("gDress"))
				{
					return "Unit/Model/gDress";
				}

				return "Unit/Model/gBody";
			}

			return null;
		}

		private static string AccFolder(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			if (name.StartsWith("u"))
			{
				return "Item/Acc/uAcc";
			}

			if (name.StartsWith("o"))
			{
				return "Item/Acc/oAcc";
			}

			if (name.StartsWith("g"))
			{
				return "Item/Acc/gAcc";
			}

			return null;
		}

		public bool LoadAsync(AssetTable.Result result)
		{
			if (result != null)
			{
				int hash = result.GetHashCode();
				if (m_ModelHash != hash)
				{
					m_Handle = m_Handle == m_HandleA ? m_HandleB : m_HandleA;
					Unload();
					m_Handle.LoadAsync(result);
					m_HairColor = result.HairColor;
					m_SkinColor = result.SkinColor;
					m_MaskColor100 = result.MaskColor100;
					m_MaskColor075 = result.MaskColor075;
					m_MaskColor050 = result.MaskColor050;
					m_MaskColor025 = result.MaskColor025;
					m_ProportionParameters = new Combat.ProportionParameters();
					m_ProportionParameters.ImportFromAssetResult(result);
					m_ProportionParameters.ScaleHead *= result.MapScaleHead;
					m_RootScale = new UnityEngine.Vector3(result.MapScaleAll, result.MapScaleAll, result.MapScaleAll);
					m_WingScale = new UnityEngine.Vector3(result.MapScaleWing, result.MapScaleWing, result.MapScaleWing);
					m_Sound = result.Sound;
					m_LoadMode = LoadMode.Loading;
					m_ModelHash = hash;
					m_DirtyFlags |= (DirtyFlags)2;
					return true;
				}
			}

			return false;
		}

		private bool TryDestroy(ref GameObject go)
		{
			if (go != null)
			{
				Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
				for (int i = 0; i < renderers.Length; i++)
				{
					Renderer renderer = renderers[i];
					for (int j = 0; j < renderer.materials.Length; j++)
					{
						UnityEngine.Object.Destroy(renderer.materials[j]);
						renderer.materials[j] = null;
					}
				}

				UnityEngine.Object.Destroy(go);
				go = null;
				return true;
			}

			return false;
		}

		private void OnDestroy()
		{
			Unload();
			m_HandleA.Release();
			m_HandleB.Release();
		}

		public void Unload()
		{
			m_Joint = null;
			m_IsVisible = true;
			m_LoadMode = LoadMode.None;
			m_Body = null;
			m_Ride = null;
			m_Head = null;
			m_Animators = null;
			m_WingL = null;
			m_WingR = null;
			m_EquipItem = null;
			m_ForceItem = null;
			m_ModelHash = 0;
			m_EquipHash = 0;
			m_Handle.Release();
			for (int i = 0; i < m_Materials.Count; i++)
			{
				foreach (Material material in m_Materials)
				{
					if (material != null)
					{
						UnityEngine.Object.Destroy(material);
					}
				}
			}

			m_Renderers.Clear();
			m_Materials.Clear();
			m_SkinnedMeshRenderers = null;
			TryDestroy(ref m_LeftHandObject);
			TryDestroy(ref m_RightHandObject);
			Ut.DestroyChildObject(gameObject);
		}

		private void UpdateVisible()
		{
			if (m_Unit != null)
			{
				bool visible;
				if (m_Unit.NotStatus((Unit.Status)0x1e000))
				{
					visible = m_Alpha != 0f;
					if (visible == m_IsVisible)
					{
						return;
					}
				}
				else
				{
					if (!m_IsVisible)
					{
						return;
					}

					visible = false;
				}

				UpdateVisible(visible);
				m_IsVisible = visible;
			}
		}

		private void UpdateVisible(bool visible)
		{
			System.Collections.Generic.List<UnityEngine.Renderer>.Enumerator enumerator = m_Renderers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UnityEngine.Renderer renderer = enumerator.Current;
				if (renderer != null)
				{
					renderer.enabled = visible;
				}
			}

			enumerator.Dispose();
		}

		private void TickColor()
		{
			if (m_InterpolatorShine.Tick())
			{
				if (m_InterpolatorShine.IsStability && (m_DirtyFlags & DirtyFlags.Bright) == 0)
				{
					m_InterpolatorShine.SetCurve(Curve.Type.Accel);
					m_InterpolatorShine.Set(0f, m_InterpolatorShine.Time + m_InterpolatorShine.Time);
				}

				m_DirtyFlags |= DirtyFlags.Shine;
			}

			if (m_InterpolatorFader.Tick())
			{
				m_DirtyFlags |= DirtyFlags.Alpha;
			}

			if (m_InterpolatorGoder.Tick())
			{
				m_DirtyFlags |= DirtyFlags.Alpha;
			}

			if (m_MapAlpha != CustomRP.Settings.GetCustomAlpha(CustomRP.Settings.CustomAlphaType.MapUI))
			{
				m_MapAlpha = CustomRP.Settings.GetCustomAlpha(CustomRP.Settings.CustomAlphaType.MapUI);
				m_DirtyFlags |= DirtyFlags.Alpha;
			}
		}

		private void UpdateColor()
		{
			ColorFlags colorFlags = 0;
			if (m_Unit != null)
			{
				if (m_Unit.GetStatus().Test(Unit.Status.Fixed) || m_Unit.GetStatus().Test(Unit.Status.RelayLeave))
				{
					colorFlags = ColorFlags.Fixed;
				}

				if (m_Unit.GetStatus().Test(Unit.Status.DangerShowing))
				{
					colorFlags |= ColorFlags.Danager;
				}

				Force force = m_Unit.Force;
				if (force != null)
				{
					Force.Type forceType = force.ForceType;
					if (forceType == Force.Type.Enemy)
					{
						colorFlags |= ColorFlags.Enemy;
					}

					if (forceType == Force.Type.Ally)
					{
						colorFlags |= ColorFlags.Ally;
					}
				}
			}

			if (colorFlags != m_ColorFlags)
			{
				CommitColor(colorFlags);
				m_ColorFlags = colorFlags;
			}

			if ((m_DirtyFlags & DirtyFlags.Shine) != 0)
			{
				SetMaterialColor("_GameEmissionColor", new Color(m_InterpolatorShine, m_InterpolatorShine, m_InterpolatorShine, 1f));
				m_DirtyFlags &= ~DirtyFlags.Shine;
			}

			if ((m_DirtyFlags & DirtyFlags.Alpha) != 0)
			{
				float alpha = (float)m_InterpolatorFader * (float)m_InterpolatorGoder * m_MapAlpha;
				m_Alpha = alpha;
				SetMaterialAlpha(alpha);
				m_DirtyFlags &= ~DirtyFlags.Alpha;
			}
		}

		private void CommitColor(ColorFlags flags)
		{
			UnityEngine.Color color = UnityEngine.Color.white;
			float acted = 0f;
			if (((uint)flags & 1U) != 0)
			{
				acted = 1f;
			}

			float danger = 0f;
			if (((uint)flags & 2U) != 0)
			{
				danger = 0.5f;
			}

			SetMaterialFloat("_ActedBlendRate", acted);
			SetMaterialFloat("_DangerShowingBlendRate", danger);
			if (AssetTable.HasColor(m_HairColor))
			{
				SetMaterialColor("MtHair", "_Color", color * m_HairColor);
				SetMaterialColor("MtoHair", "_Color", color * m_HairColor);
			}

			if (AssetTable.HasColor(m_SkinColor))
			{
				SetMaterialColor("MtSkin", "_Color", color * m_SkinColor);
				SetMaterialColor("MtoSkin", "_Color", color * m_SkinColor);
			}

			if (AssetTable.HasColor(m_MaskColor100))
			{
				SetMaterialColor("_ColorChangeMask100", m_MaskColor100);
			}

			if (AssetTable.HasColor(m_MaskColor075))
			{
				SetMaterialColor("_ColorChangeMask075", m_MaskColor075);
			}

			if (AssetTable.HasColor(m_MaskColor050))
			{
				SetMaterialColor("_ColorChangeMask050", m_MaskColor050);
			}

			if (AssetTable.HasColor(m_MaskColor025))
			{
				SetMaterialColor("_ColorChangeMask025", m_MaskColor025);
			}

			int group = CustomRP.Settings.GetSilhouetteColorGroup(0);
			if ((((uint)flags >> 2) & 1) != 0)
			{
				group = CustomRP.Settings.GetSilhouetteColorGroup(1);
			}
			else if ((((uint)flags >> 3) & 1) != 0)
			{
				group = CustomRP.Settings.GetSilhouetteColorGroup(2);
			}

			SetMaterialFloat("_SilhouetteColorGroup", (float)group);
		}

		private void UpdateWeight()
		{
			if (m_SkinnedMeshRenderers == null)
			{
				return;
			}

			UnityEngine.SkinQuality quality = ViewMode.GetBmapSkinQuality();
			if (m_SkinQuality != quality)
			{
				foreach (UnityEngine.SkinnedMeshRenderer renderer in m_SkinnedMeshRenderers)
				{
					if (renderer != null)
					{
						renderer.quality = quality;
					}
				}

				m_SkinQuality = quality;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void PreTick()
		{
			if (m_LoadMode == LoadMode.Loading)
			{
				if (!m_Handle.IsLoading())
				{
					CommitModel();
					m_LoadMode = LoadMode.Done;
				}
			}

			if (m_LoadMode != LoadMode.Done)
			{
				return;
			}

			if ((m_DirtyFlags & DirtyFlags.Renderer) != 0)
			{
				CommitRenader();
				m_DirtyFlags &= ~DirtyFlags.Renderer;
			}

			UpdateWeight();
			TickColor();
			UpdateAnim();
			if ((m_DirtyFlags & DirtyFlags.Speed) != 0)
			{
				UnitAnim.SetSpeed(m_Animators, m_Speed);
				m_DirtyFlags &= ~DirtyFlags.Speed;
			}

			UpdateColor();
			UpdateVisible();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void PostTick()
		{
			if (m_LoadMode == (LoadMode)2)
			{
				CommitProportion();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public UnitAnim.Types GetAnim()
		{
			return m_PlayAnim;
		}

		[MethodImpl((MethodImplOptions)256)]
		public UnitAnim.Types GetIdleAnim()
		{
			return m_IdleAnim;
		}

		public void SetIdleAnim(UnitAnim.Types type, UnitAnim.Times time = UnitAnim.Times.Normal)
		{
			if (m_IdleAnim != type)
			{
				UnitAnim.Types old = m_IdleAnim;
				m_IdleAnim = type;
				if (m_PlayAnim != old)
				{
					if (UnitAnim.GetPriority(type) <= UnitAnim.GetPriority(m_PlayAnim))
					{
						return;
					}

					type = m_IdleAnim;
				}

				if (m_PlayAnim == type && UnitAnim.IsLoop(type))
				{
					return;
				}

				m_PlayAnim = type;
				m_PlayTime = time;
				m_DirtyFlags |= (DirtyFlags)2;
			}
		}

		public void PlayAnim(UnitAnim.Types type, UnitAnim.Times time = UnitAnim.Times.Normal)
		{
			if (m_PlayAnim == type && UnitAnim.IsLoop(type))
			{
				return;
			}

			m_PlayAnim = type;
			m_PlayTime = time;
			m_DirtyFlags |= (DirtyFlags)2;
		}

		private GameObject Instantiate(GameObject go, string name)
		{
			if (go != null)
			{
				if (m_Root != null)
				{
					UnityEngine.Transform parent = Ut.FindChildTransform(m_Root.transform, name);
					if (parent != null)
					{
						return UnityEngine.Object.Instantiate<UnityEngine.GameObject>(go, parent, false);
					}
				}
			}

			return null;
		}

		private void InstantiateLeftWeapon(GameObject go)
		{
			TryDestroy(ref m_LeftHandObject);
			m_LeftHandObject = Instantiate(go, "l_wpn1_loc");
			m_DirtyFlags |= (DirtyFlags)0x14;
			m_ColorFlags |= (ColorFlags)0x10;
		}

		private void InstantiateRightWeapon(GameObject go)
		{
			TryDestroy(ref m_RightHandObject);
			m_RightHandObject = Instantiate(go, "r_wpn1_loc");
			m_DirtyFlags |= (DirtyFlags)0x14;
			m_ColorFlags |= (ColorFlags)0x10;
		}

		private void UpdateWeapon(ItemData equipItem)
		{
			if (m_EquipItem == equipItem)
			{
				return;
			}

			if (m_Unit == null)
			{
				return;
			}

			AssetTable.Shared.Setup(UnitActor.GetAssetMode(), m_Unit.Person, m_Unit.Job, equipItem, System.Array.Empty<string>());
			int equipHash = AssetTable.Shared.GetHashCode();
			if (m_EquipHash != equipHash)
			{
				TryDestroy(ref m_LeftHandObject);
				TryDestroy(ref m_RightHandObject);
				if (string.IsNullOrEmpty(AssetTable.Shared.LeftHand))
				{
					m_Handle.LeftHandPrefab.Release();
				}
				else
				{
					m_Handle.LeftHandPrefab.LoadAsync(GetAssetPath("Item/Wep", AssetTable.Shared.LeftHand, System.Array.Empty<string>()), InstantiateLeftWeapon);
				}

				if (string.IsNullOrEmpty(AssetTable.Shared.RightHand))
				{
					m_Handle.RightHandPrefab.Release();
				}
				else
				{
					m_Handle.RightHandPrefab.LoadAsync(GetAssetPath("Item/Wep", AssetTable.Shared.RightHand, System.Array.Empty<string>()), InstantiateRightWeapon);
				}

				m_DirtyFlags |= (DirtyFlags)4;
			}

			AssetTable.Shared.Clear();
			ItemData prevItem = m_EquipItem;
			int prevKind = prevItem != null ? (int)prevItem.Kind : 0;
			if ((equipItem == null ? prevKind != 0 : prevKind != (int)equipItem.Kind) && UnitAnim.IsLoop(m_PlayAnim))
			{
				m_DirtyFlags |= (DirtyFlags)2;
			}

			m_EquipItem = equipItem;
			m_EquipHash = equipHash;
		}

		private void UpdateAnim()
		{
			if (m_Unit != null)
			{
				ItemData item;
				if (m_GodUnit == null)
				{
					item = m_ForceItem;
					if (item == null)
					{
						UnitItemList itemList = m_Unit.ItemList;
						int index = itemList.GetIndexEquipped();
						UnitItem unitItem = index < 0 ? null : itemList[index];
						item = unitItem == null ? null : unitItem.GetData();
					}
				}
				else
				{
					item = null;
				}

				UpdateWeapon(item);
			}

			DirtyFlags dirtyFlags;
			if ((m_DirtyFlags & DirtyFlags.Animation) == 0)
			{
				if (!UnitAnim.IsExitToIdle(m_PlayAnim))
				{
					return;
				}

				if (!UnitAnim.IsFinished(m_Animators, UnitAnim.Times.Fast))
				{
					return;
				}

				UnitAnim.Types type = m_IdleAnim;
				if (m_PlayAnim == type)
				{
					if (UnitAnim.IsLoop(type))
					{
						return;
					}
				}

				m_PlayTime = UnitAnim.Times.Normal;
				dirtyFlags = m_DirtyFlags | DirtyFlags.Animation;
				m_PlayAnim = type;
			}
			else
			{
				UnitAnim.Play(m_Animators, m_PlayAnim, m_EquipItem != null ? m_EquipItem.Kind : ItemData.Kinds.None, m_PlayTime);
				dirtyFlags = m_DirtyFlags & ~DirtyFlags.Animation;
			}

			m_DirtyFlags = dirtyFlags;
		}

		private void CommitProportion()
		{
			if (m_Root != null)
			{
				m_Root.transform.localScale = m_RootScale;
			}

			if (m_Joint != null)
			{
				m_ProportionParameters.Calculate(m_Joint);
			}

			if (m_WingL != null)
			{
				m_WingL.localScale = m_WingScale;
			}

			if (m_WingR != null)
			{
				m_WingR.localScale = m_WingScale;
			}

			if (m_Trans)
			{
				if (m_Trans.localPosition != UnityEngine.Vector3.zero)
				{
					m_Trans.localPosition = UnityEngine.Vector3.zero;
				}
			}
		}

		public void OnGameColorValidate()
{}
		public Vector3 GetEffectPosition()
		{
			Transform lookAt = Ut.FindChildTransform(transform, "lookAt_loc");
			if (lookAt != null)
			{
				return lookAt.position;
			}

			return transform.position + new Vector3(0f, 1.25f, 0f);
		}
	}
}
