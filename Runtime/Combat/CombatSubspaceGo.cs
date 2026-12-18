using System;
using App;

namespace Combat
{
	internal class CombatSubspaceGo : CombatSubspace
	{
		private string m_SceneName;
		public CombatSubspaceGo(string sceneName)
		{
			m_SceneName = sceneName;
			ProcDesc[] descs = new ProcDesc[10]
			{
				Fade.BlackOut(0.125f, Fade.Layer.Combat),
				Fade.FadeWait(Fade.Layer.Combat),
				Proc.Call(new ProcVoidMethod(LoadScene)),
				Proc.Call(new ProcVoidMethod(() => GameSound.PostEvent("SpecialEngage_Enter"))),
				Proc.WaitWhileTrue(new ProcBoolMethod(() => CombatSubspace.s_SpaceHandle.IsLoading())),
				Proc.Call(new ProcVoidMethod(SwapScene)),
				Proc.Yield(),
				Proc.Call(new ProcVoidMethod(ChangeCamera)),
				Proc.Call(new ProcVoidMethod(() => OnTripFinished.OnNext(UniRx.Unit.Default))),
				Proc.End()
			};
			Create(Proc.GetRootDef(), descs);
		}

		private void LoadScene()
		{
			CombatSubspace.s_SpaceHandle.LoadSceneAsync(m_SceneName, UnityEngine.SceneManagement.LoadSceneMode.Additive);
		}

		private void SwapScene()
		{
			UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(m_SceneName);
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
			UnityEngine.GameObject gameObject = new UnityEngine.GameObject("SubspaceFloor");
			gameObject.transform.position = new UnityEngine.Vector3(0f, 500f, 0f);
			gameObject.layer = Layer.Shift.Ground;
			UnityEngine.BoxCollider boxCollider = gameObject.AddComponent<UnityEngine.BoxCollider>();
			boxCollider.center = UnityEngine.Vector3.down;
			boxCollider.size = new UnityEngine.Vector3(200f, 2f, 200f);
		}

		private void ChangeCamera()
		{
			CombatWorld.Instance.Record.Location.RelocateToSpace(true);
			SingletonMonoBehaviour<CameraManager>.Instance.UpdateSituation(CameraSituation.EnterApproach, true);
			ViewMode.SetTransition(1f);
		}
	}
}
