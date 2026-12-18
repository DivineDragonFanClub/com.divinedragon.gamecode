using System;
using System.Text;

namespace App
{
	public class Proc
	{
		public enum RootType
		{
			Hi,
			Def,
			Low,
			Num
		}
		private static ProcInst[] s_Roots = new ProcInst[3];
		public static void Initialize()
		{
			string[] names = new string[3]
			{
				"Hi",
				"Def",
				"Low"
			};
			if (s_Roots[0] == null)
			{
				s_Roots[0] = new ProcInst();
				s_Roots[0].CreateRoot(names[0]);
			}

			if (s_Roots[1] == null)
			{
				s_Roots[1] = new ProcInst();
				s_Roots[1].CreateRoot(names[1]);
			}

			if (s_Roots[2] == null)
			{
				s_Roots[2] = new ProcInst();
				s_Roots[2].CreateRoot(names[2]);
			}
		}

		public static void Exec(RootType type)
		{
			ProcInst root = s_Roots[(int)type];
			if (root != null)
			{
				ProcInst child = root.GetChild();
				if (child != null)
				{
					child.RecursiveTick();
					child.RecursivePersistentTask();
				}
			}
		}

		public static void Sweep()
		{
			if (s_Roots[0] != null)
			{
				ProcInst child0 = s_Roots[0].GetChild();
				if (child0 != null)
				{
					child0.RecursiveRemove();
				}
			}

			if (s_Roots[1] != null)
			{
				ProcInst child1 = s_Roots[1].GetChild();
				if (child1 != null)
				{
					child1.RecursiveRemove();
				}
			}

			if (s_Roots[2] != null)
			{
				ProcInst child2 = s_Roots[2].GetChild();
				if (child2 != null)
				{
					child2.RecursiveRemove();
				}
			}
		}

		public static T FindByClass<T>()
			where T : ProcInst
		{
			for (int i = 0; i < 3; i++)
			{
				for (ProcInst inst = s_Roots[i]; inst != null; inst = inst.FindNext())
				{
					if (inst is T)
					{
						return (T)inst;
					}
				}
			}

			return null;
		}

		public static ProcInst GetRootDef()
		{
			return s_Roots[1];
		}

		public static ProcInst GetRootLow()
		{
			return s_Roots[2];
		}

		public static ProcDesc End()
		{
			return new ProcDescEnd();
		}

		public static ProcDesc Yield()
		{
			return new ProcDescYield();
		}

		public static ProcDesc Call(ProcVoidMethod function)
		{
			return new ProcDescMCall(function);
		}

		public static ProcDesc WaitWhileTrue(ProcBoolMethod function)
		{
			return new ProcDescMWaitTrue(function);
		}

		public Proc()
		{
		}
	}
}
