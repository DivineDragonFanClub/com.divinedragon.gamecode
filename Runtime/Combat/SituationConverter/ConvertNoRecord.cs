namespace Combat.SituationConverter
{
	public class ConvertNoRecord : BaseConverter
	{
		public ConvertNoRecord(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (Chara.CharacterViewer.Instance != null)
			{
				return CameraPosition.UnitDetail;
			}

			if (Chara.UnitInfoSequence.IsExist())
			{
				string unitPID = App.SingletonProcInst<Chara.UnitInfoSequence>.Instance.UnitPID;
				if (unitPID == "PID_M026_ソンブル_竜型")
				{
					return CameraPosition.UnitDetailLastBoss;
				}

				if (unitPID == "PID_E006_Boss")
				{
					return CameraPosition.UnitDetailLastBoss2;
				}

				Character character = DataSet.PosData.CharaArray[0];
				if (character.GameStatus.Appearance.IsBigDragon)
				{
					return CameraPosition.UnitDetailBigDragon;
				}

				if (character.GameStatus.Appearance.IsCorruptAnimal)
				{
					return CameraPosition.UnitDetailCorruptAnimal;
				}

				return CameraPosition.UnitDetail;
			}

			EngageSequence.Mode mode = EngageSequence.GetMode();
			if (mode != EngageSequence.Mode.NotWork)
			{
				if (situation == CameraSituation.SignalStart)
				{
					return CameraPosition.Selfie;
				}

				if (situation == CameraSituation.SignalStop)
				{
					return CameraPosition.NoSpecific;
				}

				if (situation == CameraSituation.CombatBegin)
				{
					if (mode != EngageSequence.Mode.EngagePlus)
					{
						// Blob <PrivateImplementationDetails>.370472F0 from global-metadata.dat (decomp printed { BehindPlayer, BehindPlayerLong, BehindPlayerHigh, BehindPlayerLookup })
						CameraPosition[] positions = new CameraPosition[4]
						{
							CameraPosition.SideNear,
							CameraPosition.BehindPlayer,
							CameraPosition.BehindEnemy,
							CameraPosition.Selfie
						};
						return positions[App.Random.Combat.GetMinMax(0, positions.Length - 1)];
					}

					return CameraPosition.Selfie;
				}
			}

			if (ClassChangeSequence.IsExist())
			{
				return CameraPosition.CriticalPlayer1;
			}

			if (App.LaterTalkSequence.IsExist())
			{
				if (DataSet.PosData.CharaArray[2] != null)
				{
					return CameraPosition.UnitDetailMarriage;
				}

				if (DataSet.PosData.CharaArray[0].Builder.Appearance.IsRide)
				{
					return CameraPosition.UnitDetailRide;
				}

				if (DataSet.PosData.CharaArray[2] != null && DataSet.PosData.CharaArray[2].Builder.Appearance.IsRide)
				{
					return CameraPosition.UnitDetailRide;
				}

				return CameraPosition.UnitDetail;
			}

			return CameraPosition.NoSpecific;
		}
	}
}
