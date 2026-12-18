using System.Collections.Generic;

namespace App
{
	internal class TanCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "tan";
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
			return UnityEngine.Mathf.Tan(args[0]);
		}

		public TanCommand()
		{
		}
	}
}
