using System.Collections.Generic;

namespace App
{
	public class CalculatorCommand
	{
		public CalculatorManager Manager { get; set; }

		public virtual string Name
		{
			get
			{
				return "null";
			}
		}

		public virtual string Header
		{
			get
			{
				return "";
			}
		}

		public virtual string Footer
		{
			get
			{
				return "";
			}
		}

		public virtual int ArgNum
		{
			get
			{
				return 0;
			}
		}

		public virtual float Get()
		{
			return 0f;
		}

		public virtual float Get(object obj)
		{
			return Get();
		}

		public virtual float Get(object obj1, object obj2)
		{
			return Get(obj1);
		}

		public virtual void Set(float value)
		{
		}

		public virtual void Set(float value, object obj)
		{
			Set(value);
		}

		public virtual void Set(float value, object obj1, object obj2)
		{
			Set(value, obj1);
		}

		public virtual float Func(object obj)
		{
			return Func(CalculatorUtil.NullArgs, obj);
		}

		public virtual float Func(object obj1, object obj2)
		{
			return Func(CalculatorUtil.NullArgs, obj1, obj2);
		}

		public virtual float Func(List<float> args)
		{
			return 0f;
		}

		public virtual float Func(List<float> args, object obj)
		{
			return Func(args);
		}

		public virtual float Func(List<float> args, object obj1, object obj2)
		{
			return Func(args, obj1);
		}

		public virtual float Func(string arg)
		{
			return 0f;
		}

		public virtual float Func(string arg, object obj)
		{
			return Func(arg);
		}

		public virtual float Func(string arg, object obj1, object obj2)
		{
			return Func(arg, obj1);
		}

		public CalculatorCommand SetDebugDump(bool enable)
		{
			return this;
		}

		public CalculatorCommand()
		{
		}
	}
}
