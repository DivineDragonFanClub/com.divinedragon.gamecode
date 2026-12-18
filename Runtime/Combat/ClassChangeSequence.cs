using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	public class ClassChangeSequence : SingletonProcInst<ClassChangeSequence>
	{

		private const string SceneName = "ClassChangeZone_01";
		private readonly App.Unit m_Before;
		private readonly App.Unit m_After;

		private readonly CharacterGameStatus[] m_Status;
		private readonly Character[] m_Characters;
		private ResourceHandle m_ZoneHandle;
		private List<GameObject> m_GameObjects;
		protected override string GlobalAssetPath
		{
			get
			{
				return "Effects/Field/ClassChange/ClassChangeCommon/Prefabs/Change_Light_01";
			}
		}

		public static bool IsExist()
		{
			return Proc.FindByClass<ClassChangeSequence>() != null;
		}

		private IEnumerator Load()
		{
			UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
			InstanceCache instanceCache = UnityEngine.Object.FindObjectOfType<InstanceCache>();
			UnityEngine.GameObject instanceCacheObject = instanceCache ? instanceCache.gameObject : null;
			foreach (UnityEngine.GameObject rootGameObject in activeScene.GetRootGameObjects())
			{
				if (rootGameObject.activeSelf && !(rootGameObject == instanceCacheObject))
				{
					rootGameObject.SetActive(false);
					m_GameObjects.Add(rootGameObject);
				}
			}

			m_ZoneHandle = new App.ResourceHandle();
			m_ZoneHandle.LoadSceneAsync("ClassChangeZone_01", UnityEngine.SceneManagement.LoadSceneMode.Additive);
			while (m_ZoneHandle.IsLoading())
			{
				yield return null;
			}

			UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.GetSceneByName("ClassChangeZone_01"));
			UnityEngine.Object.Instantiate(PublicObject.GetAsset<UnityEngine.GameObject>("ClassChangeCameras"));
			App.RenderManager.PushRenderScale(1f);
			LoadGlobalAssetAsync();
			SetupGameStatus();
			BaseCombatLocation baseCombatLocation = BaseCombatLocation.CreateLocator(null);
			baseCombatLocation.Calculate(m_Status);
			IEnumerator before = CreateCharacter(0, unchecked((PreloadAnims)0x100000000L), baseCombatLocation, true);
			IEnumerator after = CreateCharacter(1, unchecked((PreloadAnims)0x210000000L), baseCombatLocation, false);
			bool isLoading = true;
			do
			{
				isLoading = false;
				isLoading |= before.MoveNext();
				isLoading |= after.MoveNext();
				isLoading |= IsLoadingGlobalAsset();
				yield return null;
			}
			while (isLoading);
			App.SingletonClass<MapCamera>.Bind();
			SingletonMonoBehaviour<CameraManager>.Instance.BeginCamera(m_Characters, false);
			int detailLayer = UnityEngine.LayerMask.NameToLayer("Map_Detail");
			int commonLayer = UnityEngine.LayerMask.NameToLayer("Map_Common");
			UnityEngine.Camera mainCamera = UnityEngine.Camera.main;
			mainCamera.cullingMask &= ~((1 << commonLayer) | (1 << detailLayer));
		}

		private void SetupGameStatus()
		{
			m_Status[0].Import(m_Before, true, new string[] { "クラスチェンジ中" });
			m_Status[0].RemoveWeapons();
			m_Status[1].Import(m_After, true, System.Array.Empty<string>());
		}

		private IEnumerator CreateCharacter(int side, PreloadAnims preloadAnim, BaseCombatLocation locator, bool visible)
		{
			Character chara = m_Characters[side] = CharacterFactoryAsync.Create(m_Status[side].Appearance, null, false);
			chara.gameObject.name = side == 0 ? "before" : "after";
			chara.GameStatus = m_Status[side];
			chara.Builder.Appearance.AnimSet.PreloadAnims = preloadAnim;
			while (!chara.Builder.IsDone)
			{
				yield return null;
			}

			chara.Builder.Appearance.LoadAnimSetAsync();
			while (chara.Builder.Appearance.AnimSet.IsLoading())
			{
				yield return null;
			}

			chara.Builder.SetupAnimatorWithDAOC();
			chara.SetupForCombat(0);
			locator.Locate(m_Characters, LocationParams.LocateStyle.None);
			chara.DitherFade.SetFadeAlpha(visible ? 1f : 0f);
			chara.IKFoot.SetActive(false);
			if (side == 0)
			{
				chara.SignalObserver.StopFootstepObservers();
				chara.Signal.Subject羽ばたき.OnCompleted();
			}
		}
	}
}
