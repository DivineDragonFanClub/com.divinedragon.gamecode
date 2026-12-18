using UnityEngine;

namespace App
{
	public abstract class MapBoundingManager : SingletonMonoBehaviour<MapBoundingManager>
	{
		public GameObject m_Prefab;
		private BoxCollider[] m_Colliders;
		private void Start()
		{
			m_Colliders = GetComponentsInChildren<BoxCollider>();
			foreach (BoxCollider collider in m_Colliders)
			{
				collider.enabled = false;
			}
		}

		public static bool TryGetIntercect(Vector3 pos, out MapBounding bounding)
		{
			if (SingletonMonoBehaviour<MapBoundingManager>.Instance != null)
			{
				BoxCollider[] colliders = SingletonMonoBehaviour<MapBoundingManager>.Instance.m_Colliders;
				foreach (BoxCollider collider in colliders)
				{
					Vector3 vector = collider.ClosestPoint(pos) - pos;
					if (vector.sqrMagnitude < 0.01f && collider.TryGetComponent<MapBounding>(out bounding))
					{
						return true;
					}
				}
			}

			bounding = null;
			return false;
		}
	}
}
