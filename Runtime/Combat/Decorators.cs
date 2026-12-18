using System.Collections.Generic;

namespace Combat
{
	public sealed class Decorators : List<Decorator>
	{

		public static implicit operator bool (Decorators a)
		{
			return a != null;
		}

		public Decorators()
		{
		}
	}
}
