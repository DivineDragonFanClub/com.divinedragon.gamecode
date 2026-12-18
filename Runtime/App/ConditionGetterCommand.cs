using System.Collections.Generic;

namespace App
{
	public class ConditionGetterCommand : CalculatorCommand
	{
		private class Command
		{
			public StringCalculator Condition;
			public StringCalculator Function;
			public Command()
			{
			}
		}

		private List<Command> m_Commands;
		private string m_Name;
		public override string Name
		{
			get
			{
				return m_Name;
			}
		}

		public ConditionGetterCommand(string name)
		{
			m_Commands = new List<Command>();
			m_Name = name;
		}

		public override float Get(object obj1, object obj2)
		{
			return Func((List<float>)null, obj1, obj2);
		}

		public override float Func(List<float> args, object obj1, object obj2)
		{
			for (int i = 0; i < m_Commands.Count; i++)
			{
				if (m_Commands[i].Condition == null || base.Manager.Calculate(m_Commands[i].Condition, args, obj1, obj2) != 0f)
				{
					if (m_Commands[i].Function != null)
					{
						return base.Manager.Calculate(m_Commands[i].Function, this, args, obj1, obj2);
					}
				}
			}

			return 0f;
		}

		public void Add(string condtion, string funcion)
		{
			Command command = new Command();
			if (condtion != null)
			{
				command.Condition = new StringCalculator(condtion);
			}

			if (funcion != null)
			{
				command.Function = new StringCalculator(funcion);
			}

			m_Commands.Add(command);
		}
	}
}
