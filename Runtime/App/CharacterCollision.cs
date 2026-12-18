using UnityEngine;

namespace App
{
	public abstract class CharacterCollision : MonoBehaviour
	{
		public enum Kinds
		{
			無し,
			透過,
			破壊
		}

		public Kinds m_Kinds;
		public Color m_Color = Color.white;
		private float m_Radius;
		private float m_Result;
		private void Awake()
		{
			if (TryGetComponent<SphereCollider>(out SphereCollider sphereCollider))
			{
				m_Radius = sphereCollider.radius;
				m_Result = sphereCollider.radius;
			}
			else
			{
				m_Radius = 0f;
				m_Result = 0f;
			}
		}

		private void OnEnable()
		{
			MapFadeManager.Entry(this);
		}

		private void OnDisable()
		{
			MapFadeManager.Remove(this);
		}

		public float GetRadius()
		{
			return m_Result;
		}

		public void SetOffset(float moveOffset, float sizeOffset)
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = -moveOffset;
			transform.localPosition = localPosition;
			m_Result = m_Radius + sizeOffset;
		}

		protected CharacterCollision()
		{
		}
	}
}
