using System.Collections.Generic;

namespace App
{
	internal class MinCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "min";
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
			return UnityEngine.Mathf.Min(args[0], args[1]);
		}

		public MinCommand()
		{
		}
	}
}
