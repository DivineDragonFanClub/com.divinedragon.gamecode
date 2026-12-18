using UnityEngine;

namespace Combat
{
	public sealed class CombatConfig : MonoBehaviour
	{
		public AnimationCurve SpeedPan;
		public Vector2 ScalePan;
		public float StartAnimeStartTime;
		public float BGDarknessScale;
		public float DamagePopupNumberStride;
		public float DamagePopupWordsStride;
		public float BackwardCancelPosition_High;
		public float BackwardCancelPosition_Low;
		public float BackwardCancelPosition_Heavy;
		public float TimeDragonTransformFadeOut;
		public float TimeDragonTransformFadeIn;
		public CombatConfig()
		{
			BGDarknessScale = 5f;
			DamagePopupNumberStride = 140f;
			DamagePopupWordsStride = 88f;
			BackwardCancelPosition_Low = 0.7f;
			BackwardCancelPosition_Heavy = 1f;
		}
	}
}
