using App;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterJump
	{
		private Character m_Chr;
		private Transform m_Target;
		private Vector3 m_StartPos;
		private Vector3 m_GoalPos;
		private float m_PullOffset;
		private float m_Elapsed;
		private float m_Duration;
		private Curve.Type m_CurveType;
		private bool m_bGrounding;
		public bool IsEnd
		{
			get
			{
				return m_Duration <= m_Elapsed;
			}
		}

		public static Vector3 ClampToBorder(Vector3 start, Vector3 goal, bool isBig)
		{
			float radius = isBig ? 2f : 1f;
			return ClampToBorder(start, goal, radius, new Vector3(0f, radius + 0.5f, 0f));
		}

		public static Vector3 ClampToBorder(Vector3 start, Vector3 goal, Character chr)
		{
			SphereCollider collider = null;
			float radius;
			Vector3 offset;
			if (chr != null && chr.TryGetComponent<SphereCollider>(out collider))
			{
				radius = collider.radius;
				offset = chr.transform.TransformVector(collider.center);
			}
			else
			{
				radius = 1f;
				offset = Vector3.zero;
				offset.y = 1.5f;
			}

			return ClampToBorder(start, goal, radius, offset);
		}

		private static Vector3 ClampToBorder(Vector3 start, Vector3 goal, float radius, Vector3 offset)
		{
			Vector3 direction = (goal - start).normalized;
			if (!(Mathf.Abs(direction.y) > 0.6427876f))
			{
				Vector3 margin = direction * radius;
				RaycastHit hit;
				if (Physics.Linecast(start + offset, goal + offset + margin, out hit, Layer.Mask.Border))
				{
					goal = hit.point - offset - margin;
				}

				return goal;
			}

			return start;
		}

		public void JumpTo(Character chr, Vector3 goal, float pullOffset, float duration, bool isGrounding)
		{
			m_StartPos = chr.transform.position;
			m_GoalPos = chr.ToXHZ(goal);
			m_GoalPos = ClampToBorder(m_StartPos, m_GoalPos, chr);
			m_Chr = chr;
			m_Target = null;
			m_bGrounding = isGrounding;
			m_PullOffset = pullOffset;
			m_Duration = duration;
			m_Elapsed = 0f;
			m_CurveType = Curve.Type.Decel;
		}

		public void JumpTo(Character chr, Transform target, float pullOffset, float duration, bool isGrounding)
		{
			m_Chr = chr;
			m_Target = target;
			m_PullOffset = pullOffset;
			m_bGrounding = isGrounding;
			m_StartPos = chr.transform.position;
			m_Duration = duration;
			m_Elapsed = 0f;
			m_CurveType = Curve.Type.Linear;
		}

		public void Stop()
		{
			m_Elapsed = 0f;
			m_Duration = 0f;
		}

		public void Update(float deltaTime)
		{
			if (!(m_Elapsed >= m_Duration))
			{
				if (m_Target)
				{
					m_GoalPos = m_Target.position;
					FXZ pull = FXZ.AtoB(m_StartPos, m_GoalPos) * m_PullOffset;
					m_GoalPos = m_GoalPos - pull;
					m_GoalPos = ClampToBorder(m_StartPos, m_GoalPos, m_Chr);
				}

				m_Elapsed += deltaTime;
				if (m_Duration < m_Elapsed)
				{
					m_Elapsed = m_Duration;
				}

				float t = Curve.Calc(m_CurveType, 0f, 1f, m_Elapsed, m_Duration, 2);
				Vector3 position = m_StartPos + t * (m_GoalPos - m_StartPos);
				if (m_bGrounding)
				{
					position = m_Chr.ToXHZ(position);
				}

				m_Chr.transform.position = position;
			}
		}

		public CharacterJump()
		{
		}
	}
}
