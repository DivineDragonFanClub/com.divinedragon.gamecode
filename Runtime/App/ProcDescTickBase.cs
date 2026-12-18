namespace App
{
	public abstract class ProcDescTickBase : ProcDesc
	{
		public ProcDescTickBase(Type type) : base(type)
		{
		}

		public override Result Execute(ProcInst inst)
		{
			int descIndex = inst.DescIndex;
			ExecuteImpl(inst);
			if (inst.IsDead())
			{
				return Result.End;
			}

			if (descIndex == inst.DescIndex)
			{
				return Result.Keep;
			}

			if (inst.IsContinueExecute())
			{
				return Result.CalledNextImm;
			}

			return Result.CalledNext;
		}

		protected abstract void ExecuteImpl(ProcInst inst);
	}
}
