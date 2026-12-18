namespace Combat
{
	public class CombatLocationSolo : BaseCombatLocation
	{
		private int m_TargetSide;
		private bool m_IsBigDragon;
		private bool m_IsLastBoss;
		private bool m_IsEnemy;
		private bool m_IsReCalc;
		private (int, int) m_Center;
		private bool m_IsDLCLastBoss;
		protected override int RoughPosCount
		{
			get
			{
				return 4000;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 1;
			}
		}

		public CombatLocationSolo(CombatRecord rec) : base(rec)
		{
		}

		protected override void Setup(CharacterGameStatus[] gs)
		{
			m_TargetSide = gs[0].IsValid() ? 0 : 1;
			m_IsLastBoss = gs[m_TargetSide].Person.Pid == "PID_M026_ソンブル_竜型";
			m_IsEnemy = gs[m_TargetSide].Force.ForceType == App.Force.Type.Enemy;
			m_Center = (gs[m_TargetSide].MapX, gs[m_TargetSide].MapY);
			m_IsBigDragon = gs[m_TargetSide].Appearance.IsBigDragon;
			m_IsDLCLastBoss = gs[m_TargetSide].Person.Pid == "PID_E006_Boss";
		}

		protected override void SetRoughPos(int tryCount)
		{
			if (tryCount < RoughPosCount)
			{
				SkipCheckOverWall = RoughPosCount / 2 <= tryCount;
				int half = RoughPosCount / 2;
				int index = 0;
				if (half != 0)
				{
					index = tryCount / half;
				}

				(int, int) tile = GetTileXY(tryCount - index * half);
				if (App.SingletonClass<App.MapImage>.Instance != null)
				{
					App.MapImage mapImage = App.SingletonClass<App.MapImage>.Instance;
					int x = m_Center.Item1 + tile.Item1;
					int z = m_Center.Item2 + tile.Item2;
					if (((mapImage.Z2 - z) * (z - mapImage.Z1) | (mapImage.X2 - x) * (x - mapImage.X1)) < 0)
					{
						IsCalculated = false;
						return;
					}
				}

				FXZ offset = new FXZ((float)tile.Item1, (float)tile.Item2);
				if (!m_IsLastBoss)
				{
					if (m_IsDLCLastBoss)
					{
						UnityEngine.Vector3 pos = App.MapCursor.GetPos();
						FXZ forward = GetSoloCharacterForward(m_IsEnemy);
						if (Record != null)
						{
							pos = Record.GameStatus[m_TargetSide].WorldPos;
							forward = Record.GameStatus[m_TargetSide].Unit.Direction;
							offset += new FXZ(1f, 1f);
						}

						pos += offset * 5f;
						pos += forward * 10f;
						OutPos[m_TargetSide] = pos.ToXHZ();
					}
					else if (ClassChangeSequence.IsExist())
					{
						FXZ forward = GetSoloCharacterForward(false);
						OutPos[0] = new UnityEngine.Vector3(0f, 500f, 0f) + forward * 6f;
						OutPos[1] = new UnityEngine.Vector3(0f, 500f, 0f) - forward * 6f;
					}
					else if (Chara.UnitInfoSequence.IsExist())
					{
						OutPos[0] = (App.MapCursor.GetPos() + offset * 5f).ToXHZ();
					}
					else if (EngageSequence.IsExist())
					{
						OutPos[0] = App.MapCursor.GetPos() + offset * 5f;
					}
					else if (!App.LaterTalkSequence.IsExist())
					{
						OutPos[m_TargetSide] = (Record.GameStatus[m_TargetSide].WorldPos + offset * 5f).ToXHZ();
					}
				}
				else
				{
					OutPos[m_TargetSide] = new UnityEngine.Vector3(90f, 0f, 80f).ToXHZ();
				}

				if (!EngageSequence.IsExist() && !ClassChangeSequence.IsExist() && !App.LaterTalkSequence.IsExist())
				{
					if (IsFlying[m_TargetSide])
					{
						OutPos[m_TargetSide].y = GetHeightForFly(OutPos[m_TargetSide], StandardFlyingHight, false);
					}
				}

				RoughPos[m_TargetSide] = OutPos[m_TargetSide];
				if (!m_IsLastBoss && !ClassChangeSequence.IsExist() && !App.LaterTalkSequence.IsExist() && !m_IsDLCLastBoss)
				{
					if (OutPos[m_TargetSide].y <= -80f || IsMoveOverWall(m_TargetSide))
					{
						IsCalculated = false;
						return;
					}
				}

				IsCalculated = true;
			}
			else
			{
				IsCalculated = false;
			}
		}

		protected override void SetBattlePatern(int pattern)
		{
			if (m_IsLastBoss || ClassChangeSequence.IsExist() || m_IsDLCLastBoss)
			{
				IsCalculated = true;
				return;
			}

			if (m_IsBigDragon)
			{
				UnityEngine.Vector3 basePos = OutPos[m_TargetSide];
				float[] offsets = new float[3] { 0f, -2.5f, 2.5f };
				IsCalculated = false;
				for (int i = 0; i < offsets.Length; i++)
				{
					for (int j = 0; j < offsets.Length; j++)
					{
						OutPos[m_TargetSide] = basePos + new UnityEngine.Vector3(offsets[i], 0f, offsets[j]);
						if (IsStandable(m_TargetSide, 8f, false))
						{
							IsCalculated = true;
							return;
						}
					}
				}

				return;
			}

			float size = 1.9f;
			if (Chara.UnitInfoSequence.IsExist() || EngageSequence.IsExist())
			{
				App.GameUserData userData = App.SingletonClass<App.GameUserData>.Instance;
				string cid = null;
				if (userData != null)
				{
					App.ChapterData chapter = userData.Chapter;
					cid = chapter == null ? null : chapter.Cid;
				}

				if (cid == "CID_E005")
				{
					UnityEngine.Vector3 cursorPos = App.MapCursor.GetPos();
					if (App.Map.WorldToCell(cursorPos.x) == 13 && App.Map.WorldToCell(cursorPos.z) == 24 && !App.SingletonClass<App.GameUserData>.Instance.Status.Test(App.GameUserData.Statuses.EncountMap))
					{
						IsCalculated = true;
						return;
					}

					size = 4.2f;
				}
			}

			IsCalculated = IsStandable(m_TargetSide, size, false);
		}

		protected override void CalcLocation()
		{
			UnityEngine.Vector3 temp = default(UnityEngine.Vector3);
			if (m_IsReCalc)
			{
				return;
			}

			OutDir[m_TargetSide] = GetSoloCharacterForward(m_IsEnemy);
			if (Chara.UnitInfoSequence.IsExist())
			{
				if (!IsFlying[m_TargetSide])
				{
					App.MapObject cannon = App.Map.GetCannonObject(OutPos[m_TargetSide]);
					if (cannon != null)
					{
						OutPos[m_TargetSide] = cannon.GetLaunchPoint();
						temp = cannon.transform.forward;
						OutDir[m_TargetSide] = temp;
					}
				}
			}
			else if ((!m_IsLastBoss || Record == null) && (!m_IsDLCLastBoss || Record == null))
			{
				if (EngageSequence.IsExist())
				{
					OutPos[0] = OutPos[0] - OutDir[m_TargetSide];
					OutPos[0] = OutPos[0].ToXHZ();
				}
				else if (ClassChangeSequence.IsExist())
				{
					temp = OutPos[0] - OutPos[1];
					OutDir[0] = temp;
					OutDir[1] = OutDir[0];
				}
				else if (App.LaterTalkSequence.IsExist())
				{
					App.LaterTalkSetter setter = App.SingletonProcInst<App.LaterTalkSequence>.Instance.Setter;
					OutPos[0] = UnityEngine.Vector3.zero;
					float degree = setter.CurrentUnit.MapDegree;
					temp = UnityEngine.Quaternion.Euler(0f, degree, 0f) * UnityEngine.Vector3.forward;
					OutDir[0] = temp;
					if (setter.CurrentUnit.Marriage != null)
					{
						if (LocationParams.Instance != null)
						{
							int index = LocationParams.GetIndex(LocationParams.LocateStyle.LaterTalk, LocationParams.UnitType.Horce, LocationParams.EmblemType.Normal, LocationParams.DataType.Degree1);
							temp = UnityEngine.Quaternion.Euler(0f, LocationParams.Instance.EmblemPos[index] + degree, 0f) * UnityEngine.Vector3.forward;
							OutDir[0] = temp;
						}
					}
				}
				else
				{
					FXZ worldPos = Record.GameStatus[m_TargetSide].WorldPos;
					FXZ center = Record.Calculator.Info.GetSide(1).GetCenterPosition();
					if (worldPos != center)
					{
						OutDir[m_TargetSide] = center - worldPos;
					}
				}
			}
			else
			{
				OutDir[m_TargetSide] = Record.GameStatus[m_TargetSide].Unit.Direction;
			}

			if (!App.LaterTalkSequence.IsExist())
			{
				m_IsReCalc = true;
			}

			SetFlying[0] = true;
			SetFlying[1] = true;
		}

		protected override void LocateEmblem(int masterSide, Character master, Character emblem, LocationParams.LocateStyle locateStyle)
		{
			if (locateStyle == LocationParams.LocateStyle.LaterTalk)
			{
				if (LocationParams.Instance != null)
				{
					App.LaterTalkSetter setter = App.SingletonProcInst<App.LaterTalkSequence>.Instance.Setter;
					if (setter.CurrentUnit.Marriage != null)
					{
						int degree = setter.CurrentUnit.MapDegree;
						int rotIndex = LocationParams.GetIndex(LocationParams.LocateStyle.LaterTalk, LocationParams.UnitType.Walk, LocationParams.EmblemType.Normal, LocationParams.DataType.Degree1);
						int distIndex = LocationParams.GetIndex(LocationParams.LocateStyle.LaterTalk, LocationParams.UnitType.Walk, LocationParams.EmblemType.Normal, LocationParams.DataType.Distance);
						int faceIndex = LocationParams.GetIndex(LocationParams.LocateStyle.LaterTalk, LocationParams.UnitType.Horce, LocationParams.EmblemType.Sigurd, LocationParams.DataType.Degree1);
						float angle = (float)degree;
						emblem.transform.position = UnityEngine.Quaternion.Euler(0f, LocationParams.Instance.EmblemPos[rotIndex] + angle, 0f) * UnityEngine.Vector3.forward * LocationParams.Instance.EmblemPos[distIndex];
						emblem.transform.forward = UnityEngine.Quaternion.Euler(0f, LocationParams.Instance.EmblemPos[faceIndex] + angle, 0f) * UnityEngine.Vector3.forward;
						return;
					}

					return;
				}
			}

			base.LocateEmblem(masterSide, master, emblem, locateStyle);
		}
	}
}
