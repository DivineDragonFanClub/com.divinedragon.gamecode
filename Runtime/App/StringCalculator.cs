using System.Collections.Generic;

namespace App
{
	public class StringCalculator : CalculatorUtil
	{
		protected List<Entity> m_Entitys;
		protected List<int> m_Polishs;

		public List<int> Polishs
		{
			get
			{
				return m_Polishs;
			}
		}

		public Entity this[int index]
		{
			get
			{
				return m_Entitys[index];
			}
		}

		public StringCalculator()
		{
			m_Entitys = new List<Entity>();
			m_Polishs = new List<int>();
		}

		public StringCalculator(string name)
		{
			m_Entitys = new List<Entity>();
			m_Polishs = new List<int>();
			Setup(name);
		}

		private static string TrimString(string name)
		{
			string text = "";
			int depth = 0;
			for (int i = 0; i < name.Length; i++)
			{
				if (depth < 1)
				{
					if (IsEmpty(name[i]))
					{
						continue;
					}

					if (IsString(name[i]))
					{
						depth++;
					}
				}
				else if (IsString(name[i]))
				{
					depth--;
				}

				text += name[i].ToString();
			}

			return text;
		}

		public void Setup(string name)
		{
			m_Entitys.Clear();
			string text = TrimString(name);
			int i = 0;
			while (i < text.Length)
			{
				if (IsNumber(text[i]))
				{
					string number = StringToNumber(text, i);
					m_Entitys.Add(new Entity(Type.Number, number, float.Parse(number)));
					i += number.Length;
				}
				else if (IsString(text[i]))
				{
					string str = StringToString(text, i);
					m_Entitys.Add(new Entity(Type.String, str, 0f));
					i += str.Length + 2;
				}
				else if (IsArgs(text, i))
				{
					string args = StringToArgs(text, i);
					i += args.Length;
					m_Entitys.Add(new Entity(Type.Args, args, (float)(args[3] - '0')));
				}
				else if (IsCode(text[i]))
				{
					if (GetThreeType(text, i) != Type.None)
					{
						Type three = GetThreeType(text, i);
						string str = text[i].ToString() + text[i + 1].ToString() + text[i + 2].ToString();
						m_Entitys.Add(new Entity(three, str, 0f));
						i += 3;
					}
					else if (GetDoubleType(text, i) != Type.None)
					{
						Type two = GetDoubleType(text, i);
						string str = text[i].ToString() + text[i + 1].ToString();
						m_Entitys.Add(new Entity(two, str, 0f));
						i += 2;
					}
					else
					{
						Type single = GetSingleType(text[i]);
						Type old = m_Entitys.Count < 1 ? Type.None : m_Entitys[m_Entitys.Count - 1].Type;
						if (IsNegative(single, old))
						{
							m_Entitys.Add(new Entity(Type.Negative, "NEGATIVE", 0f));
						}
						else
						{
							m_Entitys.Add(new Entity(single, text[i].ToString(), 0f));
						}

						i++;
					}
				}
				else
				{
					string variable = StringToName(text, i);
					i += variable.Length;
					if (i < text.Length && text[i] == '(')
					{
						m_Entitys.Add(new Entity(Type.Function, variable, 0f));
					}
					else
					{
						m_Entitys.Add(new Entity(Type.Variable, variable, 0f));
					}
				}
			}

			m_Polishs.Clear();
			int index = 0;
			while (index < m_Entitys.Count)
			{
				index = CalcReversePolish(index) + 1;
			}
		}

		private int CalcReversePolish(int index)
		{
			Stack<int> stack = new Stack<int>();
			while (index < m_Entitys.Count)
			{
				Type type = m_Entitys[index].Type;
				switch (type)
				{
					case Type.Number:
					case Type.Variable:
					case Type.Args:
					case Type.String:
						m_Polishs.Add(index);
						break;
					case Type.Open:
						index = CalcReversePolish(index + 1);
						break;
					case Type.Close:
						while (stack.Count > 0)
						{
							m_Polishs.Add(stack.Pop());
						}

						return index;
					default:
						while (stack.Count > 0)
						{
							if (GetPriority(m_Entitys[stack.Peek()].Type) < GetPriority(type))
							{
								break;
							}

							m_Polishs.Add(stack.Pop());
						}

						stack.Push(index);
						break;
				}

				index++;
			}

			while (stack.Count > 0)
			{
				m_Polishs.Add(stack.Pop());
			}

			return m_Entitys.Count;
		}

		public override string ToString()
		{
			string text = "";
			foreach (int polish in m_Polishs)
			{
				text = text + m_Entitys[polish].Name + " ";
			}

			return text;
		}
	}
}
