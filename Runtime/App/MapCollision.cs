using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public abstract class MapCollision : MonoBehaviour
	{
		private MapObject m_MapObject;
		private Renderer[] m_Renderers;
		private float m_Alpha;
		[HideInInspector]
		public bool m_DisableCloseTransparent;
		private static Transform GetRoot(Transform transform)
		{
			while (transform.parent != null)
			{
				int parentLayer = transform.parent.gameObject.layer;
				int layer = transform.gameObject.layer;
				transform = transform.parent;
				if (parentLayer != layer)
				{
					return transform;
				}
			}

			return null;
		}

		private void Start()
		{
			if (!(GetComponent<Collider>() != null))
			{
				return;
			}

			m_MapObject = GetComponentInParent<MapObject>();
			if (!(m_MapObject != null))
			{
				return;
			}

			Transform root = GetRoot(base.transform);
			if (root != null)
			{
				List<Renderer> list = new List<Renderer>();
				Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>(true);
				foreach (Renderer renderer in componentsInChildren)
				{
					if (renderer.enabled)
					{
						list.Add(renderer);
					}
				}

				m_Renderers = list.ToArray();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public MapObject GetMapObject()
		{
			return m_MapObject;
		}

		[MethodImpl((MethodImplOptions)256)]
		public Renderer[] GetRenderers()
		{
			return m_Renderers;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetAlpha(float alpha)
		{
			m_Alpha = alpha;
			if ((bool)m_MapObject)
			{
				m_MapObject.SetRendersAlpha(m_Renderers, m_Alpha);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public float GetAlpha()
		{
			return m_Alpha;
		}

		protected MapCollision()
		{
			m_Alpha = 1f;
		}
	}
}
