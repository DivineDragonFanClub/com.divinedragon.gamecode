using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterIKFoot : MonoBehaviour
	{
		private AnimName.Race m_Race;
		private Behaviour m_BodyIK;
		private Behaviour m_RideIK;
		private List<Behaviour> limbIKs;
		public bool IsActive
		{
			get
			{
				if (m_BodyIK && m_BodyIK.enabled)
				{
					return true;
				}

				return m_RideIK && m_RideIK.enabled;
			}
		}

		public void Setup(AnimName.Race race)
		{
			m_Race = race;
			RootMotion.FinalIK.Grounder[] grounders = GetComponentsInChildren<RootMotion.FinalIK.Grounder>();
			foreach (RootMotion.FinalIK.Grounder grounder in grounders)
			{
				if (grounder is RootMotion.FinalIK.GrounderQuadruped)
				{
					m_RideIK = grounder;
					limbIKs = new List<Behaviour>();
					RootMotion.FinalIK.LimbIK[] limbs = GetComponentsInChildren<RootMotion.FinalIK.LimbIK>();
					foreach (RootMotion.FinalIK.LimbIK limb in limbs)
					{
						limbIKs.Add(limb);
					}
				}
				else
				{
					m_BodyIK = grounder;
				}
			}

			SetActive(true);
		}

		public void SetActive(bool value)
		{
			if (AnimName.IsHuman(m_Race) && m_Race != AnimName.Race.Dragonic)
			{
				if (m_BodyIK)
				{
					m_BodyIK.enabled = value;
				}
			}
			else if (AnimName.Is4Legged(m_Race))
			{
				if (m_BodyIK)
				{
					m_BodyIK.enabled = false;
				}

				if (m_RideIK)
				{
					m_RideIK.enabled = value;
				}

				if (limbIKs != null)
				{
					foreach (Behaviour limbIK in limbIKs)
					{
						limbIK.gameObject.SetActive(value);
					}
				}
			}
			else if (AnimName.IsFlying(m_Race))
			{
				if (m_BodyIK)
				{
					m_BodyIK.enabled = false;
				}

				if (m_RideIK)
				{
					m_RideIK.enabled = false;
				}

				if (limbIKs != null)
				{
					foreach (Behaviour limbIK in limbIKs)
					{
						limbIK.gameObject.SetActive(false);
					}
				}
			}
		}

		public void DeactivateIfHorse()
		{
			if (m_Race == AnimName.Race.Horse)
			{
				SetActive(false);
			}
		}

		public void DeactivateIfDragonic()
		{
			if (m_Race == AnimName.Race.Dragonic)
			{
				SetActive(false);
			}
		}

		public CharacterIKFoot()
		{
		}
	}
}
