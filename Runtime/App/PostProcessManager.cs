using UnityEngine;
using UnityEngine.Rendering;

namespace App
{
	[ExecuteInEditMode]
	public abstract class PostProcessManager : SingletonMonoBehaviour<PostProcessManager>
	{
		private Volume m_Root;
		private Volume m_Bmap;
		private Volume m_Combat;
		public float BmapCombatChangeTime;
		public AnimationCurve CurveInterpolate;
		public AnimationCurve CurveBlur;
		private void Start()
		{
			m_Root = GetComponent<Volume>();
			m_Bmap = GetVolume("PostProcess_Bmap");
			m_Combat = GetVolume("PostProcess_Combat");
			TryAddCustomRadialBlur();
			if (m_Root != null)
			{
				m_Root.enabled = true;
			}

			if (m_Bmap != null)
			{
				m_Bmap.enabled = true;
			}

			if (m_Combat != null)
			{
				m_Combat.enabled = true;
			}

			if (m_Root != null)
			{
				m_Root.weight = 0f;
			}

			if (m_Bmap != null)
			{
				m_Bmap.weight = 0f;
			}

			if (m_Combat != null)
			{
				m_Combat.weight = 0f;
			}

			SetLayer(m_Root, "PostProcessing");
			SetLayer(m_Bmap, "PostProcessing");
			SetLayer(m_Combat, "PostProcessing");
			SetTransition(0f);
		}

		private void TryAddCustomRadialBlur()
		{
			if (m_Combat != null && m_Combat.sharedProfile != null && SingletonClass<GameUserData>.Instance != null && !m_Combat.sharedProfile.Has<UnityEngine.Rendering.Universal.Custom.CustomRadialBlur>())
			{
				switch (SingletonClass<GameUserData>.Instance.Sequence)
				{
					case GameUserData.Sequences.Sortie:
					case GameUserData.Sequences.Map:
					case GameUserData.Sequences.Chapter:
						UnityEngine.Rendering.Universal.Custom.CustomRadialBlur customRadialBlur = m_Combat.profile.Add<UnityEngine.Rendering.Universal.Custom.CustomRadialBlur>(false);
						customRadialBlur.intensity.overrideState = true;
						customRadialBlur.intensity.value = 0f;
						break;
				}
			}
		}

		private void SetLayer(Volume volume, string layer)
		{
			if (volume != null)
			{
				volume.gameObject.layer = LayerMask.NameToLayer(layer);
			}
		}

		private Volume GetVolume(string name)
		{
			Transform transform = base.transform.Find(name);
			if (transform != null)
			{
				return transform.GetComponent<Volume>();
			}

			return null;
		}

		public void SetTransition(float transition)
		{
			float num = CurveInterpolate.Evaluate(transition);
			if (m_Bmap != null)
			{
				m_Bmap.weight = 1f - num;
			}

			if (m_Combat != null)
			{
				m_Combat.weight = num;
			}

			float bmapCombatChangeTime = BmapCombatChangeTime;
			if (bmapCombatChangeTime <= transition)
			{
				if (m_Root != null)
				{
					m_Root.weight = 1f - (transition - bmapCombatChangeTime) / (1f - bmapCombatChangeTime);
				}
			}
			else if (m_Root != null)
			{
				m_Root.weight = transition / bmapCombatChangeTime + 0f;
			}
		}

		protected PostProcessManager()
		{
			BmapCombatChangeTime = 0.5f;
		}
	}
}
