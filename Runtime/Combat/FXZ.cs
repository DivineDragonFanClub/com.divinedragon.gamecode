using UnityEngine;

namespace Combat
{
	public struct FXZ
	{
		public float x;
		public float z;
		public static readonly FXZ Zero;
		public bool isZero
		{
			get
			{
				if (!(UnityEngine.Mathf.Abs(x) <= UnityEngine.Mathf.Epsilon))
				{
					return false;
				}

				return UnityEngine.Mathf.Abs(z) <= UnityEngine.Mathf.Epsilon;
			}
		}

		public float magnitude
		{
			get
			{
				return Mathf.Sqrt(x * x + z * z);
			}
		}

		public float sqrMagnitude
		{
			get
			{
				return x * x + z * z;
			}
		}

		public static FXZ insideUnitCircle
		{
			get
			{
				return App.Random.Combat.insideUnitCircle;
			}
		}

		public FXZ normalized
		{
			get
			{
				float sqr = x * x + z * z;
				if (sqr < 1.1920930E-07f)
				{
					return new FXZ(1f, 0f);
				}

				float inv = 1f / UnityEngine.Mathf.Sqrt(sqr);
				return new FXZ(x * inv, inv * z);
			}
		}

		public FXZ(float x, float z)
		{
			this.x = x;
			this.z = z;
		}

		public FXZ(in Vector3 v)
		{
			x = v.x;
			z = v.z;
		}

		public static bool operator ==(FXZ A, FXZ B)
		{
			return Mathf.Abs(B.x - A.x) <= 1.192093E-07f && Mathf.Abs(B.z - A.z) <= 1.192093E-07f;
		}

		public static bool operator !=(FXZ A, FXZ B)
		{
			return !(Mathf.Abs(B.z - A.z) <= 1.1920930E-07f) || !(Mathf.Abs(B.x - A.x) <= 1.1920930E-07f);
		}

		public static FXZ operator +(FXZ A, FXZ B)
		{
			return new FXZ(A.x + B.x, A.z + B.z);
		}

		public static FXZ operator -(FXZ A)
		{
			return new FXZ(-A.x, -A.z);
		}

		public static FXZ operator -(FXZ A, FXZ B)
		{
			return new FXZ(A.x - B.x, A.z - B.z);
		}

		public static FXZ operator *(FXZ A, float scale)
		{
			return new FXZ(A.x * scale, A.z * scale);
		}

		public static FXZ operator *(float scale, FXZ A)
		{
			return new FXZ(A.x * scale, A.z * scale);
		}

		public static Vector3 operator +(in Vector3 xyz, FXZ xz)
		{
			Vector3 result;
			result.x = xz.x + xyz.x;
			result.z = xz.z + xyz.z;
			result.y = xyz.y;
			return result;
		}

		public static Vector3 operator -(in Vector3 xyz, FXZ xz)
		{
			Vector3 result;
			result.x = xyz.x - xz.x;
			result.z = xyz.z - xz.z;
			result.y = xyz.y;
			return result;
		}

		public static implicit operator Vector3(FXZ v)
		{
			return new Vector3(v.x, 0f, v.z);
		}

		public static implicit operator FXZ(in Vector3 v)
		{
			FXZ result;
			result.x = v.x;
			result.z = v.z;
			return result;
		}

		public static implicit operator FXZ(Vector2 v)
		{
			return new FXZ(v.x, v.y);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is FXZ))
			{
				return false;
			}

			FXZ other = (FXZ)obj;
			return this == other;
		}

		public override int GetHashCode()
		{
			return x.GetHashCode() ^ z.GetHashCode();
		}

		public override string ToString()
		{
			return string.Format("FXZ({0:F3},{1:F3})", x, z);
		}

		public static float Distance(FXZ A, FXZ B)
		{
			float dx = B.x - A.x;
			float dz = B.z - A.z;
			return Mathf.Sqrt(dx * dx + dz * dz);
		}

		public static float SqrDistance(FXZ A, FXZ B)
		{
			float dx = B.x - A.x;
			float dz = B.z - A.z;
			return dx * dx + dz * dz;
		}

		public static FXZ AtoB(FXZ A, FXZ B)
		{
			float dx = B.x - A.x;
			float dz = B.z - A.z;
			float sqr = dx * dx + dz * dz;
			if (sqr < 1.1920930E-07f)
			{
				return new FXZ(1f, 0f);
			}

			float inv = 1f / Mathf.Sqrt(sqr);
			return new FXZ(dx * inv, dz * inv);
		}

		public static float Dot(FXZ A, FXZ B)
		{
			return A.x * B.x + A.z * B.z;
		}

		public static FXZ Rotate(FXZ A, float rad)
		{
			float sin = Mathf.Sin(rad);
			float cos = Mathf.Cos(rad);
			return new FXZ(A.z * sin + A.x * cos, A.z * cos - A.x * sin);
		}

		public static float RadAB(FXZ A, FXZ B)
		{
			FXZ a = A.normalized;
			FXZ b = B.normalized;
			float dot = a.x * b.x + a.z * b.z;
			if (1f - Mathf.Epsilon <= dot)
			{
				return 0f;
			}

			if (dot <= Mathf.Epsilon + -1f)
			{
				return 3.1415927f;
			}

			return Mathf.Acos(dot);
		}

		public static float Angle360(FXZ A, FXZ B)
		{
			return RadAB(A, B) * Mathf.Sign(A.z * B.x - A.x * B.z);
		}

		public static FXZ Slerp(FXZ A, FXZ B, float t)
		{
			float dot = A.x * B.x + A.z * B.z;
			float ax = A.x;
			float az = A.z;
			if (!(dot >= 1f - Mathf.Epsilon))
			{
				if (dot <= Mathf.Epsilon + -1f)
				{
					ax = -ax;
					az = -az;
				}
				else
				{
					float theta = Mathf.Acos(dot);
					float sinTheta = Mathf.Sin(theta);
					float wa = Mathf.Sin((1f - t) * theta);
					float wb = Mathf.Sin(theta * t);
					ax = 1f / sinTheta * (ax * wa + B.x * wb);
					az = 1f / sinTheta * (az * wa + B.z * wb);
				}
			}

			return new FXZ(ax, az);
		}

		public static FXZ Lerp(FXZ A, FXZ B, float t)
		{
			return new FXZ(A.x + (B.x - A.x) * t, A.z + (B.z - A.z) * t);
		}

		public void Normalize()
		{
			float sqr = x * x + z * z;
			if (sqr < 1.1920930E-07f)
			{
				x = 1f;
				z = 0f;
				return;
			}

			float inv = 1f / UnityEngine.Mathf.Sqrt(sqr);
			x = x * inv;
			z = inv * z;
		}
	}
}
