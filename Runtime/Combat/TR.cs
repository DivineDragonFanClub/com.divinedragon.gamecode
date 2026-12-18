using UnityEngine;

namespace Combat
{
	public struct TR
	{
		public Vector3 position;
		public Quaternion rotation;
		public static TR identity
		{
			get
			{
				TR result;
				result.position = Vector3.zero;
				result.rotation = Quaternion.identity;
				return result;
			}
		}

		public Vector3 forward
		{
			get
			{
				return rotation * Vector3.forward;
			}

			set
			{
				rotation = Quaternion.LookRotation(value);
			}
		}

		public TR(in Vector3 pos, in Quaternion rot)
		{
			position = pos;
			rotation = rot;
		}

		public TR(in Vector3 pos, in Vector3 forward)
		{
			position = pos;
			rotation = Quaternion.LookRotation(forward);
		}

		public TR(Transform t)
		{
			Vector3 p = t.position;
			position.x = p.z;
			position.y = p.y;
			position.z = p.x;
			rotation = t.rotation;
		}

		public static void Lerp(in TR A, in TR B, float t, out TR C)
		{
			C.position.x = A.position.x + (B.position.x - A.position.x) * t;
			C.position.y = A.position.y + (B.position.y - A.position.y) * t;
			C.position.z = A.position.z + (B.position.z - A.position.z) * t;
			C.rotation = Quaternion.Slerp(A.rotation, B.rotation, t);
		}

		public Vector3 TransformPoint(Vector3 in_pos)
		{
			Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
			return matrix.MultiplyPoint3x4(in_pos);
		}
	}
}
