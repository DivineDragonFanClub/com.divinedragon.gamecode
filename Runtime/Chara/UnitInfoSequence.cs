using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;
using Combat;
using UnityEngine;

namespace Chara
{
	public class UnitInfoSequence : SingletonProcInst<UnitInfoSequence>
	{
		private Unit m_Unit;
		private GameObject m_Camera;
		private GameObject m_Effect;
		private CharacterGameStatus[] m_Status;
		private Character[] m_Chara;
		private int UnitSide
		{
			get
			{
				return m_Unit.Force.ForceType == App.Force.Type.Enemy ? 1 : 0;
			}
		}

		public string UnitPID
		{
			get
			{
				return m_Unit.Pid;
			}
		}

		public static bool IsExist()
		{
			return Proc.FindByClass<UnitInfoSequence>() != null;
		}

		private void TimerStop()
		{
		}

		private void TimerStart()
		{
		}

		protected override void OnCreate()
		{
			RenderManager.PushRenderScale("コンバット解像度");
		}

		protected override void OnDispose()
		{
			RenderManager.PopRenderScale();
		}

		protected override void OnPersistent()
		{
		}

		private void Load()
		{
			m_Camera = UnityEngine.Object.Instantiate(PublicObject.GetAsset<UnityEngine.GameObject>("UnitInfoCameras"));
			m_Effect = UnityEngine.Object.Instantiate(PublicObject.GetAsset<UnityEngine.GameObject>("CombatEffect"));
			GameTime.SetVsyncCount(1);
			GameTime.SetTimeScale((GameTime.Ch)1, 1f);
			Kaneko.Coroutine(LoadCharacter);
		}

		private IEnumerator LoadCharacter()
		{
			TimerStart();
			SetupGameStatus();
			Combat.BaseCombatLocation location = Combat.BaseCombatLocation.CreateLocator(null);
			location.Calculate(m_Status);
			IEnumerator master = LoadCharacterImpl(UnitSide, location);
			IEnumerator emblem = LoadCharacterImpl(Combat.Side.ToGrandew(UnitSide), location);
			while (master.MoveNext() | emblem.MoveNext())
			{
				yield return null;
			}

			TimerStop();
			foreach (Combat.Character chara in m_Chara)
			{
				if (chara)
				{
					if (chara.IKFoot)
					{
						chara.IKFoot.DeactivateIfHorse();
					}
				}
			}
		}

		private void SetupGameStatus()
		{
			m_Status[0].Import(m_Unit, false, new string[] { "詳細" });
			if (m_Unit.GodUnit != null && !m_Unit.IsEngaging())
			{
				m_Status[2].Import(m_Unit.GodUnit, new string[] { "詳細" });
				return;
			}

			GodUnit god = m_Unit.GodUnit;
			if (god == null)
			{
				return;
			}

			GodData data = god.Data;
			if (data == null)
			{
				return;
			}

			if (data.Gid == null)
			{
				return;
			}

			if (!m_Unit.GodUnit.Gid.Contains("クロム"))
			{
				return;
			}

			CharacterGameStatus status = m_Status[2];
			status.ImportEmpty();
			string pid = m_Unit.GodUnit.IsDarknessGauge ? "PID_闇ルフレ" : "PID_ルフレ";
			AssetTable.Result result = new AssetTable.Result();
			result = result.Setup(AssetTable.Modes.Combat, StructData<PersonData>.Get(pid), System.Array.Empty<string>());
			status.Appearance = CharacterAppearance.CreateFromResult(result, 1);
		}

		private IEnumerator LoadCharacterImpl(int side, BaseCombatLocation locator)
		{
			int index = Side.IsMaster(side) ? 0 : 2;
			CharacterGameStatus gs = m_Status[index];
			if (!gs.IsValid())
			{
				yield break;
			}

			gs.Appearance.AnimSet.PreloadAnims = PreloadAnims.Start;
			Character c = CharacterFactoryAsync.Create(gs.Appearance, null, true);
			m_Chara[index] = c;
			locator.Locate(m_Chara, (LocationParams.LocateStyle)4);
			c.GameStatus = gs;
			c.gameObject.name = Side.ToName(side);
			c.CallOnSetupDone(() =>
			{
				c.DitherFade.SetFadeAlpha(0f);
				c.IsVisible = true;
				Kaneko.ManualTween(c, 0.5f, t =>
				{
					c.DitherFade.SetFadeAlpha(t);
					return true;
				});
			});
			while (!c.Builder.IsDone)
			{
				yield return null;
			}

			c.Builder.Appearance.LoadAnimSetAsync();
			while (c.Builder.Appearance.AnimSet.IsLoading())
			{
				yield return null;
			}

			c.Builder.SetupAnimatorWithDAOC();
			c.SetupForCombat(-1);
			if (Side.IsPairedGrandew(side))
			{
				c.GetComponent<SphereCollider>().enabled = false;
			}

			if (Side.IsMaster(side) && gs.IsDying)
			{
				while (CameraManager.Instance.TransitionProgress < ViewMode.ModeThreshold)
				{
					yield return null;
				}

				c.PlayDyingInstant();
			}
			else
			{
				while (CameraManager.Instance.TransitionProgress < 0.7f)
				{
					yield return null;
				}

				c.Play(-0x240bcaf7, (PlayFlags)0, -1f, -1f);
			}
		}

		private void Unload()
		{
			GameTime.SetVsyncCount(0);
			GameTime.SetTimeScale((App.GameTime.Ch)1, 1f);
			for (int i = 0; i < m_Chara.Length; i++)
			{
				Character chara = m_Chara[i];
				if (chara != null)
				{
					UnityEngine.Object.Destroy(chara.gameObject);
				}
			}

			UnityEngine.Object.Destroy(m_Camera);
			UnityEngine.Object.Destroy(m_Effect);
		}
	}
}
