using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	public abstract class ParticleFadeoutComponent : MonoBehaviour
	{
		private int m_NameID;
		private float m_Elapsed;
		private float m_Duration;
		private List<Material> m_Materials;
		private void OnEnable()
		{
			m_Elapsed = 0f;
			Reset();
		}

		private void OnDestroy()
		{
			if (m_Materials != null)
			{
				foreach (Material material in m_Materials)
				{
					Object.Destroy(material);
				}

				m_Materials.Clear();
				m_Materials = null;
			}
		}

		private void Reset()
		{
			if (m_Materials != null)
			{
				foreach (Material material in m_Materials)
				{
					Color color = material.GetColor(m_NameID);
					color.a = 1f;
					material.SetColor(m_NameID, color);
				}
			}
		}

		public void SetLife(float time)
		{
			m_Elapsed = 1E-06f;
			m_Duration = time;
			if (m_Materials == null)
			{
				ParticleSystemRenderer[] renderers = GetComponentsInChildren<ParticleSystemRenderer>();
				if (renderers != null && renderers.Length != 0)
				{
					m_NameID = Shader.PropertyToID("_EnvColor");
					m_Materials = new List<Material>();
					foreach (ParticleSystemRenderer renderer in renderers)
					{
						Material sharedMaterial = renderer.sharedMaterial;
						if (sharedMaterial && sharedMaterial.HasProperty(m_NameID))
						{
							m_Materials.Add(renderer.material);
						}
					}
				}
			}
		}

		private void Update()
		{
			float elapsed = m_Elapsed;
			if (0f < elapsed)
			{
				float duration = m_Duration;
				elapsed += Time.deltaTime;
				if (1f < elapsed)
				{
					elapsed = 1f;
				}

				m_Elapsed = elapsed;
				foreach (Material material in m_Materials)
				{
					Color color = material.GetColor(m_NameID);
					color.a = 1f - elapsed / duration;
					material.SetColor(m_NameID, color);
				}
			}
		}

		protected ParticleFadeoutComponent()
		{
		}
	}
}
