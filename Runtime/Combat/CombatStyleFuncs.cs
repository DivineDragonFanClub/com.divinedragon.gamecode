using System.Runtime.InteropServices;

namespace Combat
{
	internal static class CombatStyleFuncs
	{

		public static CombatStyle MakeStyle2nd(CombatRecord record)
		{
			CharacterGameStatus[] gameStatus = record.GameStatus;
			CharacterGameStatus gs0 = gameStatus[0];
			CharacterGameStatus gs1 = gameStatus[1];
			CombatStyle style = record.CombatStyle;
			if (!gs0.IsValid())
			{
				return style;
			}

			if (!gs1.IsValid())
			{
				return style;
			}

			if ((record.CombatStyle & (CombatStyle.Cannon | CombatStyle.JobIntro)) != 0)
			{
				return 0;
			}

			bool[] isBrawl = new bool[2]
			{
				gs0?.Appearance?.IsBrawl ?? false,
				gs1?.Appearance?.IsBrawl ?? false
			};
			bool[] isFlying = new bool[2]
			{
				gs0?.Appearance?.IsFlying ?? false,
				gs1?.Appearance?.IsFlying ?? false
			};
			int master = Side.ToMaster(record.PhaseArray.AttackRight);
			int enemy = Side.ToEnemy(master);
			if (record.ChainAttackCount < 1)
			{
				if ((record.CombatStyle & CombatStyle.EngageAttack) != 0)
				{
					if (gameStatus[master].EmblemIdentifier == "Luc" || gameStatus[master].Person.Pid.Contains("ルキナ"))
					{
						style |= CombatStyle.ChainAttack;
					}
				}
			}
			else
			{
				style |= CombatStyle.ChainAttack;
			}

			if (!isBrawl[master])
			{
				if (isBrawl[enemy] && record.PhaseArray.HasCounter)
				{
					style |= CombatStyle.Brawl;
				}
				else
				{
					CombatStyle shoot = style | CombatStyle.Shoot;
					if ((style & CombatStyle.LastBoss) == 0)
					{
						style = shoot;
						if (App.SingletonProcInst<CombatSequence>.Instance != null)
						{
							style = GetShootStyle(record) | shoot;
						}
					}
					else
					{
						if ((style & CombatStyle.Rod) != 0 && record.IsEnemyAttack)
						{
							shoot = style | CombatStyle.Crosscut | CombatStyle.Shoot;
						}

						style = shoot;
						if (record.MapDistance > 3 && record.ChainAttackCount == 0)
						{
							style = shoot | CombatStyle.Crosscut;
						}
					}
				}
			}
			else
			{
				style |= CombatStyle.Brawl;
			}

			PhaseArray phaseArray = record.PhaseArray;
			bool hasChainAtk = phaseArray != null && phaseArray[0].detail.Any(Phase.Detail.ChainAtk);
			if (!hasChainAtk && (style & (CombatStyle.DragonChange | CombatStyle.PreTalk)) == 0)
			{
				if (isFlying[master] && !isFlying[enemy] && isBrawl[master] && !gameStatus[master].Appearance.IsCorruptAnimal && !gameStatus[master].Appearance.IsBigDragon)
				{
					style |= CombatStyle.Dive;
				}
			}

			CombatStyle result = style;
			if ((style & (CombatStyle.Rod | CombatStyle.PreTalk)) == 0 && record.PassiveSkills.IsNull())
			{
				if (App.SingletonClass<App.GameUserData>.Instance?.Chapter?.Index == 0)
				{
					return style;
				}

				if (!gameStatus[master].IsDying && isBrawl[master])
				{
					float value = App.Random.Combat.GetF01();
					result = value < 0.9f ? style | CombatStyle.RunStart : style;
				}
			}

			return result;
		}

		private static CombatStyle GetShootStyle(CombatRecord record)
		{
			bool isSkyCombat = false;
			if (record.ChainAttackCount > 0)
			{
				return 0;
			}

			CombatStyle style = record.CombatStyle;
			if ((style & (CombatStyle.ChainGuard | CombatStyle.RescueDraw | CombatStyle.EngageAttack)) != 0)
			{
				return 0;
			}

			int distance = record.MapDistance;
			if (distance > 3)
			{
				return CombatStyle.Crosscut;
			}

			CharacterGameStatus[] gameStatus = record.GameStatus;
			CharacterGameStatus gs0 = gameStatus[0];
			CharacterGameStatus gs1 = gameStatus[1];
			isSkyCombat = (style & CombatStyle.Sky) != 0;
			if (distance != 1)
			{
				int x0 = gs0.BattleX;
				int y0 = gs0.BattleY;
				int x1 = gs1.BattleX;
				int y1 = gs1.BattleY;
				if (x0 == x1 || y0 == y1)
				{
					if (distance == 2)
					{
						if (IsWall((x1 + x0) / 2, (y1 + y0) / 2))
						{
							return CombatStyle.Crosscut;
						}
					}
					else
					{
						bool wallNear = IsWall((x0 + x1 * 2) / 3, (y0 + y1 * 2) / 3);
						bool wallFar = IsWall((gs1.BattleX + gs0.BattleX * 2) / 3, (gs1.BattleY + gs0.BattleY * 2) / 3);
						if (wallNear)
						{
							return CombatStyle.Crosscut;
						}

						if (wallFar)
						{
							return CombatStyle.Crosscut;
						}
					}
				}
				else if (distance < 3)
				{
					bool wallA = IsWall(x0, y1);
					bool wallB = IsWall(gs1.BattleX, gs0.BattleY);
					if (wallA && wallB)
					{
						return CombatStyle.Crosscut;
					}
				}
				else
				{
					int diffX = UnityEngine.Mathf.Abs(x0 - x1);
					bool wallA;
					bool wallB;
					if (diffX == 2)
					{
						wallA = IsWall((gs1.BattleX + gs0.BattleX) / 2, gs0.BattleY);
						wallB = IsWall((gs1.BattleX + gs0.BattleX) / 2, gs1.BattleY);
					}
					else
					{
						wallA = IsWall(gs0.BattleX, (gs1.BattleY + gs0.BattleY) / 2);
						wallB = IsWall(gs1.BattleX, (gs1.BattleY + gs0.BattleY) / 2);
					}

					if (wallA && wallB)
					{
						return CombatStyle.Crosscut;
					}

					if (wallA || wallB)
					{
						bool wallCorner;
						if (wallA ? diffX != 2 : diffX == 2)
						{
							wallCorner = IsWall(gs1.BattleX, gs0.BattleY);
						}
						else
						{
							wallCorner = IsWall(gs0.BattleX, gs1.BattleY);
						}

						if (wallCorner)
						{
							return CombatStyle.Crosscut;
						}
					}
				}
			}

			if ((record.CombatStyle & CombatStyle.DragonChange) == 0)
			{
				App.GameUserData userData = App.SingletonClass<App.GameUserData>.Instance;
				string cid = null;
				if (userData != null)
				{
					App.ChapterData chapter = userData.Chapter;
					cid = chapter == null ? null : chapter.Cid;
				}

				if (cid != "CID_E005")
				{
					if (IsFort(gs0.BattleX, gs0.BattleY))
					{
						return CombatStyle.Fortress;
					}

					if (IsFort(gs1.BattleX, gs1.BattleY))
					{
						return CombatStyle.Fortress;
					}

					CharacterGameStatus[] statuses = record.GameStatus;
					UnityEngine.Vector3 pos0 = statuses[0].WorldPos;
					UnityEngine.Vector3 pos1 = statuses[1].WorldPos;
					float height0 = App.SingletonClass<App.MapHeight>.Instance == null ? 0f : App.SingletonClass<App.MapHeight>.Instance.Get(pos0, App.MapHeight.Layers.Over);
					float height1 = App.SingletonClass<App.MapHeight>.Instance == null ? 0f : App.SingletonClass<App.MapHeight>.Instance.Get(pos1, App.MapHeight.Layers.Over);
					if (UnityEngine.Mathf.Abs(height0 - height1) > 3f && (!(height0 > height1) || !IsFlyOnly(gs0.BattleX, gs0.BattleY)) && (!(height1 > height0) || !IsFlyOnly(gs1.BattleX, gs1.BattleY)) && (record.CombatStyle & CombatStyle.Sky) == 0)
					{
						return CombatStyle.Fortress;
					}
				}
			}

			if (record.MapDistance > 1 && (record.CombatStyle & CombatStyle.Rod) == 0)
			{
				if (record.GameStatus[0].WeaponStyle == WeaponStyle.Shoot)
				{
					float value = App.Random.Combat.GetF01();
					if (value > 0.7f)
					{
						return CombatStyle.ChaseArrow;
					}
				}
			}

			return 0;
			bool IsWall(int x, int y)
			{
				App.MapImage mapImage = App.SingletonClass<App.MapImage>.Instance;
				if (mapImage == null)
				{
					return false;
				}

				if (mapImage.Terrain == null)
				{
					return false;
				}

				App.TerrainData terrain = App.StructData<App.TerrainData>.TryGet(App.SingletonClass<App.MapImage>.Instance.Terrain.Get(x, y));
				bool sky = isSkyCombat;
				bool immobile = terrain.IsImmobile();
				if (!sky)
				{
					if (!immobile)
					{
						return terrain.Prohibition != 0;
					}
				}
				else if (!immobile)
				{
					return ((int)terrain.Prohibition | 2) == 3;
				}

				return true;
			}

			bool IsFlyOnly(int x, int y)
			{
				App.MapImage mapImage = App.SingletonClass<App.MapImage>.Instance;
				if (mapImage != null && mapImage.Terrain != null)
				{
					App.TerrainData terrain = App.StructData<App.TerrainData>.TryGet(mapImage.Terrain.Get(x, y));
					return "COST_空" == terrain.CostName;
				}

				return false;
			}

			bool IsFort(int x, int y)
			{
				App.MapImage mapImage = App.SingletonClass<App.MapImage>.Instance;
				if (mapImage != null && mapImage.Terrain != null)
				{
					App.TerrainData terrain = App.StructData<App.TerrainData>.TryGet(mapImage.Terrain.Get(x, y));
					return terrain.Tid == "TID_砦";
				}

				return false;
			}
		}
	}
}
