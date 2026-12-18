using System.Collections.Generic;

namespace App
{
	internal class CosCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "cos";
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
			return UnityEngine.Mathf.Cos(args[0]);
		}

		public CosCommand()
		{
		}
	}
}
