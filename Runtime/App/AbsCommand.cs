using System.Collections.Generic;

namespace App
{
	internal class AbsCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "abs";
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
			return System.Math.Abs(args[0]);
		}

		public AbsCommand()
		{
		}
	}
}
