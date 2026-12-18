using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public abstract class ReinsController : MonoBehaviour
	{
		private Character _cp;
		private bool m_bInitialized;
		private Vector3 m_LastPos;
		public List<string> names;
		public float Weight;
		private Transform[] transforms;
		public Vector3 WorldOffset;
		public bool FrameLatencyCompensation;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponentInParent<Character>();
				}

				return _cp;
			}
		}

		public float SetWeight(float weight)
		{
			Weight = weight;
			return weight;
		}

		private void Start()
		{
			Character cp = CP;
			if (cp)
			{
				cp.CallOnSetupDone(() => MyStart());
			}
		}

		private void MyStart()
		{
			Character cp = CP;
			if (cp.Signal == null || names == null || names.Count < 2)
			{
				return;
			}

			transforms[0] = cp.Joint[names[0]];
			transforms[1] = cp.Joint[names[1]];
			cp.Signal.Subject手綱.Subscribe(chr => Weight = chr.PlayingEvent.intParameter).AddTo(cp.gameObject);
			m_bInitialized = true;
		}

		private void LateUpdate()
		{
			if (!m_bInitialized)
			{
				return;
			}

			Transform a = transforms[0];
			Transform b = transforms[1];
			if (a == null || b == null)
			{
				return;
			}

			if (0.01f <= Weight)
			{
				Vector3 pa = a.position;
				Vector3 pb = b.position;
				Vector3 pos = new Vector3(pa.x + Weight * (pb.x - pa.x), pa.y + Weight * (pb.y - pa.y), pa.z + Weight * (pb.z - pa.z));
				Quaternion rot = Quaternion.Slerp(a.rotation, b.rotation, Weight);
				TR tr = new TR(pos, rot);
				Vector3 last;
				if (m_LastPos.IsZero())
				{
					m_LastPos = tr.position;
					last = tr.position;
				}
				else
				{
					last = m_LastPos;
				}

				m_LastPos = tr.position;
				if (FrameLatencyCompensation)
				{
					tr.position = (tr.position - last) + tr.position;
				}

				tr.position += WorldOffset;
				transform.SetTR(tr);
			}
			else
			{
				transform.SetPositionAndRotation(a.position, a.rotation);
			}
		}

		protected ReinsController()
		{
			names = new List<string>();
			transforms = new Transform[2];
			WorldOffset.z = 0f;
			WorldOffset.x = 0f;
			WorldOffset.y = 0.025f;
			FrameLatencyCompensation = true;
		}
	}
}
