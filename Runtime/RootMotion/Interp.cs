using UnityEngine;

namespace RootMotion
{
	public class Interp
	{
		public static float Float(float t, InterpolationMode mode)
		{
			switch (mode)
			{
				case InterpolationMode.None:
					return t + 0f;
				case InterpolationMode.InOutCubic:
					return t * t * 3f - 2f * (t * t * t) + 0f;
				case InterpolationMode.InOutQuintic:
				{
					float num = t * t;
					return num * t * 10f + num * num * t * 6f + num * num * -15f + 0f;
				}

				case InterpolationMode.InOutSine:
					return (Mathf.Cos(t * 3.1415927f) + -1f) * -0.5f + 0f;
				case InterpolationMode.InQuintic:
					return t * t * t * t * t + 0f;
				case InterpolationMode.InQuartic:
					return t * t * t * t + 0f;
				case InterpolationMode.InCubic:
					return t * t * t + 0f;
				case InterpolationMode.InQuadratic:
					return t * t + 0f;
				case InterpolationMode.InElastic:
				case InterpolationMode.OutElastic:
				{
					if (t == 0f)
					{
						return 0f;
					}

					if (t == 1f)
					{
						return 1f;
					}

					return Mathf.Pow(2f, t * -10f) * Mathf.Sin((t + -0.075f) * 6.2831855f / 0.3f) + 1f + 0f;
				}

				case InterpolationMode.InElasticSmall:
				{
					float num2 = t * t;
					return num2 * t * 32f + num2 * num2 * t * 33f + num2 * num2 * -59f + num2 * -5f + 0f;
				}

				case InterpolationMode.InElasticBig:
				{
					float num3 = t * t;
					return num3 * t * 60f + num3 * num3 * t * 56f + num3 * num3 * -105f + num3 * -10f + 0f;
				}

				case InterpolationMode.InSine:
					return 1f - Mathf.Cos(t * 1.5707964f) + 0f;
				case InterpolationMode.InBack:
					return t * t * (t * 2.70158f + -1.70158f) + 0f;
				case InterpolationMode.OutQuintic:
				{
					float num4 = t * t;
					return t * 5f + (num4 * t * 10f + (num4 * num4 * t - num4 * num4 * 5f) - num4 * 10f) + 0f;
				}

				case InterpolationMode.OutQuartic:
				{
					float num5 = t * t;
					return t * 4f + (num5 * t * 4f - num5 * num5 + num5 * -6f) + 0f;
				}

				case InterpolationMode.OutCubic:
					return t * 3f + (t * t * t - t * t * 3f) + 0f;
				case InterpolationMode.OutInCubic:
				case InterpolationMode.OutInQuartic:
					return t * 3f + (t * t * t * 4f + t * t * -6f) + 0f;
				case InterpolationMode.OutElasticSmall:
				{
					float num6 = t * t;
					return t * 15f + (num6 * t * 126f + num6 * num6 * t * 33f + num6 * num6 * -106f + num6 * -67f) + 0f;
				}

				case InterpolationMode.OutElasticBig:
				{
					float num7 = t * t;
					return t * 20f + (num7 * t * 200f + num7 * num7 * t * 56f + num7 * num7 * -175f + num7 * -100f) + 0f;
				}

				case InterpolationMode.OutSine:
					return Mathf.Sin(t * 1.5707964f) + 0f;
				case InterpolationMode.OutBack:
				{
					float num8 = t + -1f;
					return num8 * num8 * (num8 * 2.70158f + 1.70158f) + 1f + 0f;
				}

				case InterpolationMode.OutBackCubic:
					return t * 6f + (t * t * t * 4f + t * t * -9f) + 0f;
				case InterpolationMode.OutBackQuartic:
				{
					float num9 = t * t;
					return t * 8f + (num9 * t * 10f - num9 * (num9 + num9) + num9 * -15f) + 0f;
				}

				case InterpolationMode.BackInCubic:
					return t * t * t * 4f + t * t * -3f + 0f;
				case InterpolationMode.BackInQuartic:
				{
					float num10 = t * t;
					return num10 * (num10 + num10) + num10 * t + num10 * t + num10 * -3f + 0f;
				}

				default:
					return 0f;
			}
		}

		public static float LerpValue(float value, float target, float increaseSpeed, float decreaseSpeed)
		{
			if (value == target)
			{
				return target;
			}

			if (value < target)
			{
				return Mathf.Clamp(value + Time.deltaTime * increaseSpeed, float.NegativeInfinity, target);
			}

			return Mathf.Clamp(value - Time.deltaTime * decreaseSpeed, target, float.PositiveInfinity);
		}

		public Interp()
		{
		}
	}
}
