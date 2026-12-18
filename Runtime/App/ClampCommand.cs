using System.Collections.Generic;

namespace App
{
	internal class ClampCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "clamp";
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
			return UnityEngine.Mathf.Clamp(args[0], args[1], args[2]);
		}

		public ClampCommand()
		{
		}
	}
}
