using System.Collections.Generic;

namespace App
{
	internal class FunctionCommand : CalculatorCommand
	{
		private string m_Name;
		private StringCalculator m_Function;
		public override string Name
		{
			get
			{
				return m_Name;
			}
		}

		public FunctionCommand(string name, string func)
		{
			m_Name = name;
			m_Function = new StringCalculator(func);
		}

		public override float Get(object obj)
		{
			return Func(obj);
		}

		public override float Get(object obj1, object obj2)
		{
			return Func(obj1, obj2);
		}

		public override float Func(List<float> args, object obj)
		{
			return Manager.Calculate(m_Function, this, args, obj, null);
		}

		public override float Func(List<float> args, object obj1, object obj2)
		{
			return Manager.Calculate(m_Function, this, args, obj1, obj2);
		}
	}
}
