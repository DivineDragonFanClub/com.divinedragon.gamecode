using System.Collections.Generic;

namespace App
{
	internal class RandomCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "rand";
			}
		}

		public override int ArgNum
		{
			get
			{
				return 1;
			}
		}

		public override float Get()
		{
			return Random.Game.GetValue() % 1000000;
		}

		public override float Func(List<float> args)
		{
			int value = Random.Game.GetValue();
			int divisor = (int)System.Math.Abs(args[0]);
			return value % divisor;
		}

		public RandomCommand()
		{
		}
	}
}
