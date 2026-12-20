using UniRx;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal.Custom;

namespace Combat
{
	public abstract class RadialBlurComponent : MonoBehaviour
	{
		private CustomRadialBlur _radialBlur;
		public AnimationCurve RadialBlurCurve;
		private float m_ElapsedTime;
		private CustomRadialBlur RadialBlur
		{
			get
			{
				if (_radialBlur == null)
				{
					Volume volume = FindVolumeFromScene();
					if (volume != null)
					{
						volume.profile.TryGet<CustomRadialBlur>(out _radialBlur);
					}
				}

				return _radialBlur;
			}
		}

		private static Volume FindVolumeFromScene()
		{
			Volume[] volumes = Object.FindObjectsOfType<Volume>();
			foreach (Volume volume in volumes)
			{
				if (volume.name == "PostProcess_Combat")
				{
					return volume;
				}
			}

			return null;
		}

		private void OnEnable()
		{
			m_ElapsedTime = 0f;
		}

		private void Start()
		{
			CombatWorld combatWorld = CombatWorld.Instance;
			if ((object)combatWorld != null)
			{
				combatWorld.Observable.OnSkipCombat.Subscribe(delegate
				{
					CustomRadialBlur radialBlur = RadialBlur;
					if (radialBlur != null)
					{
						radialBlur.intensity.value = 0f;
					}

					m_ElapsedTime = -1f;
				});
			}
		}

		private void Update()
		{
			if (m_ElapsedTime < 0f)
			{
				return;
			}

			CustomRadialBlur radialBlur = RadialBlur;
			if (radialBlur == null)
			{
				return;
			}

			float elapsedTime = m_ElapsedTime;
			m_ElapsedTime += Time.deltaTime;
			float length = RadialBlurCurve.timeLength();
			if (elapsedTime <= length && length < m_ElapsedTime)
			{
				radialBlur.intensity.value = 0f;
			}

			if (!(length < m_ElapsedTime))
			{
				radialBlur.intensity.value = RadialBlurCurve.Evaluate(m_ElapsedTime);
			}
		}

		protected RadialBlurComponent()
		{
		}
	}
}
