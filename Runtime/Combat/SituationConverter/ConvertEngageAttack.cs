namespace Combat.SituationConverter
{
	public class ConvertEngageAttack : BaseConverter
	{
		private bool m_IsFirstEnterApproach = true;
		private bool m_BeforeSpace = true;
		private bool m_IsStartGTSP;
		public ConvertEngageAttack(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			bool isEnemyAttack = DataSet.Record.IsEnemyAttack;
			if (situation == CameraSituation.CombatBegin && m_BeforeSpace)
			{
				m_BeforeSpace = false;
				if (DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
				{
					return CameraPosition.BehindPlayerLastBoss;
				}

				if (!DataSet.Record.CombatStyle.Any(CombatStyle.PreTalk))
				{
					if (!isEnemyAttack)
					{
						return CameraPosition.FullFigurePlayer;
					}

					return CameraPosition.FullFigureEnemy;
				}

				Character[] characters = CombatWorld.Instance.Characters;
				UnityEngine.Vector3 first = characters[0].transform.position;
				characters = CombatWorld.Instance.Characters;
				UnityEngine.Vector3 second = characters[1].transform.position;
				if (UnityEngine.Mathf.Abs(first.y - second.y) >= 2.5f)
				{
					return CameraPosition.SideHigh;
				}

				return CameraPosition.SideNear;
			}

			if (situation == CameraSituation.DragonChange)
			{
				return CameraPosition.CrosscutEnemy;
			}

			if (situation == CameraSituation.LevelUp)
			{
				return CameraPosition.BustUpEngAtk;
			}

			if (situation == CameraSituation.CombatEnd)
			{
				if (DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
				{
					if (!DataSet.Record.CombatStyle.Any(CombatStyle.DieTalk))
					{
						return CameraPosition.BustUpEngAtk;
					}

					return CameraPosition.Selfie;
				}

				CharacterGameStatus gs = DataSet.Record.GameStatus[Side.ToMaster(isEnemyAttack ? 0 : 1)];
				CameraPosition dieCamera = CameraPosition.Die;
				if (gs.IsValid())
				{
					CharacterAppearance appearance = gs.Appearance;
					if (appearance != null)
					{
						dieCamera = appearance.IsBigDragon ? CameraPosition.DieBigDragon : CameraPosition.Die;
					}
				}

				FinishStyle finishStyle = DataSet.Record.FinishStyle;
				if (finishStyle == FinishStyle.PlayerKilled)
				{
					DataSet.Switch[dieCamera].SetInverse(false, DataSet.Record.IsEnemyAttack);
					return dieCamera;
				}

				if (((uint)finishStyle & 0xfffffffe) == 4)
				{
					DataSet.Switch[dieCamera].SetInverse(true, false);
					return dieCamera;
				}

				if (DataSet.Record.LastPhase.IsDead(0))
				{
					DataSet.Switch[CameraPosition.BustUpEngAtk].SetInverse(true, true);
					return CameraPosition.BustUpEngAtk;
				}

				if (!DataSet.Record.IsEnemyAttack)
				{
					return CameraPosition.BustUpEngAtk;
				}

				DataSet.Switch[CameraPosition.BustUpPlayer].SetInverse(false, true);
				return CameraPosition.BustUpPlayer;
			}

			if (DataSet.Record.CombatStyle.Any(CombatStyle.ChainAttack) && !m_IsStartGTSP)
			{
				if (situation == CameraSituation.EnterApproach && m_IsFirstEnterApproach)
				{
					Character character = CombatWorld.Instance.Characters[isEnemyAttack ? 3 : 2];
					if (character == null)
					{
						m_IsFirstEnterApproach = false;
						CheckEnemy(CameraPosition.Selfie, true, false);
						return CameraPosition.Selfie;
					}
				}
				else if (situation == CameraSituation.EnterAttack && DataSet.Record.CurrentPhase.IsLastAttack)
				{
					if (DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
					{
						return CameraPosition.FullFigureLastBoss1;
					}

					if (!DataSet.Record.IsEnemyAttack)
					{
						return CameraPosition.CrosscutEnemy;
					}

					DataSet.Switch[CameraPosition.CrosscutPlayer].SetInverse(false, true);
					return CameraPosition.CrosscutPlayer;
				}

				if (situation != CameraSituation.CombatBegin && Side.IsChain(DataSet.Record.CurrentPhase.AttackSide))
				{
					return CameraPosition.NoSpecific;
				}

				int index = Side.ToGrandew(Side.ToMaster(DataSet.Record.CurrentPhase.AttackSide));
				if (!DataSet.Record.GameStatus[index].IsValid())
				{
					if (!DataSet.Record.IsEnemyAttack)
					{
						return CameraPosition.BehindPlayer;
					}

					DataSet.Switch[CameraPosition.BehindPlayer].SetInverse(true, true);
					return CameraPosition.BehindPlayer;
				}

				m_IsStartGTSP = true;
				CheckEnemy(CameraPosition.Selfie, true, false);
				return CameraPosition.Selfie;
			}

			if ((int)situation > 0xfffff)
			{
				if (situation != CameraSituation.DeadPlayer && situation != CameraSituation.DeadBoss)
				{
					return CameraPosition.NoSpecific;
				}

				return DataSet.Switch.CurrentCamera;
			}

			if (situation != CameraSituation.EnterApproach && situation != CameraSituation.EnterAttack)
			{
				if (situation != CameraSituation.SignalStart)
				{
					return CameraPosition.NoSpecific;
				}

				CameraPosition position = NameToPosition(arg);
				if (DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
				{
					if (position != CameraPosition.Selfie)
					{
						DataSet.Switch[position].SetInverse(false, false);
						return CameraPosition.FullFigureLastBoss1;
					}

					return CameraPosition.Selfie;
				}

				if (!DataSet.Record.IsEnemyAttack)
				{
					return position;
				}

				DataSet.Switch[position].SetInverse(true, true);
				return position;
			}

			CheckEnemy(CameraPosition.Selfie, true, false);
			return CameraPosition.Selfie;
		}

		private void CheckEnemy(CameraPosition camPos, bool invSide, bool invCam)
		{
			if (DataSet.Record.IsEnemyAttack)
			{
				DataSet.Switch[camPos].SetInverse(invSide, invCam);
			}
		}
	}
}
