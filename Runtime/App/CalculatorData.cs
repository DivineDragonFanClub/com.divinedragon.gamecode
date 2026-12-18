namespace App
{
	public class CalculatorData : StructCalculatorData<CalculatorData>
	{
		public string Name { get; private set; }
		public string[] Condition { get; private set; }
		public string[] Function { get; private set; }

		protected override CalculatorManager Calculator
		{
			get
			{
				return SystemCalculatorInstance<GameCalculator>.Instance;
			}
		}

		public static void Load()
		{
			StructData<CalculatorData>.Load("Calculator", "共通");
		}

		public override void OnBuild()
		{
			if (Function == null)
			{
				return;
			}

			if (Condition == null)
			{
				if (Function.Length != 0)
				{
					AddCommand(Name, Function[0]);
				}

				return;
			}

			ConditionGetterCommand conditionGetterCommand = AddConditionGetterCommand(Name);
			int num = UnityEngine.Mathf.Max(Condition.Length, Function.Length);
			for (int i = 0; i < num; i++)
			{
				string condtion = i < Condition.Length ? Condition[i] : null;
				string funcion = i < Function.Length ? Function[i] : null;
				conditionGetterCommand.Add(condtion, funcion);
			}
		}

		public override void OnRelease()
		{
			ReleaseCommand();
		}

		public CalculatorData()
		{
			;
		}
	}
}
