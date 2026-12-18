namespace App
{
	public class GodPool : SingletonPool<GodPool, GodUnit>
	{

		public GodPool() : base(0x80)
		{
		}

		public static GodUnit TryGet(GodData data, bool includeReserved = false)
		{
			if (data == null)
			{
				return null;
			}

			if (SingletonClass<GodPool>.Instance == null)
			{
				return null;
			}

			GodUnit god = TryGetImpl(data, includeReserved);
			if (god == null)
			{
				GodData[] changeData = data.ChangeData;
				if (changeData == null)
				{
					return null;
				}

				for (int i = 0; i < changeData.Length; i++)
				{
					god = TryGetImpl(changeData[i], includeReserved);
					if (god != null)
					{
						return god;
					}

					changeData = data.ChangeData;
				}

				god = null;
			}

			return god;
		}

		private static GodUnit TryGetImpl(GodData data, bool includeReserved)
		{
			foreach (GodUnit god in SingletonClass<GodPool>.Instance)
			{
				GodData godData = god.Data;
				if (godData != null && god.Parent != null && god.Parent.GetStatus().Test(Unit.Status.Engaging))
				{
					godData = godData.MainData;
				}

				if (godData == data && (includeReserved || !god.IsReservedDeleting))
				{
					return god;
				}
			}

			return null;
		}

		public static bool HasArmlet()
		{
			if (Instance)
			{
				foreach (GodUnit god in Instance)
				{
					GodData data = god.Data;
					if (data != null && data.ForceType == Force.Type.Player && data.Flag.Test(GodData.Flags.Armlet))
					{
						return true;
					}
				}
			}

			return false;
		}
	}
}
