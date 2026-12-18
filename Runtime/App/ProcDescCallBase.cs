namespace App
{
	public abstract class ProcDescCallBase : ProcDesc
	{
		public ProcDescCallBase(Type type) : base(type)
		{
		}

		public override Result Execute(ProcInst inst)
		{
			ExecuteImpl(inst);
			if (inst.IsDead())
			{
				return Result.End;
			}

			return Result.NextImm;
		}

		protected abstract void ExecuteImpl(ProcInst inst);
	}
}
