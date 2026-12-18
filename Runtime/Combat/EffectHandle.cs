using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal sealed class EffectHandle : MonoBehaviour
	{
		private ParticleSystem m_ParticleSystem;
		public static GameObject Create(GameObject prefab, [Optional] Transform parent, bool uncached = false)
		{
			InstanceCache instanceCache = null;
			if (!uncached)
			{
				instanceCache = InstanceCache.Instance;
			}

			GameObject gameObject;
			if (instanceCache)
			{
				gameObject = instanceCache.Create(prefab, parent);
			}
			else
			{
				gameObject = Object.Instantiate<GameObject>(prefab, parent);
			}

			if (gameObject)
			{
				if (gameObject.GetComponent<EffectHandle>() == null)
				{
					gameObject.AddComponent<EffectHandle>();
					gameObject.tag = "CombatS";
				}

				if (parent)
				{
					Vector3 lossyScale = parent.lossyScale;
					gameObject.transform.localScale = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
				}
			}

			return gameObject;
		}

		public bool IsAlive()
		{
			if (m_ParticleSystem != null)
			{
				return m_ParticleSystem.IsAlive();
			}

			return false;
		}

		private void Awake()
		{
			m_ParticleSystem = GetComponent<ParticleSystem>();
			if (m_ParticleSystem == null)
			{
				Kaneko.Destroy(gameObject);
			}
			else
			{
				ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
				foreach (ParticleSystem particleSystem in componentsInChildren)
				{
					ParticleSystem.MainModule main = particleSystem.main;
					main.stopAction = ParticleSystemStopAction.None;
				}
			}
		}

		private void LateUpdate()
		{
			if (m_ParticleSystem.IsAlive())
			{
				return;
			}

			InstanceCache instance = InstanceCache.Instance;
			if (instance)
			{
				instance.Delete(gameObject);
				return;
			}

			Destroy(gameObject);
		}

		public void Stop()
		{
			if ((object)m_ParticleSystem != null)
			{
				m_ParticleSystem.Stop();
			}
		}

		public void StopAndClear()
		{
			if ((object)m_ParticleSystem != null)
			{
				m_ParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}

		public EffectHandle()
		{
		}
	}
}
