using RootMotion.FinalIK;
using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterIKLookAt : MonoBehaviour
	{
		public bool FixedLookTargetHeight { get; private set; }

		private Character _cp;
		private LookAtIK[] m_IKArray;
		private GameObject m_LookTargetGO;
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

		public void SetFixedLookTargetHeight(bool value)
		{
			FixedLookTargetHeight = value;
		}

		private void Start()
		{
			CP.CallOnSetupDone(this, MyStart, null, MyLateUpdate);
		}

		private void MyStart()
		{
			m_LookTargetGO = new GameObject("LookTarget");
			m_LookTargetGO.transform.SetParent(transform);
			m_LookTargetGO.transform.localPosition = new Vector3(0f, 1f, 10f);
			m_IKArray = GetComponentsInChildren<LookAtIK>();
			LookAtIK[] iks = m_IKArray;
			for (int i = 0; i < iks.Length; i++)
			{
				iks[i].solver.target = m_LookTargetGO.transform;
			}

			CP.Signal.Subject注目率.Subscribe(delegate (Character chr)
			{
				int param = chr.PlayingEvent.intParameter;
				if (m_IKArray != null)
				{
					for (int j = 0; j < m_IKArray.Length; j++)
					{
						m_IKArray[j].solver.IKPositionWeight = (float)param * 0.01f;
					}
				}
			}).AddToWorldDisposer(gameObject);
		}

		private void MyLateUpdate()
		{
			Character enemy = CP.Enemy;
			if (enemy == null || CP.Timespace.DeltaTime == 0f)
			{
				return;
			}

			Vector3 self = CP.Joint.c_head_loc_position;
			Vector3 other = enemy.Joint.c_head_loc_position;
			float y = other.y;
			if (FixedLookTargetHeight)
			{
				y = self.y;
			}

			m_LookTargetGO.transform.position = new Vector3(self.x + (other.x - self.x), self.y + (y - self.y), self.z + (other.z - self.z));
		}

		private void SetWeight(float w)
		{
			if (m_IKArray != null)
			{
				for (int i = 0; i < m_IKArray.Length; i++)
				{
					m_IKArray[i].solver.IKPositionWeight = w;
				}
			}
		}

		public void Skip()
		{
			if (CP.Signal != null)
			{
				CP.Signal.Subject注目率.OnCompleted();
			}

			if (m_IKArray != null)
			{
				for (int i = 0; i < m_IKArray.Length; i++)
				{
					m_IKArray[i].solver.IKPositionWeight = 1f;
				}
			}
		}

		public CharacterIKLookAt()
		{
		}
	}
}
