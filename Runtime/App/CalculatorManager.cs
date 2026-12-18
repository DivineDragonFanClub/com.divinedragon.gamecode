using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class CalculatorManager : CalculatorUtil
	{
		public class CommandList : Dictionary<int, CalculatorCommand>
		{
			public CommandList()
			{
				;
			}
		}

		private class CommandStack
		{
			public Stack<float> ValueStack;
			public Stack<int> IndexStack;
			public List<float> StackArgs;
			public List<float> LocalArgs;
			public List<float> TempArgs;
			public void Clear()
			{
				ValueStack.Clear();
				IndexStack.Clear();
				StackArgs.Clear();
				LocalArgs.Clear();
				TempArgs.Clear();
			}

			public CommandStack()
			{
				ValueStack = new Stack<float>(32);
				IndexStack = new Stack<int>(32);
				StackArgs = new List<float>(16);
				LocalArgs = new List<float>(16);
				TempArgs = new List<float>(16);
			}
		}

		private class StackPool : Stack<CommandStack>
		{
			public StackPool()
			{
				for (int i = 0; i < 32; i++)
				{
					Push(new CommandStack());
				}
			}
		}

		private static object s_lockObject = new object ();
		private CommandList m_CommandList;
		private const int STACK_MAX = 32;
		private const int ARGS_MAX = 16;
		private StackPool m_Pool;
		public CalculatorManager()
		{
			m_CommandList = new CommandList();
			m_Pool = new StackPool();
			AddCommand(new IntCommand());
			AddCommand(new MinCommand());
			AddCommand(new MaxCommand());
			AddCommand(new ClampCommand());
			AddCommand(new AbsCommand());
			AddCommand(new PowCommand());
			AddCommand(new SqrtCommand());
			AddCommand(new LogCommand());
			AddCommand(new ExpCommand());
			AddCommand(new RoundCommand());
			AddCommand(new SinCommand());
			AddCommand(new CosCommand());
			AddCommand(new TanCommand());
			AddCommand(new LerpCommand());
			AddCommand(new RandomCommand());
			AddCommand(new StrlenCommand());
			AddCommand(new CondCommand());
			AddCommand(new CompCommand());
			AddCommand(new BitCommand());
			AddCommand(new ScaleCommand());
		}

		public CalculatorCommand FindCommand(string name)
		{
			int key = name.GetHashCode();
			CalculatorCommand command = null;
			if (!m_CommandList.TryGetValue(key, out command))
			{
				command = null;
			}

			return command;
		}

		public CalculatorCommand AddCommand(CalculatorCommand command)
		{
			string.IsNullOrEmpty(command.Name);
			int key = (command.Header + command.Name + command.Footer).GetHashCode();
			command.Manager = this;
			if (!m_CommandList.ContainsKey(key))
			{
				m_CommandList.Add(key, command);
			}

			return command;
		}

		public void RemoveCommand(CalculatorCommand command)
		{
			int key = string.Concat(command.Header, command.Name, command.Footer).GetHashCode();
			if (m_CommandList.ContainsKey(key))
			{
				m_CommandList.Remove(key);
			}
		}

		public float RunCommand(string name, [Optional] object obj1, [Optional] object obj2)
		{
			int key = name.GetHashCode();
			CalculatorCommand command;
			bool found = m_CommandList.TryGetValue(key, out command);
			float result = 0f;
			if (command != null && found)
			{
				result = command.Func(obj1, obj2);
			}

			return result;
		}

		public float Calculate(StringCalculator calcurator, CalculatorCommand command, List<float> args, object obj1, object obj2)
		{
			return Calculate(calcurator, args, obj1, obj2);
		}

		public float Calculate(StringCalculator calcurator, List<float> args, object obj1, object obj2)
		{
			lock (s_lockObject)
			{
				if (calcurator == null)
				{
					return 0f;
				}

				CommandStack stack = m_Pool.Pop();
				stack.Clear();
				for (int i = 0; i < args.Count; i++)
				{
					stack.StackArgs.Add(args[i]);
				}

				List<int> polishs = calcurator.Polishs;
				for (int i = 0; i < polishs.Count; i++)
				{
					int index = polishs[i];
					CalculatorUtil.Entity entity = calcurator[index];
					int type = (int)entity.Type;
					switch (type)
					{
						case 0x1e:
						{
							float top = stack.ValueStack.Pop();
							float second = stack.ValueStack.Pop();
							int topIndex = stack.IndexStack.Pop();
							stack.IndexStack.Pop();
							stack.LocalArgs.Add(second);
							stack.ValueStack.Push(top);
							stack.IndexStack.Push(topIndex);
							break;
						}

						default:
						{
							if ((uint)(type - 0x11) > 10)
							{
								float right = stack.ValueStack.Pop();
								float left = stack.ValueStack.Pop();
								stack.IndexStack.Pop();
								int opIndex = stack.IndexStack.Pop();
								switch (type)
								{
									case 1:
										stack.ValueStack.Push(right + left);
										break;
									case 2:
										stack.ValueStack.Push(left - right);
										break;
									case 3:
										stack.ValueStack.Push(right * left);
										break;
									case 4:
										stack.ValueStack.Push(left / right);
										break;
									case 5:
										stack.ValueStack.Push((float)((int)left % (int)right));
										break;
									case 6:
										stack.ValueStack.Push((float)((int)left | (int)right));
										break;
									case 7:
										stack.ValueStack.Push((float)((int)left & (int)right));
										break;
									case 8:
										stack.ValueStack.Push((float)((int)left ^ (int)right));
										break;
									case 9:
										stack.ValueStack.Push((float)((int)left << (int)right));
										break;
									case 10:
										stack.ValueStack.Push((float)((int)left >> (int)right));
										break;
									case 0xb:
										stack.ValueStack.Push(left == right ? 1f : 0f);
										break;
									case 0xc:
										stack.ValueStack.Push(left != right ? 1f : 0f);
										break;
									case 0xd:
										stack.ValueStack.Push(left < right ? 1f : 0f);
										break;
									case 0xe:
										stack.ValueStack.Push(left <= right ? 1f : 0f);
										break;
									case 0xf:
										stack.ValueStack.Push(left > right ? 1f : 0f);
										break;
									case 0x10:
										stack.ValueStack.Push(left >= right ? 1f : 0f);
										break;
									default:
										stack.ValueStack.Push(0f);
										break;
									case 0x1f:
										stack.ValueStack.Push((left != 0f || right != 0f) ? 1f : 0f);
										break;
									case 0x20:
										stack.ValueStack.Push((left != 0f && right != 0f) ? 1f : 0f);
										break;
								}

								stack.IndexStack.Push(opIndex);
								break;
							}

							float rhs = stack.ValueStack.Pop();
							float lhs = stack.ValueStack.Pop();
							stack.IndexStack.Pop();
							int targetIndex = stack.IndexStack.Pop();
							switch (type)
							{
								case 0x12:
									rhs = (float)((int)lhs | (int)rhs);
									break;
								case 0x13:
									rhs = (float)((int)lhs & (int)rhs);
									break;
								case 0x14:
									rhs = (float)((int)lhs ^ (int)rhs);
									break;
								case 0x15:
									rhs = rhs + lhs;
									break;
								case 0x16:
									rhs = lhs - rhs;
									break;
								case 0x17:
									rhs = rhs * lhs;
									break;
								case 0x18:
									rhs = lhs / rhs;
									break;
								case 0x19:
									rhs = lhs % rhs;
									break;
								case 0x1a:
									rhs = (float)((int)lhs << (int)rhs);
									break;
								case 0x1b:
									rhs = (float)((uint)(int)lhs >> (int)rhs);
									break;
							}

							if ((int)calcurator[targetIndex].Type == 0x23)
							{
								CalculatorUtil.Entity targetEntity = calcurator[targetIndex];
								CalculatorCommand setCommand;
								if (m_CommandList.TryGetValue(targetEntity.Code, out setCommand))
								{
									setCommand.Set(rhs, obj1, obj2);
								}
							}

							stack.IndexStack.Push(targetIndex);
							stack.ValueStack.Push(rhs);
							break;
						}

						case 0x21:
						{
							float value = stack.ValueStack.Pop();
							stack.ValueStack.Push(-value);
							break;
						}

						case 0x22:
							stack.ValueStack.Push(entity.Value);
							stack.IndexStack.Push(index);
							break;
						case 0x23:
						{
							float value = 0f;
							CalculatorCommand command;
							if (m_CommandList.TryGetValue(entity.Code, out command))
							{
								value = command.Get(obj1, obj2);
							}

							stack.ValueStack.Push(value);
							stack.IndexStack.Push(index);
							break;
						}

						case 0x24:
						{
							float value;
							if (stack.IndexStack.Count == 0)
							{
								value = 0f;
								CalculatorCommand command;
								if (m_CommandList.TryGetValue(entity.Code, out command))
								{
									value = command.Func(obj1, obj2);
								}
							}
							else
							{
								float arg = stack.ValueStack.Pop();
								int argIndex = stack.IndexStack.Pop();
								CalculatorUtil.Entity argEntity = calcurator[argIndex];
								value = 0f;
								if ((int)argEntity.Type == 0x26)
								{
									string name = argEntity.Name;
									CalculatorCommand command;
									if (m_CommandList.TryGetValue(entity.Code, out command))
									{
										value = command.Func(name, obj1, obj2);
									}
								}
								else
								{
									CalculatorCommand command;
									if (!m_CommandList.TryGetValue(entity.Code, out command))
									{
										stack.LocalArgs.Clear();
										value = 0f;
									}
									else
									{
										stack.LocalArgs.Add(arg);
										int count = command.ArgNum;
										if (count != 0 && stack.LocalArgs.Count - count != 0)
										{
											int size = stack.LocalArgs.Count;
											int start = size - count;
											if (size < count)
											{
												stack.LocalArgs.Clear();
											}
											else
											{
												for (int j = 0; j < count; j++)
												{
													stack.TempArgs.Add(stack.LocalArgs[start + j]);
												}

												stack.LocalArgs.RemoveRange(start, count);
												value = command.Func(stack.TempArgs, obj1, obj2);
												stack.TempArgs.Clear();
											}
										}
										else
										{
											value = command.Func(stack.LocalArgs, obj1, obj2);
											stack.LocalArgs.Clear();
										}
									}
								}
							}

							stack.ValueStack.Push(value);
							stack.IndexStack.Push(index);
							break;
						}

						case 0x25:
						{
							int argPos = (int)entity.Value;
							float value = 0f;
							if (argPos < stack.StackArgs.Count)
							{
								value = stack.StackArgs[argPos];
							}

							stack.ValueStack.Push(value);
							stack.IndexStack.Push(index);
							break;
						}

						case 0x26:
							stack.ValueStack.Push(entity.Value);
							stack.IndexStack.Push(index);
							break;
					}

					polishs = calcurator.Polishs;
				}

				float result;
				if (stack.ValueStack.Count < 1)
				{
					result = 0f;
				}
				else
				{
					result = stack.ValueStack.Pop();
				}

				m_Pool.Push(stack);
				return result;
			}
		}
	}
}
