using App;

namespace Combat
{
	internal static class __SkillStackEx
	{
		public static bool IsNotNull(this SkillStack ss)
		{
			return !ss.IsNull();
		}

		public static bool IsNull(this SkillStack ss)
		{
			if (ss == null)
			{
				return true;
			}

			foreach (SkillStack.Packet packet in ss.list)
			{
				if (packet != null)
				{
					return false;
				}
			}

			return true;
		}

		public static bool Has(this SkillStack ss, string name)
		{
			return ss.Get(name) != null;
		}

		public static SkillStack.Packet Get(this SkillStack ss, string name)
		{
			if (ss == null)
			{
				return null;
			}

			foreach (SkillStack.Packet packet in ss.list)
			{
				if (packet != null && packet.Data.Sid.StartsWith(name))
				{
					return packet;
				}
			}

			return null;
		}
	}
}
