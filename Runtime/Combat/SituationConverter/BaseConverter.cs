namespace Combat.SituationConverter
{
	public abstract class BaseConverter
	{
		protected CameraDataSet DataSet { get; }

		protected bool IsFirstAttack
		{
			get
			{
				return DataSet.Record.CurrentPhase.detail.Any(Phase.Detail.FirstAttack);
			}
		}

		protected bool IsPlayerAttack
		{
			get
			{
				return DataSet.Record.CurrentPhase.AttackSide == 0;
			}
		}

		public BaseConverter(CameraDataSet data)
		{
			DataSet = data;
		}

		public abstract CameraPosition Convert(CameraSituation style, string arg);
		protected CameraPosition NameToPosition(string name)
		{
			if (name.IsNull())
			{
				return (CameraPosition)(-1);
			}

			if (name.IndexOf(',') >= 0)
			{
				string[] array = name.Split(',');
				int index = App.Random.Combat.GetMinMax(0, array.Length - 1);
				name = array[index].Trim();
			}

			if (!System.Enum.TryParse<CameraPosition>(name.Substring(5), true, out var result))
			{
				result = (CameraPosition)(-1);
			}

			return result;
		}
	}
}
