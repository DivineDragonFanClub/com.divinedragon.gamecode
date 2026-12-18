using System.Collections.Generic;

namespace App
{
	internal class SinCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "sin";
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
			return UnityEngine.Mathf.Sin(args[0]);
		}

		public SinCommand()
		{
		}
	}
}
