using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using App.Talk3D;
using Combat;
using UnityEngine;
using UnityEngine.Rendering.Universal.Custom;
using UnityEngine.UI;

namespace App
{
	public class UnitInfoWindowCharaModel
	{

		private static readonly string PrefabPath = "UI/Common/UnitInfo/Prefabs/UnitInfoWindowCharaModel";
		private static readonly int AnimHashIsCharaOnly = Animator.StringToHash("IsCharaOnly");
		private static readonly int AnimHashIsStandBy = Animator.StringToHash("IsStandBy");
		private static readonly int AnimHashIsTransition = Animator.StringToHash("IsTransition");
		private static readonly int AnimHashIsTransparent = Animator.StringToHash("IsTransparent");
		private static readonly int AnimHashBasicFace = Animator.StringToHash("Status");
		private static readonly int AnimHashBasicBody = Animator.StringToHash("Status");
		private static readonly int AnimHashRingSelectFace = Animator.StringToHash("Relax");
		private static readonly int AnimHashRingSelectBody = Animator.StringToHash("RelaxLoop");
		private static readonly int AnimHashFortuneTellingBodyIdle = Animator.StringToHash("IdleNormal");
		private static readonly int AnimHashFortuneTellingFaceGood = Animator.StringToHash("Smile");
		private static readonly int AnimHashFortuneTellingBodyGood = Animator.StringToHash("EmoJoy");
		private static readonly int AnimHashFortuneTellingFaceBad = Animator.StringToHash("Sad");
		private static readonly int AnimHashFortuneTellingBodyBad = Animator.StringToHash("EmoSad");
		private static readonly int AnimHashStandByFace = Animator.StringToHash("StandBy");
		private static readonly int AnimHashStandByFacePain = Animator.StringToHash("Pain");
		private static readonly int AnimHashStandByBodyNoWeapon = Animator.StringToHash("StandBy-No1");
		private static readonly int[] StandByAnimeHashTable = new int[19]
		{
			Animator.StringToHash(""),
			Animator.StringToHash("StandBy-Sw1"),
			Animator.StringToHash("StandBy-Lc1"),
			Animator.StringToHash("StandBy-Ax1"),
			Animator.StringToHash("StandBy-Bw1"),
			Animator.StringToHash("StandBy-Dg1"),
			Animator.StringToHash("StandBy-Mg1"),
			Animator.StringToHash("StandBy-No1"),
			Animator.StringToHash("StandBy-Ft1"),
			Animator.StringToHash("StandBy-No1"),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash(""),
			Animator.StringToHash("")
		};
		private TResourceHandle<GameObject> m_PrefabHandle;
		private GameObject m_GameObject;
		private GameObject m_CameraObject;
		private RenderTexture m_RenderTexture;
		private CustomOffscreenCamera m_OffscreenCamera;
		private UnitInfoWindowCharaUpdater m_CharaUpdater;
		private Unit m_NextLoadUnit;
		private GodUnit m_NextLoadGod;
		private App.Talk3D.CharacterFactoryAsync.onLoad m_NextCallback;
		private IDisposable m_LoadProcess;
		private Character m_Chara;
		private const float c_LookSpeed = 0.2f;

		public void Destroy()
		{
			DeleteCharaModel();
			m_CameraObject = null;
			m_CharaUpdater = null;
			m_RenderTexture = null;
			m_OffscreenCamera = null;
			if (m_GameObject)
			{
				UnityEngine.Object.Destroy(m_GameObject);
			}

			m_GameObject = null;
			if (m_PrefabHandle != null)
			{
				m_PrefabHandle.Release();
			}

			m_PrefabHandle = null;
		}

		private void DeleteCharaModel()
		{
			Character[] charas = Ut.FindChildComponents<Character>(m_GameObject);
			for (int i = 0; i < charas.Length; i++)
			{
				DeleteCharaModel(charas[i]);
			}

			m_NextLoadUnit = null;
			m_NextLoadGod = null;
			m_NextCallback = null;
			m_Chara = null;
			if (m_LoadProcess != null)
			{
				m_LoadProcess.Dispose();
			}

			m_LoadProcess = null;
		}

		private void DeleteCharaModel(Character chara)
		{
			if (chara != null)
			{
				UnityEngine.Object.Destroy(chara.gameObject);
			}
		}

		static UnitInfoWindowCharaModel()
		{
			PrefabPath = "UI/Common/UnitInfo/Prefabs/UnitInfoWindowCharaModel";
			AnimHashIsCharaOnly = Animator.StringToHash("IsCharaOnly");
			AnimHashIsStandBy = Animator.StringToHash("IsStandBy");
			AnimHashIsTransition = Animator.StringToHash("IsTransition");
			AnimHashIsTransparent = Animator.StringToHash("IsTransparent");
			AnimHashBasicFace = Animator.StringToHash("Status");
			AnimHashBasicBody = Animator.StringToHash("Status");
			AnimHashRingSelectFace = Animator.StringToHash("Relax");
			AnimHashRingSelectBody = Animator.StringToHash("RelaxLoop");
			AnimHashFortuneTellingBodyIdle = Animator.StringToHash("IdleNormal");
			AnimHashFortuneTellingFaceGood = Animator.StringToHash("Smile");
			AnimHashFortuneTellingBodyGood = Animator.StringToHash("EmoJoy");
			AnimHashFortuneTellingFaceBad = Animator.StringToHash("Sad");
			AnimHashFortuneTellingBodyBad = Animator.StringToHash("EmoSad");
			AnimHashStandByFace = Animator.StringToHash("StandBy");
			AnimHashStandByFacePain = Animator.StringToHash("Pain");
			AnimHashStandByBodyNoWeapon = Animator.StringToHash("StandBy-No1");
			StandByAnimeHashTable = new int[19]
			{
				Animator.StringToHash(""),
				Animator.StringToHash("StandBy-Sw1"),
				Animator.StringToHash("StandBy-Lc1"),
				Animator.StringToHash("StandBy-Ax1"),
				Animator.StringToHash("StandBy-Bw1"),
				Animator.StringToHash("StandBy-Dg1"),
				Animator.StringToHash("StandBy-Mg1"),
				Animator.StringToHash("StandBy-No1"),
				Animator.StringToHash("StandBy-Ft1"),
				Animator.StringToHash("StandBy-No1"),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash(""),
				Animator.StringToHash("")
			};
		}
	}
}
