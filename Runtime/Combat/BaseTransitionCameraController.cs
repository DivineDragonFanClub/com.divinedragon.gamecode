using UnityEngine;

namespace Combat
{
	public abstract class BaseTransitionCameraController : BaseCameraController
	{
		public TransitonPhase Phase { get; set; }

		protected float ProgressTime;
		public BaseCameraController TargetCamera { get; set; }
		public Camera SourceCamera { get; set; }
		protected abstract float TransitionTimeStart { get; }
		protected abstract float TransitionTimeReturn { get; }

		public float Progress
		{
			get
			{
				if (Phase == TransitonPhase.Wait || Phase == TransitonPhase.Change)
				{
					return 1f;
				}

				if (Phase == TransitonPhase.Start)
				{
					return Mathf.Clamp01(ProgressTime / TransitionTimeStart);
				}

				if (Phase != TransitonPhase.Return)
				{
					return 0f;
				}

				return Mathf.Clamp01(ProgressTime / TransitionTimeReturn);
			}

			set
			{
				if (Phase == TransitonPhase.Return)
				{
					ProgressTime = Mathf.Clamp01(value) * TransitionTimeReturn;
				}
				else if (Phase == TransitonPhase.Start)
				{
					ProgressTime = Mathf.Clamp01(value) * TransitionTimeStart;
				}
			}
		}

		internal abstract void StartTransition(BaseCameraController nextCam);
		internal abstract void ChangeTaget(BaseCameraController nextCam);
		internal abstract void ReturnTransition(BaseCameraController nextCam);
		protected BaseTransitionCameraController()
		{
		}
	}
}
