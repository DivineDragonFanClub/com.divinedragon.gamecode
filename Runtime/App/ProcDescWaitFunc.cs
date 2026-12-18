namespace App
{
	public abstract class ProcDescWaitFunc : ProcDesc
	{
		public ProcDescWaitFunc() : base(Type.WaitFunc)
		{
		}

		protected abstract bool IsWait(ProcInst inst);
		public override Result Execute(ProcInst inst)
		{
			if (IsWait(inst))
			{
				return Result.Keep;
			}

			return Result.NextImm;
		}
	}
}
