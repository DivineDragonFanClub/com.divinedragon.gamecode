using System.Collections.Generic;

namespace App
{
	internal class LerpCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "lerp";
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
			return UnityEngine.Mathf.Lerp(args[0], args[1], args[2]);
		}

		public LerpCommand()
		{
		}
	}
}
