using System.Collections.Generic;

namespace App
{
	internal class LogCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "log";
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
			return UnityEngine.Mathf.Log(args[0]);
		}

		public LogCommand()
		{
		}
	}
}
