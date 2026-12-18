using App;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Combat
{
	internal class ActionSubspaceBack : State
	{
		private readonly int m_Side;
		private bool m_IsLastBossDead;
		public override string Name
		{
			get
			{
				return "SubspaceBack";
			}
		}

		public ActionSubspaceBack(Phase phase)
		{
			m_Side = phase.AttackSide;
			CombatRecord record = CombatWorld.Instance.Record;
			if (record.CombatStyle.All(CombatStyle.LastBoss) && record.LastPhase.IsDead(1))
			{
				m_IsLastBossDead = !record.LastPhase.detail.Any(Phase.Detail.StandingDie);
				return;
			}

			m_IsLastBossDead = false;
		}

		public override void OnEnter()
		{
			if (!m_IsLastBossDead)
			{
				Fade.FadeIn(Fade.Layer.Combat, 0.25f);
				CombatWorld.Instance.Record.Location.RelocateToSpace(false);
				return;
			}

			SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
			string eventName = "SpecialEngage_Exit";
			if (!GameSound.IsInitialized())
			{
				new GameSound.Handle();
				return;
			}

			new GameSound.Handle(SingletonMonoBehaviour<SoundManager>.Instance.PostEvent(eventName, null, true));
		}

		public override void OnUpdate()
		{
			if (!m_IsLastBossDead)
			{
				SingletonMonoBehaviour<CameraManager>.Instance.UpdateSituation(CameraSituation.CombatEnd, false);
				Exit();
				return;
			}

			Character[] characters = CombatWorld.Instance.Characters;
			foreach (Character character in characters)
			{
				if (character != null)
				{
					character.GroundLevel = -100f;
				}
			}

			CombatLocationShoot location = new CombatLocationShoot(CombatWorld.Instance.Record);
			location.Calculate(null);
			location.Locate(CombatWorld.Instance.Characters, LocationParams.LocateStyle.CombatWin);
			CombatWorld.Instance.Characters[1].Play(-0x24ecfa2b, (PlayFlags)0, -1f, -1f);
			Fade.FadeIn(Fade.Layer.Combat, 0.25f);
			m_IsLastBossDead = false;
		}
	}
}
