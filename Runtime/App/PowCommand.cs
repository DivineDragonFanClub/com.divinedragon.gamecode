using System.Collections.Generic;

namespace App
{
	internal class PowCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "pow";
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
			return UnityEngine.Mathf.Pow(args[0], args[1]);
		}

		public PowCommand()
		{
		}
	}
}
