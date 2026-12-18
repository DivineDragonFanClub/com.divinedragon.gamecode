namespace App
{
	public class ProcDescEnd : ProcDesc
	{
		public ProcDescEnd() : base(Type.End)
		{
		}

		public override Result Execute(ProcInst inst)
		{
			return Result.End;
		}
	}
}
