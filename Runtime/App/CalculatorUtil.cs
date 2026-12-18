using System.Collections.Generic;

namespace App
{
	public class CalculatorUtil
	{
		public enum Type
		{
			None,
			Add,
			Sub,
			Mul,
			Div,
			Per,
			Or,
			And,
			Xor,
			LShift,
			RShift,
			Equal,
			Nequal,
			Less,
			Lequal,
			Greater,
			Gequal,
			Assign,
			OrAssign,
			AndAssign,
			XorAssign,
			AddAssign,
			SubAssign,
			MulAssign,
			DivAssign,
			PerAssign,
			LSAssign,
			RSAssign,
			Open,
			Close,
			Comma,
			LogOr,
			LogAnd,
			Negative,
			Number,
			Variable,
			Function,
			Args,
			String
		}

		public class Entity
		{
			private Type m_Type;
			private string m_Name;
			private float m_Value;
			private int m_Code;
			public Type Type
			{
				get
				{
					return m_Type;
				}
			}

			public string Name
			{
				get
				{
					return m_Name;
				}
			}

			public float Value
			{
				get
				{
					return m_Value;
				}
			}

			public int Code
			{
				get
				{
					return m_Code;
				}
			}

			public Entity(Type type, string name, float value = 0f)
			{
				m_Name = name;
				m_Type = type;
				m_Value = value;
				m_Code = name.GetHashCode();
			}
		}

		public static List<float> NullArgs = new List<float>();
		protected static int GetPriority(Type type)
		{
			switch (type)
			{
				case Type.Mul:
				case Type.Div:
					return 1;
				case Type.LShift:
				case Type.RShift:
					return -1;
				case Type.Equal:
				case Type.Nequal:
				case Type.Less:
				case Type.Lequal:
				case Type.Greater:
				case Type.Gequal:
					return -2;
				case Type.Assign:
				case Type.OrAssign:
				case Type.AndAssign:
				case Type.XorAssign:
				case Type.AddAssign:
				case Type.SubAssign:
				case Type.MulAssign:
				case Type.DivAssign:
				case Type.PerAssign:
				case Type.LSAssign:
				case Type.RSAssign:
					return -5;
				case Type.Comma:
					return -4;
				case Type.LogOr:
				case Type.LogAnd:
					return -3;
				case Type.Negative:
					return 2;
				case Type.Function:
					return 3;
				default:
					return 0;
			}
		}

		protected static bool IsNegative(Type now, Type old)
		{
			if (now == Type.Sub && old != Type.Number && old != Type.Variable)
			{
				return old != Type.Close;
			}

			return false;
		}

		protected static Type GetSingleType(char name)
		{
			switch (name)
			{
				case '%':
					return Type.Per;
				case '&':
					return Type.And;
				case '(':
					return Type.Open;
				case ')':
					return Type.Close;
				case '*':
					return Type.Mul;
				case '+':
					return Type.Add;
				case ',':
					return Type.Comma;
				case '-':
					return Type.Sub;
				case '/':
					return Type.Div;
				case '<':
					return Type.Less;
				case '=':
					return Type.Assign;
				case '>':
					return Type.Greater;
				case '^':
					return Type.Xor;
				case '|':
					return Type.Or;
				default:
					return Type.None;
			}
		}

		protected static Type GetThreeType(string name, int index)
		{
			if (index < name.Length - 2)
			{
				if (name[index] == name[index + 1] && name[index + 2] == '=')
				{
					char c = name[index];
					if (c == '<')
					{
						return Type.LSAssign;
					}

					if (c == '>')
					{
						return Type.RSAssign;
					}

					return Type.None;
				}
			}

			return Type.None;
		}

		protected static Type GetDoubleType(string name, int index)
		{
			if (index < name.Length - 1)
			{
				if (name[index] == name[index + 1])
				{
					switch (name[index])
					{
						case '&':
							return Type.LogAnd;
						case '<':
							return Type.LShift;
						case '=':
							return Type.Equal;
						case '>':
							return Type.RShift;
						case '|':
							return Type.LogOr;
					}
				}
				else if (name[index + 1] == '=')
				{
					switch (name[index])
					{
						case '!':
							return Type.Nequal;
						case '%':
							return Type.PerAssign;
						case '&':
							return Type.AndAssign;
						case '*':
							return Type.MulAssign;
						case '+':
							return Type.AddAssign;
						case '-':
							return Type.SubAssign;
						case '/':
							return Type.DivAssign;
						case '<':
							return Type.Lequal;
						case '=':
							return Type.Equal;
						case '>':
							return Type.Gequal;
						case '^':
							return Type.XorAssign;
						case '|':
							return Type.OrAssign;
					}
				}
			}

			return Type.None;
		}

		protected static bool IsCode(char name)
		{
			switch (name)
			{
				case '!':
				case '%':
				case '&':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '-':
				case '/':
				case '<':
				case '=':
				case '>':
				case '^':
				case '|':
				case '~':
					return true;
				default:
					return false;
			}
		}

		protected static bool IsNumber(char name)
		{
			return name == '.' || (name >= '0' && name <= '9');
		}

		protected static bool IsString(char name)
		{
			return name == '"';
		}

		protected static bool IsArgs(string name, int index)
		{
			if (name[index] == 'a' && name[index + 1] == 'r' && name[index + 2] == 'g')
			{
				char next = name[index + 3];
				return true;
			}

			return false;
		}

		protected static bool IsEmpty(char name)
		{
			return name == ' ' || name == ';' || name == '　';
		}

		protected static string StringToNumber(string name, int index)
		{
			string text = "";
			while (index < name.Length)
			{
				char c = name[index];
				if (c != '.' && (c < '0' || c > '9'))
				{
					return text;
				}

				text += name[index].ToString();
				index++;
			}

			return text;
		}

		protected static string StringToString(string name, int index)
		{
			string text = "";
			if (name[index] == '"')
			{
				for (int i = index + 1; i < name.Length; i++)
				{
					if (name[i] == '"')
					{
						return text;
					}

					text += name[i].ToString();
				}
			}

			return text;
		}

		protected static string StringToArgs(string name, int index)
		{
			return name.Substring(index, 4);
		}

		protected static string StringToName(string name, int index)
		{
			if (name.Length <= index)
			{
				return null;
			}

			string text = null;
			do
			{
				if (IsCode(name[index]))
				{
					return text;
				}

				if (IsNumber(name[index]))
				{
					return text;
				}

				if (IsEmpty(name[index]))
				{
					return text;
				}

				text += name[index].ToString();
				index++;
			}
			while (index < name.Length);
			return text;
		}

		public CalculatorUtil()
		{
		}
	}
}
