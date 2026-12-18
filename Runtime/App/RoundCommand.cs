using System.Collections.Generic;

namespace App
{
	internal class RoundCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "round";
			}
		}

		public override int ArgNum
		{
			get
			{
				return 1;
			}
		}

		public override float Func(List<float> args)
		{
			float value = args[0];
			double integral = (double)(long)value;
			double fraction = (double)value - integral;
			float step;
			if (0f <= value)
			{
				if (fraction != 0.5)
				{
					return (float)(int)(value + 0.5f);
				}

				step = 1f;
			}
			else
			{
				if (fraction != -0.5)
				{
					return (float)(int)(value - 0.5f);
				}

				step = -1f;
			}

			float result = (float)integral;
			if (((long)integral & 1) != 0)
			{
				result = (float)integral + step;
			}

			return result;
		}

		public RoundCommand()
		{
		}
	}
}
