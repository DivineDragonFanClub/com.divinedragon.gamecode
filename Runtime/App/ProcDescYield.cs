namespace App
{
	public class ProcDescYield : ProcDesc
	{
		public ProcDescYield() : base(Type.Yield)
		{
		}

		public override Result Execute(ProcInst inst)
		{
			return Result.Next;
		}
	}
}
