using UnityEngine;

namespace Combat
{
	public sealed class Parabola
	{
		public float in_Speed { get; set; }
		public float in_Mass { get; set; }
		public Vector3 in_StartPos { get; set; }
		public Vector3 in_EndPos { get; set; }
		public float in_WeaponLength { get; set; }
		public float out_FlyingTime { get; private set; }
		public Vector3 out_InitialVelocity { get; private set; }
		public Vector3 out_WorldHitDir { get; private set; }

		public Vector3 WorldCentroidOffset
		{
			get
			{
				return out_WorldHitDir * in_WeaponLength;
			}
		}

		public void Calculate()
		{
			float timeToHit = 0f;
			Vector3 start = in_StartPos;
			Vector3 end = in_EndPos;
			Vector3 target;
			target.y = end.y - start.y;
			target.x = end.x - start.x;
			target.z = end.z - start.z;
			Vector3 velocity = CalculateTrajectoryVelocity(target, in_Speed, out timeToHit);
			out_InitialVelocity = velocity;
			out_FlyingTime = timeToHit;
			float gravityY = Physics.gravity.y;
			Vector3 initialVelocity = out_InitialVelocity;
			float nextTime = out_FlyingTime + 0.033333335f;
			float nextGravityY = Physics.gravity.y;
			Vector3 delta;
			delta.x = nextTime * initialVelocity.x - velocity.x * timeToHit;
			delta.y = nextTime * initialVelocity.y + nextTime * (nextTime * (nextGravityY * 0.5f)) - (velocity.y * timeToHit + timeToHit * (timeToHit * (gravityY * 0.5f)));
			delta.z = nextTime * initialVelocity.z - velocity.z * timeToHit;
			out_WorldHitDir = delta.normalized;
		}

		public void RecalcInitialVelocity(float flyingTime)
		{
			float inverse = 1f / flyingTime;
			Vector3 start = in_StartPos;
			Vector3 end = in_EndPos;
			Vector3 gravity = Physics.gravity;
			Vector3 velocity;
			velocity.x = inverse * (end.x - start.x);
			velocity.y = inverse * (end.y - start.y) + gravity.y * -0.5f * flyingTime;
			velocity.z = inverse * (end.z - start.z);
			out_InitialVelocity = velocity;
		}

		public static float Kmph_mps(float kmph)
		{
			return kmph * 1000f / 3600f;
		}

		private static Vector2 CalculateTrajectoryVelocity2D(in Vector2 target, float power)
		{
			if (target.x != 0f)
			{
				float gravityY = Physics.gravity.y;
				float x = target.x;
				float a = x * gravityY * x / ((power + power) * power);
				float b = x / a;
				float discriminant = b * b * 0.25f - (a - target.y) / a;
				if (!(discriminant < 0f))
				{
					float root = Mathf.Abs(Mathf.Sqrt(discriminant));
					float angle1 = Mathf.Atan(b * -0.5f + root);
					float angle2 = Mathf.Atan(b * -0.5f - root);
					float cos1 = Mathf.Cos(angle1);
					float sin1 = Mathf.Sin(angle1);
					float cos2 = Mathf.Cos(angle2);
					float sin2 = Mathf.Sin(angle2);
					float resultY = sin2 * power;
					float resultX;
					if (sin1 * power < resultY)
					{
						resultX = cos1 * power;
						resultY = sin1 * power;
					}
					else
					{
						resultX = cos2 * power;
					}

					return new Vector2(resultX, resultY);
				}
			}

			return Vector2.zero;
		}

		public static Vector3 CalculateTrajectoryVelocity(Vector3 target, float power, out float timeToHit)
		{
			float horizontal = Mathf.Sqrt(target.x * target.x + target.z * target.z);
			Vector2 local;
			local.x = horizontal;
			local.y = target.y;
			Vector2 velocity2D = CalculateTrajectoryVelocity2D(local, power);
			if (velocity2D == Vector2.zero)
			{
				power *= 1.3f;
				local.x = horizontal;
				local.y = target.y;
				velocity2D = CalculateTrajectoryVelocity2D(local, power);
				if (velocity2D == Vector2.zero)
				{
					power *= 1.3f;
					local.x = horizontal;
					local.y = target.y;
					velocity2D = CalculateTrajectoryVelocity2D(local, power);
					if (velocity2D == Vector2.zero)
					{
						power *= 1.3f;
						local.x = horizontal;
						local.y = target.y;
						velocity2D = CalculateTrajectoryVelocity2D(local, power);
						if (velocity2D == Vector2.zero)
						{
							power *= 1.3f;
							local.x = horizontal;
							local.y = target.y;
							velocity2D = CalculateTrajectoryVelocity2D(local, power);
							if (velocity2D == Vector2.zero)
							{
								local.x = horizontal;
								local.y = target.y;
								velocity2D = CalculateTrajectoryVelocity2D(local, 1000000f);
								Vector2 zero = Vector2.zero;
							}
						}
					}
				}
			}

			timeToHit = horizontal / velocity2D.x;
			float ratio = velocity2D.x / horizontal;
			Vector3 result;
			result.x = target.x * ratio;
			result.z = target.z * ratio;
			result.y = velocity2D.y;
			return result;
		}

		public Parabola()
		{
			in_Mass = 1f;
		}
	}
}
