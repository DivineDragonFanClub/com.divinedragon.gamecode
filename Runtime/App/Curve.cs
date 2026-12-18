using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class Curve
	{
		public enum Type
		{
			Linear,
			Accel,
			Decel,
			AccelDecel,
			DecelAccel,
			LinearDecel,
			LinearAccel,
			DecelLinear,
			AccelLinear
		}

		public static float Calc(Type type, float prev, float next, float now, float term = 1f, int num = 2)
		{
			float a;
			float b;
			float c;
			float d;
			float e;
			float f;
			switch (type)
			{
				default:
					return ((next - prev) * now) / term + prev;
				case Type.Accel:
					a = now;
					b = term;
					for (int i = 1; i < num; i++)
					{
						a *= now;
						b *= term;
					}

					return ((next - prev) * a) / b + prev;
				case Type.Decel:
					c = term - now;
					a = c;
					b = term;
					for (int i = 1; i < num; i++)
					{
						a *= c;
						b *= term;
					}

					return next - ((next - prev) * a) / b;
				case Type.AccelDecel:
					b = term * 0.5f;
					a = (next - prev) * 0.5f + prev;
					if (b <= now)
					{
						d = b - (now - b);
						c = b;
						e = d;
						for (int i = 1; i < num; i++)
						{
							c *= b;
							e *= d;
						}

						return next - ((next - a) * e) / c;
					}

					c = b;
					e = now;
					for (int i = 1; i < num; i++)
					{
						c *= b;
						e *= now;
					}

					return ((a - prev) * e) / c + prev;
				case Type.DecelAccel:
					b = term * 0.5f;
					a = (next - prev) * 0.5f + prev;
					if (b <= now)
					{
						d = now - b;
						c = b;
						e = d;
						for (int i = 1; i < num; i++)
						{
							c *= b;
							e *= d;
						}

						return a + ((next - a) * e) / c;
					}

					d = b - now;
					c = b;
					e = d;
					for (int i = 1; i < num; i++)
					{
						c *= b;
						e *= d;
					}

					return a - ((a - prev) * e) / c;
				case Type.LinearDecel:
					a = now / term + 0f;
					c = term - now;
					d = c;
					e = term;
					for (int i = 1; i < num; i++)
					{
						d *= c;
						e *= term;
					}

					f = 1f - d / e;
					return (next - prev) * (a + ((f - a) * now) / term) + prev;
				case Type.LinearAccel:
					a = now / term + 0f;
					c = now;
					d = term;
					for (int i = 1; i < num; i++)
					{
						c *= now;
						d *= term;
					}

					f = c / d + 0f;
					return (next - prev) * (a + ((f - a) * now) / term) + prev;
				case Type.DecelLinear:
					c = term - now;
					d = c;
					e = term;
					for (int i = 1; i < num; i++)
					{
						d *= c;
						e *= term;
					}

					a = 1f - d / e;
					f = now / term + 0f;
					return (next - prev) * (a + ((f - a) * now) / term) + prev;
				case Type.AccelLinear:
					c = now;
					d = term;
					for (int i = 1; i < num; i++)
					{
						c *= now;
						d *= term;
					}

					a = c / d + 0f;
					f = now / term + 0f;
					return (next - prev) * (a + ((f - a) * now) / term) + prev;
			}
		}

		public Curve()
		{
		}
	}
}
