using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterTurn : MonoBehaviour
	{
		private Character _cp;
		private FXZ m_StartDir;
		private FXZ m_TargetDir;
		private float m_Ratio;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		private bool IsActive
		{
			get
			{
				return m_Ratio < 1f;
			}
		}

		public void Stop()
		{
			m_Ratio = 2f;
		}

		public void SetToEnemy()
		{
			Character enemy = CP.Enemy;
			if (enemy)
			{
				SetDir(FXZ.AtoB(CP.Pos2D, enemy.Pos2D));
			}
		}

		public void SetDir(FXZ targetDir)
		{
			m_Ratio = 2f;
			CP.transform.forward = targetDir;
		}

		public void TurnToEnemy()
		{
			Character enemy = CP.Enemy;
			if (enemy)
			{
				TurnToDir(FXZ.AtoB(CP.Pos2D, enemy.Pos2D));
			}
		}

		public void TurnToDir(FXZ targetDir)
		{
			m_StartDir = CP.Dir2D;
			m_TargetDir = targetDir.normalized;
			FXZ.Angle360(m_StartDir, m_TargetDir);
			m_Ratio = 0f;
		}

		private void Update()
		{
			if (m_Ratio < 1f)
			{
				float ratio = m_Ratio + CP.Timespace.PlaybackRate * Time.deltaTime * 3f;
				if (1f < ratio)
				{
					ratio = 1f;
				}

				m_Ratio = ratio;
				float inv = 0.5f - (ratio - 0.5f);
				float t = inv * inv * inv * -0.5f * 8f + 1f;
				if (ratio < 0.5f)
				{
					t = ratio * ratio * ratio * 0.5f * 8f + 0f;
				}

				CP.transform.forward = FXZ.Slerp(m_StartDir, m_TargetDir, t);
			}
		}

		public CharacterTurn()
		{
			m_Ratio = 2f;
		}
	}
}
