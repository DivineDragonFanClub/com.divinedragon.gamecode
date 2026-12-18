using System.Collections.Generic;

namespace App
{
	public class StructCalculatorData<T> : StructData<T> where T : StructCalculatorData<T>
	{
		private List<CalculatorCommand> m_Commands;
		protected virtual CalculatorManager Calculator
		{
			get
			{
				return null;
			}
		}

		protected CalculatorCommand AddCommand(string name, string func)
		{
			if (Calculator == null)
			{
				return null;
			}

			FunctionCommand functionCommand = new FunctionCommand(name, func);
			functionCommand.SetDebugDump(true);
			Calculator.AddCommand(functionCommand);
			m_Commands.Add(functionCommand);
			return functionCommand;
		}

		public ConditionGetterCommand AddConditionGetterCommand(string name)
		{
			if (Calculator == null)
			{
				return null;
			}

			ConditionGetterCommand conditionGetterCommand = new ConditionGetterCommand(name);
			conditionGetterCommand.SetDebugDump(true);
			Calculator.AddCommand(conditionGetterCommand);
			m_Commands.Add(conditionGetterCommand);
			return conditionGetterCommand;
		}

		protected void ReleaseCommand()
		{
			if (Calculator != null)
			{
				for (int i = 0; i < m_Commands.Count; i++)
				{
					Calculator.RemoveCommand(m_Commands[i]);
				}
			}

			m_Commands.Clear();
		}

		public StructCalculatorData()
		{
			m_Commands = new List<CalculatorCommand>();
		}
	}
}
