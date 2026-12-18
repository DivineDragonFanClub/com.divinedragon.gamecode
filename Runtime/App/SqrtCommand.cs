using System.Collections.Generic;

namespace App
{
	internal class SqrtCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "sqrt";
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
			return (float)System.Math.Sqrt(args[0]);
		}

		public SqrtCommand()
		{
		}
	}
}
