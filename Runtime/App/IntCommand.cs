using System.Collections.Generic;

namespace App
{
	internal class IntCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "int";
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
			return (float)(int)args[0];
		}

		public IntCommand()
		{
		}
	}
}
