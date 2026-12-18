using System.Collections.Generic;

namespace App
{
	internal class CondCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "cond";
			}
		}

		public override int ArgNum
		{
			get
			{
				return 3;
			}
		}

		public override float Func(List<float> args)
		{
			if (args[0] == 0f)
			{
				return args[2];
			}

			return args[1];
		}

		public CondCommand()
		{
		}
	}
}
