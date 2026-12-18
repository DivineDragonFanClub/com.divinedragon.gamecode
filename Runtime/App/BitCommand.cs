using System.Collections.Generic;

namespace App
{
	internal class BitCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "bit";
			}
		}

		public override int ArgNum
		{
			get
			{
				return 2;
			}
		}

		public override float Func(List<float> args)
		{
			if (((int)args[1] & (int)args[0]) != 0)
			{
				return 1f;
			}

			return 0f;
		}

		public BitCommand()
		{
		}
	}
}
