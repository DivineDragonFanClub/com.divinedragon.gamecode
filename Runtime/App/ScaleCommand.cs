using System.Collections.Generic;

namespace App
{
	internal class ScaleCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "scale";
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
			return UnityEngine.Mathf.Max(args[0] * args[1], (args[0] < args[2]) ? args[0] : args[2]);
		}

		public ScaleCommand()
		{
		}
	}
}
