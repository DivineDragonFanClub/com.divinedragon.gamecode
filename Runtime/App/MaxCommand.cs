using System.Collections.Generic;

namespace App
{
	internal class MaxCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "max";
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
			return UnityEngine.Mathf.Max(args[0], args[1]);
		}

		public MaxCommand()
		{
		}
	}
}
