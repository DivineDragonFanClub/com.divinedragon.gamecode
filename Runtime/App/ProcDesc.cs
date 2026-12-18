namespace App
{
	public abstract class ProcDesc
	{
		public enum Type
		{
			End,
			Halt,
			Jump,
			Label,
			Push,
			Pop,
			Persistent,
			WaitTime,
			WaitFrame,
			Yield,
			Call,
			Tick,
			Args,
			WaitFunc,
			JumpFunc,
			User,
			Max
		}

		public enum Result
		{
			End,
			Keep,
			Next,
			NextImm,
			CalledNext,
			CalledNextImm,
			Jump,
			Push,
			Pop
		}

		protected Type m_Type;
		public Type DescType
		{
			get
			{
				return m_Type;
			}
		}

		public virtual Result Execute(ProcInst inst)
		{
			return Result.NextImm;
		}

		public virtual int Label
		{
			get
			{
				return 0;
			}
		}

		public ProcDesc(Type type)
		{
			m_Type = type;
		}
	}
}
