using System.Collections.Generic;

namespace App
{
	internal class ExpCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "exp";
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
			return UnityEngine.Mathf.Exp(args[0]);
		}

		public ExpCommand()
		{
		}
	}
}
