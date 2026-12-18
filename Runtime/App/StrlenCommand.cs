namespace App
{
	internal class StrlenCommand : CalculatorCommand
	{
		public override string Name
		{
			get
			{
				return "strlen";
			}
		}

		public override float Func(string arg)
		{
			return arg.Length;
		}

		public StrlenCommand()
		{
		}
	}
}
