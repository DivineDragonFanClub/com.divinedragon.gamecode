using UnityEngine;

namespace Combat
{
	public class PrefetchedCurve : ScriptableObject
	{
		[SerializeField]
		public TrailTrack RightHand;
		[SerializeField]
		public TrailTrack LeftHand;
		public static bool Equals(PrefetchedCurve A, PrefetchedCurve B)
		{
			if (A == null && B == null)
			{
				return true;
			}

			if (A == null)
			{
				A = new PrefetchedCurve();
			}

			if (B == null)
			{
				B = new PrefetchedCurve();
			}

			if (TrailTrack.Equals(A.RightHand, B.RightHand))
			{
				return TrailTrack.Equals(A.LeftHand, B.LeftHand);
			}

			return false;
		}

		public PrefetchedCurve()
		{
		}
	}
}
