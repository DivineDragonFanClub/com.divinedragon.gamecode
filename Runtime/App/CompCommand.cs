using System.Collections.Generic;

namespace App
{
	internal class CompCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "comp";
			}
		}

		public override int ArgNum
		{
			get
			{
				return 4;
			}
		}

		public override float Func(List<float> args)
		{
			if (args[0] < 0f)
			{
				return args[1];
			}

			if (args[0] != 0f)
			{
				return args[3];
			}

			return args[2];
		}

		public CompCommand()
		{
		}
	}
}
