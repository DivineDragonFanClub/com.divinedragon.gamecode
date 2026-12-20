using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterBuilder : CharacterAssetForm
	{
		public GameObject Body { get; private set; }
		public GameObject Dress { get; private set; }
		public GameObject Head { get; private set; }
		public GameObject Hair { get; private set; }
		public GameObject Left { get; private set; }
		public GameObject Right { get; private set; }
		public GameObject Ride { get; private set; }
		public GameObject Ridress { get; private set; }
		public AnimatorOverrideController BodyAOC { get; private set; }
		public AnimatorOverrideController RideAOC { get; private set; }
		public LaunchBehaviour Magic { get; private set; }
		public PrivateEffectCatalog PrivateEffectCatalog { get; private set; }

		private DressUtility dressUt;
		private List<Renderer> m_CachedRenderers;
		private List<Renderer> m_CachedShadowRenderers;
		public ItemData.Kinds WeaponKind { get; private set; }

		private string weaponName;
		private bool m_bVisible;
		public GameObject MainWeapon
		{
			get
			{
				return Right ? Right : Left;
			}
		}

		public Transform MainHand
		{
			get
			{
				GameObject gameObject = Right ? Right : Left;
				if ((object)gameObject != null)
				{
					return gameObject.transform.parent;
				}

				return null;
			}
		}

		public string WeaponName
		{
			get
			{
				if (Kaneko.IsNull(weaponName))
				{
					GameObject weapon = Right ? Right : Left;
					WeaponName = weapon?.name;
				}

				return weaponName;
			}

			set
			{
				weaponName = value;
				if (Kaneko.IsNull(value))
				{
					WeaponKind = App.ItemData.Kinds.None;
					return;
				}

				if (value.Contains("_Sw"))
				{
					WeaponKind = App.ItemData.Kinds.Sword;
				}
				else if (value.Contains("_Lc"))
				{
					WeaponKind = App.ItemData.Kinds.Lance;
				}
				else if (value.Contains("_Ax"))
				{
					WeaponKind = App.ItemData.Kinds.Axe;
				}
				else if (value.Contains("_Dg"))
				{
					WeaponKind = App.ItemData.Kinds.Dagger;
				}
				else if (value.Contains("_Bw"))
				{
					WeaponKind = App.ItemData.Kinds.Bow;
				}
				else if (value.Contains("_Mg"))
				{
					WeaponKind = App.ItemData.Kinds.Magic;
				}
				else if (value.Contains("_Rd"))
				{
					WeaponKind = App.ItemData.Kinds.Rod;
				}
				else if (value.Contains("_Ft"))
				{
					WeaponKind = App.ItemData.Kinds.Fist;
				}
			}
		}

		public bool IsBrawl
		{
			get
			{
				return Appearance.IsBrawl;
			}
		}

		public bool IsFlying
		{
			get
			{
				return Appearance.IsFlying;
			}
		}

		public bool IsVisible
		{
			get
			{
				return m_bVisible;
			}

			set
			{
				if (m_bVisible != value)
				{
					SetVisibleForced(value);
					return;
				}
			}
		}

		private void OnDestroy()
		{
			Appearance.Dispose();
		}

		public float GetTall()
		{
			return Appearance.GetTall();
		}

		protected override IEnumerator CoBuildHierarchy()
		{
			if (this == null)
			{
				yield break;
			}

			bool b = false;
			InvalidateCachedRenderersList();
			using (new Timer(b, "1.BaseHierarchy"))
			{
				RepairAOC();
				BuildBaseHierarchy();
				SetVisibleForced(false);
				InvalidateCachedRenderersList();
			}

			yield return null;
			if (this == null)
			{
				yield break;
			}

			using (new Timer(b, "2.HeadHairAndWeapons"))
			{
				AttachHeadHairAndWeapons();
				SetVisibleForced(false);
				InvalidateCachedRenderersList();
			}

			yield return null;
			if (this == null)
			{
				yield break;
			}

			if (Ride)
			{
				using (new Timer(b, "3.Ridress"))
				{
					AttachRidress();
					SetVisibleForced(false);
					InvalidateCachedRenderersList();
				}

				yield return null;
				if (this == null)
				{
					yield break;
				}
			}

			using (new Timer(b, "4.Dress"))
			{
				AttachDress();
				SetVisibleForced(false);
				InvalidateCachedRenderersList();
			}

			yield return null;
			if (this == null)
			{
				yield break;
			}

			using (new Timer(b, "5.Others"))
			{
				Others();
				SetVisibleForced(false);
				InvalidateCachedRenderersList();
			}

			if (GetComponent<Animator>() && !InitialInvisibility)
			{
				SetVisibleForced(true);
			}

			isBuilding_WatchFromCharacterAssetForm = false;
		}

		protected override void BuildHierarchy()
		{
			using (Timer timer = new Timer("BuildHierarchy"))
			{
				m_CachedRenderers.Clear();
				BuildBaseHierarchy();
				AttachHeadHairAndWeapons();
				if (Ride)
				{
					AttachRidress();
				}

				AttachDress();
				Others();
			}
		}

		private void BuildBaseHierarchy()
		{
			PrivateEffectCatalog = Appearance[8].Asset as PrivateEffectCatalog;
			Body = GetGO(Appearance[0]);
			Ride = GetGO(Appearance[4]);
			if (Body == null)
			{
				return;
			}

			if (Ride)
			{
				Attach(Ride, transform);
				Attach(Body, Kaneko.FindInChildren(transform, "c_ride_loc"));
			}
			else
			{
				Attach(Body, transform);
			}

			if (Appearance.AnimSet == null || Appearance.AnimSet.PreloadAnims.IsFullLoadable())
			{
				SetupAnimatorWithAOC();
			}

			Magic = Appearance[9].InstanceAsGo?.GetComponent<LaunchBehaviour>();
			if (Magic)
			{
				Magic.transform.SetParent(Body.transform, false);
			}
		}

		public void SetupAnimatorWithDAOC()
		{
			SetupAnimatorWithAOC();
			Character character = GetComponent<Character>();
			Animator bodyAnimator = character.BodyAnimator;
			if (bodyAnimator != null)
			{
				bodyAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}

			if (!(Ride == null))
			{
				CharacterAnimset animset = Appearance.AnimSet;
				if (animset != null && animset.Has(0x47b10ddc))
				{
					CombatWorld world = CombatWorld.Instance;
					if (!(world == null))
					{
						CombatRecord record = world.Record;
						if (record != null && !record.CombatStyle.NoneOf(CombatStyle.Dive))
						{
							Animator rideAnimator = character.GetComponent<Animator>();
							Animator animator = Body.GetComponent<Animator>();
							if (!(animator == null) && !(rideAnimator == null))
							{
								animator.Play(0x47b10ddc);
								rideAnimator.Play(0x47b10ddc);
							}
						}
					}
				}
			}

			character.Observable.OnSetupDone.OnNext(character);
		}

		private void SetupAnimatorWithAOC()
		{
			Animator animator = GetComponent<Animator>();
			if (animator)
			{
				return;
			}

			CharacterAppearance appearance = Appearance;
			if (appearance.AnimSet != null)
			{
				appearance.AnimSet.MakeDAOC(appearance);
				appearance = Appearance;
			}

			if (appearance[10].Asset)
			{
				BodyAOC = appearance[10].Asset as AnimatorOverrideController;
				if (Ride)
				{
					RideAOC = appearance[11].Asset as AnimatorOverrideController;
				}

				if (Body)
				{
					if (BodyAOC)
					{
						bool bodyAOCIsNull = BodyAOC == null;
						bool rideAOCIsNull = RideAOC == null;
						if (Ride && RideAOC)
						{
							SetupBaseAnimator(Ride, gameObject, RideAOC, false);
							SetupRiderAnimator(Body, BodyAOC, true);
						}
						else
						{
							SetupBaseAnimator(Body, gameObject, BodyAOC, true);
						}
					}
				}
			}

			if (InitialInvisibility)
			{
				return;
			}

			SetVisibleForced(true);
		}

		private void AttachHeadHairAndWeapons()
		{
			Head = Appearance[2].InstanceAsGo;
			Hair = Appearance[3].InstanceAsGo;
			Left = Appearance[6].InstanceAsGo;
			Right = Appearance[7].InstanceAsGo;
			WeaponName = (Right ? Right : Left)?.name;
			Transform headLoc = Kaneko.FindInChildren(transform, "c_head_loc");
			if (Head)
			{
				Attach(Head, headLoc);
			}

			if (Hair)
			{
				Attach(Hair, headLoc);
			}

			dressUt = new DressUtility(transform);
			GameObject original = PrivateEffectCatalog?.TrailMeshPrefab;
			if (Right)
			{
				Attach(Right, dressUt["r_wpn1_loc"]);
				Transform trailRoot = Kaneko.FindInChildren(Right.transform, "TrailRoot");
				if (trailRoot)
				{
					if (original)
					{
						Instantiate(original, Right.transform);
					}
				}
			}

			if (Left)
			{
				Attach(Left, dressUt["l_wpn1_loc"]);
				Transform trailRoot = Kaneko.FindInChildren(Left.transform, "TrailRoot");
				if (trailRoot)
				{
					if (original)
					{
						Instantiate(original, Left.transform);
					}

					ReplaceGOName(Left, "TrailRoot", "l_trail_root");
					ReplaceGOName(Left, "TrailTip", "l_trail_tip");
					return;
				}
			}
		}

		public override void UnloadD(Transform chr)
		{
			base.UnloadD(chr);
			BodyAOC = null;
			RideAOC = null;
		}

		private void Others()
		{
			for (int i = 0; i < Appearance.AccTargets.Length; i++)
			{
				AttachAccessory(i);
			}

			BuildProportion();
			Appearance.ModifyColors(gameObject);
			CharacterJoint joint = GetComponent<CharacterJoint>();
			if (joint)
			{
				joint.ImportCacheFromHierarchyCache(dressUt.Cache);
				joint.RunScheduler();
			}

			SkinnedMeshRenderer[] meshes = GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < meshes.Length; i++)
			{
				if (meshes[i].name.StartsWith("ShadowMesh"))
				{
					meshes[i].forceMatrixRecalculationPerRender = true;
				}
			}

			dressUt = null;
		}

		private GameObject GetGO(CharacterAsset asset)
		{
			GameObject go = asset.InstanceAsGo;
			if (go)
			{
				Animator animator = go.GetComponent<Animator>();
				if (animator)
				{
					animator.enabled = false;
				}
			}

			return go;
		}

		private void RepairAOC()
		{
		}

		private void AttachRidress()
		{
			Ridress = Appearance[5].InstanceAsGo;
			if (Ridress)
			{
				SkinnedMeshRenderer[] dressMeshes = Ridress.GetComponentsInChildren<SkinnedMeshRenderer>();
				if (dressMeshes != null && dressMeshes.Length != 0)
				{
					Transform ride = Kaneko.FindInChildren(Ridress.transform, "c_trans_ride");
					if (ride)
					{
						dressUt.TransplantDressOnlyBones(ride);
						dressUt.TransplantSkinnedMesh(Ridress, dressMeshes, "meshRideGP");
					}
				}
			}
		}

		private void AttachDress()
		{
			Dress = GetGO(Appearance[1]);
			string parentName = "meshGP";
			if (Dress)
			{
				SkinnedMeshRenderer[] dressMeshes = Dress.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				if (dressMeshes != null && dressMeshes.Length != 0)
				{
					Transform root = Dress.transform.FindInChildren("c_trans");
					if (root == null)
					{
						root = Dress.transform.FindInChildren("c_trans_ride");
						parentName = "meshRideGP";
					}

					if (root)
					{
						dressUt.TransplantDressOnlyBones(root);
						dressUt.TransplantSkinnedMesh(Dress, dressMeshes, parentName);
					}
				}
			}
		}

		private void BuildProportion()
		{
			CharacterProportion proportion = GetComponent<CharacterProportion>();
			if (proportion)
			{
				if (Body == null)
				{
					return;
				}

				proportion.ProportionParameters.CopyFrom(Appearance.Proportion);
				proportion.ProportionParameters.ImportLegScaleParamsFromModel(Body.transform);
			}
		}

		private void AttachAccessory(int i)
		{
			ParticleBugfixComponent bugfix;
			string targetName = Appearance.AccTargets[i];
			if (Kaneko.IsNull(targetName))
			{
				return;
			}

			Transform parent = transform.FindInChildren(targetName);
			GameObject go = Appearance[i + 12].Instantiate(parent) as GameObject;
			if (go == null)
			{
				return;
			}

			Transform t = go.transform;
			t.SetParent(null);
			t.localPosition = Vector3.zero;
			t.localRotation = Quaternion.identity;
			t.localScale = Vector3.one;
			if (go.TryGetComponent<ParticleBugfixComponent>(out bugfix))
			{
				dressUt.TransplantMesh(go, Body.name);
				bugfix.Wakeup(parent);
			}
			else
			{
				SkinnedMeshRenderer[] dressMeshes = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				if (dressMeshes == null || dressMeshes.Length == 0)
				{
					dressUt.TransplantMesh(go, targetName);
				}
				else
				{
					dressUt.TransplantDressOnlyBones(go.transform);
					dressUt.TransplantSkinnedMesh(go, dressMeshes, targetName);
				}
			}
		}

		private static void Validate(AnimatorOverrideController aoc)
		{
			if (aoc == null)
			{
				return;
			}
		}

		private static void ReplaceGOName(GameObject go, string src, string dst)
		{
			if (go == null)
			{
				return;
			}

			Transform transform = Kaneko.FindInChildren(go.transform, src);
			if (transform)
			{
				transform.name = dst;
			}
		}

		private static void SetupBaseAnimator(GameObject srcGO, GameObject dstGO, AnimatorOverrideController aoc, bool needListener)
		{
			Animator component = srcGO.GetComponent<Animator>();
			Animator animator = dstGO.AddComponent<Animator>();
			animator.avatar = component.avatar;
			animator.cullingMode = component.cullingMode;
			animator.applyRootMotion = true;
			animator.runtimeAnimatorController = aoc;
			TalkCharacterSignal signal;
			if (needListener && !dstGO.TryGetComponent<TalkCharacterSignal>(out signal))
			{
				dstGO.AddComponent<CharacterSignal>();
			}
		}

		private static void SetupRiderAnimator(GameObject go, AnimatorOverrideController aoc, bool needListener)
		{
			Animator component = go.GetComponent<Animator>();
			component.enabled = true;
			component.runtimeAnimatorController = aoc;
			component.applyRootMotion = false;
			if (needListener)
			{
				go.AddComponent<CharacterSignal>();
			}
		}

		public void SetVisibleForced(bool value)
		{
			m_bVisible = value;
			if (m_CachedRenderers.Count == 0)
			{
				MakeCachedRenderersList();
			}

			int layer = value ? Layer.Shift.Renderer : Layer.Shift.Invisible;
			foreach (UnityEngine.Renderer renderer in m_CachedRenderers)
			{
				if (renderer)
				{
					renderer.gameObject.layer = layer;
				}
			}

			int shadowLayer = value ? Layer.Shift.Shadow : Layer.Shift.Invisible;
			foreach (UnityEngine.Renderer renderer in m_CachedShadowRenderers)
			{
				if (renderer)
				{
					renderer.gameObject.layer = shadowLayer;
				}
			}

			UnityEngine.ParticleSystem[] particles = GetComponentsInChildren<UnityEngine.ParticleSystem>();
			if (value)
			{
				for (int i = 0; i < particles.Length; i++)
				{
					particles[i].Play(true);
				}

				UTJ.ISpringManager[] springs = GetComponentsInChildren<UTJ.ISpringManager>();
				for (int i = 0; i < springs.Length; i++)
				{
					springs[i].ResetSimulation();
				}
			}
			else
			{
				for (int i = 0; i < particles.Length; i++)
				{
					particles[i].Stop(true, UnityEngine.ParticleSystemStopBehavior.StopEmitting);
				}
			}
		}

		private void MakeCachedRenderersList()
		{
			m_CachedRenderers.Clear();
			m_CachedShadowRenderers.Clear();
			Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in renderers)
			{
				if (renderer.name.StartsWith("ShadowMesh"))
				{
					m_CachedShadowRenderers.Add(renderer);
				}
				else
				{
					m_CachedRenderers.Add(renderer);
				}
			}
		}

		private void InvalidateCachedRenderersList()
		{
			m_CachedRenderers.Clear();
		}

		public CharacterBuilder()
		{
			m_CachedRenderers = new List<Renderer>(16);
			m_CachedShadowRenderers = new List<Renderer>(2);
			Appearance = new CharacterAppearance();
		}
	}
}
