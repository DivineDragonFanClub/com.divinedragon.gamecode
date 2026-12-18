namespace Combat.SituationConverter
{
	public class ConvertCannon : BaseConverter
	{
		public ConvertCannon(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			App.Map.GetCannonObject(DataSet.PosData.BasePosition[DataSet.Record.IsEnemyAttack ? 1 : 0]);
			App.BattleInfo.FlagField flag = DataSet.Record.Calculator.Info.GetFlag();
			CameraPosition position;
			if (flag.Test(App.BattleInfo.Flags.BowCannon))
			{
				if (situation == CameraSituation.Unusable)
				{
					position = CameraPosition.CannonBow2;
				}
				else
				{
					position = CameraPosition.CannonBow;
				}
			}
			else if (flag.Test(App.BattleInfo.Flags.MagicCannon))
			{
				position = CameraPosition.CannonMagic;
			}
			else if (flag.Test(App.BattleInfo.Flags.FireCannon))
			{
				position = CameraPosition.CannonFire;
			}
			else
			{
				position = CameraPosition.Transition;
			}

			if (DataSet.Record.IsEnemyAttack)
			{
				DataSet.Switch[position].SetInverse(true, false);
			}

			return position;
		}
	}
}
