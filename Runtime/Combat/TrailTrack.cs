using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	[Serializable]
	public sealed class TrailTrack
	{
		public AnimationCurve RootX;
		public AnimationCurve RootY;
		public AnimationCurve RootZ;
		public AnimationCurve TipX;
		public AnimationCurve TipY;
		public AnimationCurve TipZ;

		public static bool Equals(TrailTrack A, TrailTrack B)
		{
			if (A == null)
			{
				if (B == null)
				{
					return true;
				}

				A = new TrailTrack();
			}
			else if (B == null)
			{
				B = new TrailTrack();
			}

			return Equals(A.RootX, B.RootX, 0.005f) && Equals(A.RootY, B.RootY, 0.005f) && Equals(A.RootZ, B.RootZ, 0.005f) && Equals(A.TipX, B.TipX, 0.005f) && Equals(A.TipY, B.TipY, 0.005f) && Equals(A.TipZ, B.TipZ, 0.005f);
		}

		private static bool Equals(AnimationCurve A, AnimationCurve B, float eps = 0.005f)
		{
			if (A == null)
			{
				if (B == null)
				{
					return true;
				}

				A = new AnimationCurve();
			}
			else if (B == null)
			{
				B = new AnimationCurve();
			}

			bool eq(float a, float b) => Mathf.Abs(a - b) < eps;
			bool ne(float a, float b) => eps <= Mathf.Abs(a - b);
			float TimeLength(AnimationCurve c)
			{
				Keyframe last = default(Keyframe);
				if (0 < c.length)
				{
					last = c[c.length - 1];
					return last.time;
				}

				return 0f;
			}

			float lengthA = TimeLength(A);
			float lengthB = TimeLength(B);
			if (!eq(lengthA, lengthB))
			{
				return false;
			}

			for (float t = 0f; t < lengthA; t += 1f / 30f)
			{
				if (ne(A.Evaluate(t), B.Evaluate(t)))
				{
					return false;
				}
			}

			return true;
		}

		public TrailTrack()
		{
			RootX = new AnimationCurve();
			RootY = new AnimationCurve();
			RootZ = new AnimationCurve();
			TipX = new AnimationCurve();
			TipY = new AnimationCurve();
			TipZ = new AnimationCurve();
		}
	}
}
