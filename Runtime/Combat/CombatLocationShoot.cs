namespace Combat
{
	public class CombatLocationShoot : BaseCombatLocation
	{
		private readonly int[] RotateTable;
		protected override int RoughPosCount
		{
			get
			{
				return RotateTable.Length * 13;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 5;
			}
		}

		// Ghidra fill: Combat.CombatLocationShoot$$.ctor @ 0x7101eb3e80
		public CombatLocationShoot(CombatRecord record) : base(record)
		{
			// Blob <PrivateImplementationDetails>.80057B7E from global-metadata.dat (decomp left RotateTable unassigned)
			RotateTable = new int[7] { 0, 15, -15, 45, -45, 60, -60 };
		}

		protected override void SetRoughPos(int tryCount)
		{
			FXZ diff = WorldPos[SideDmg] - WorldPos[SideAtk];
			if (225f < diff.sqrMagnitude)
			{
				diff.Normalize();
				diff = diff * 15f;
			}

			(FXZ, int) style = GetMoveStyle(tryCount);
			if (!IsCalculated)
			{
				return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, RotateTable[style.Item2], 0f);
			UnityEngine.Vector3 rotated = rotation * (UnityEngine.Vector3)diff;
			diff = rotated;
			RoughPos[SideDmg] = WorldPos[SideDmg] + style.Item1 * 5f;
			RoughPos[SideAtk] = RoughPos[SideDmg] - diff;
			if (IsMoveOverWall())
			{
				IsCalculated = false;
			}
		}

		private (FXZ, int) GetMoveStyle(int tryCount)
		{
			if (tryCount != 0)
			{
				if (tryCount >= 0)
				{
					int limit = 4;
					int offset = -4;
					int dist = 0;
					int remain;
					do
					{
						int next = dist + 1;
						if (tryCount < limit)
						{
							(int, int) near = GetTileXY(next, tryCount);
							return (new FXZ(near.Item1, near.Item2), 0);
						}

						int step = UnityEngine.Mathf.Max(1, limit - 4);
						int rotateMax = RotateTable.Length - 1;
						int total = rotateMax * step;
						if (tryCount + offset < total)
						{
							int index = 0;
							if (step != 0)
							{
								index = (tryCount + offset) / step;
							}

							(int, int) tile = GetTileXY(dist, tryCount - index * step - limit);
							return (new FXZ(tile.Item1, tile.Item2), index);
						}

						remain = tryCount - step * rotateMax;
						offset -= 4;
						tryCount = tryCount + next * -4 - total;
						limit += 4;
						dist = next;
					}
					while (-1 < remain + offset + 4);
				}

				IsCalculated = false;
			}

			return (new FXZ(0f, 0f), 0);
		}

		protected override void SetBattlePatern(int pattern)
		{
			(int, int) sign = (0, 0);
			switch (pattern)
			{
				case 0:
					break;
				case 1:
					sign = (1, 1);
					break;
				case 2:
					sign = (-1, -1);
					break;
				case 3:
					sign = (1, -1);
					break;
				case 4:
					sign = (-1, 1);
					break;
				default:
					IsCalculated = false;
					return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			FXZ diff = RoughPos[0] - RoughPos[1];
			UnityEngine.Vector3 dir = UnityEngine.Vector3.Normalize(rotation * (UnityEngine.Vector3)diff);
			UnityEngine.Vector3 offset = dir * sign.Item1 * 1.5f;
			OutPos[0] = (offset + RoughPos[0]).ToXHZ();
			offset = dir * sign.Item2 * 1.5f;
			OutPos[1] = (offset + RoughPos[1]).ToXHZ();
			if (IsFlying[0])
			{
				SetFlyHeight(0);
				if (!IsCalculated)
				{
					return;
				}
			}

			if (IsFlying[1])
			{
				SetFlyHeight(1);
				if (!IsCalculated)
				{
					return;
				}
			}

			if (OutPos[0].y < -80f || OutPos[1].y < -80f || IsRotateTooMuch())
			{
				IsCalculated = false;
			}
		}

		private void SetFlyHeight(int side)
		{
			float enemyHeight = OutPos[Side.ToEnemy(side)].y;
			float sampled = OutPos[side].SampleHeight();
			float shootHeight = ShootFlyingHight;
			float x = OutPos[side].x;
			float z = OutPos[side].z;
			float mapHeight = 0f;
			if (App.MapHeight.Instance != null)
			{
				mapHeight = App.MapHeight.Instance.Get(x, z, App.MapHeight.Layers.Over);
			}

			float overHeight = HeightOverFlyingHight;
			float[] heights = new float[3]
			{
				sampled,
				enemyHeight + shootHeight,
				mapHeight + overHeight
			};
			System.Array.Sort(heights);
			OutPos[side].y = heights[2];
			float limit = enemyHeight + 6f;
			if (heights[2] <= limit)
			{
				if (!IsOverHeadBorder(side, false))
				{
					return;
				}
			}

			OutPos[side].y = heights[1];
			if (heights[1] <= limit)
			{
				if (!IsOverHeadBorder(side, false))
				{
					return;
				}
			}

			OutPos[side].y = heights[0];
			if (limit < heights[0] || IsOverHeadBorder(side, false))
			{
				IsCalculated = false;
			}
		}

		protected override void CalcLocation()
		{
			if (IsStandable(false) && IsShootable(false))
			{
				UnityEngine.Vector3 delta = OutPos[SideDmg] - OutPos[SideAtk];
				FXZ dir = delta;
				dir.Normalize();
				int count = 6;
				do
				{
					if (!UnityEngine.Physics.CheckSphere(OutPos[SideAtk] + UnityEngine.Vector3.up, 0.3f, Layer.Mask.Objects | Layer.Mask.Border))
					{
						count = 6;
						while (true)
						{
							if (!UnityEngine.Physics.CheckSphere(OutPos[SideDmg] + UnityEngine.Vector3.up, 0.3f, Layer.Mask.Objects | Layer.Mask.Border))
							{
								UnityEngine.Vector3 span = OutPos[SideDmg] - OutPos[SideAtk];
								FXZ spanXZ = span;
								float dist = spanXZ.magnitude;
								if (10f < dist)
								{
									float over = dist + -10f;
									float atkDist = GetDist2CliffOrWall(SideAtk, dir, over, false);
									OutPos[SideAtk] = CharacterJump.ClampToBorder(OutPos[SideAtk], OutPos[SideAtk] + dir * atkDist, Side.IsMaster(SideAtk) && IsBigDragon[SideAtk]);
									if (atkDist < over)
									{
										float dmgDist = GetDist2CliffOrWall(SideDmg, -dir, over - atkDist, false);
										OutPos[SideDmg] = CharacterJump.ClampToBorder(OutPos[SideDmg], OutPos[SideDmg] - dir * dmgDist, Side.IsMaster(SideDmg) && IsBigDragon[SideDmg]);
									}
								}

								int atkCount = DamageCount[SideAtk];
								float atkSize = CharaBodySize[SideAtk];
								int dmgCount = DamageCount[SideDmg];
								float dmgSize = CharaBodySize[SideDmg];
								float atkNeed = atkCount + 1f + atkSize;
								float dmgNeed = dmgSize + dmgCount;
								if (Record.HasCounter)
								{
									dmgNeed += 2f;
								}

								float needed = UnityEngine.Mathf.Max(0f, 6f - dist) + atkNeed + dmgNeed;
								float atkSpace = GetDist2CliffOrWall(SideAtk, -dir, needed, false);
								float dmgSpace = GetDist2CliffOrWall(SideDmg, dir, needed, false);
								if (atkSpace + dmgSpace < needed)
								{
									break;
								}

								if (dist + atkSpace < atkNeed + 6f)
								{
									float push = atkNeed + 6f - (dist + atkSpace);
									OutPos[SideDmg] = OutPos[SideDmg] + dir * push;
									dist += push;
									dmgSpace -= push;
								}

								if (dmgSpace < dmgNeed)
								{
									float back = GetDist2CliffOrWall(SideDmg, -dir, dmgNeed - dmgSpace + CharaBodySize[SideDmg], false);
									back -= CharaBodySize[SideDmg];
									if (back < 0f)
									{
										break;
									}

									OutPos[SideDmg] = OutPos[SideDmg] - dir * back;
									dist -= back;
								}

								if (dist < 6f)
								{
									OutPos[SideAtk] = OutPos[SideAtk] - dir * (6f - dist);
									atkNeed -= 6f - dist;
								}

								if (atkSpace < atkNeed)
								{
									float forward = GetDist2CliffOrWall(SideAtk, dir, atkNeed - atkSpace + CharaBodySize[SideAtk], false);
									forward -= CharaBodySize[SideAtk];
									if (forward < 0f)
									{
										break;
									}

									OutPos[SideAtk] = OutPos[SideAtk] + dir * forward;
								}

								OutPos[0] = OutPos[0].ToXHZ();
								OutPos[1] = OutPos[1].ToXHZ();
								if (IsFlying[0])
								{
									OutPos[0].y = UnityEngine.Mathf.Max(OutPos[0].y, OutPos[1].y + ShootFlyingHight);
									if (IsOverHeadBorder(0, false))
									{
										OutPos[0].y = OutPos[0].SampleHeight();
									}

									SetFlying[0] = true;
								}

								if (IsFlying[1])
								{
									OutPos[1].y = UnityEngine.Mathf.Max(OutPos[1].y, OutPos[0].y + ShootFlyingHight);
									if (IsOverHeadBorder(1, false))
									{
										OutPos[1].y = OutPos[1].SampleHeight();
									}

									SetFlying[1] = true;
								}

								if (5f < UnityEngine.Mathf.Abs(OutPos[0].y - OutPos[1].y))
								{
									break;
								}

								if (Record.GameStatusDragonize[0].IsValid())
								{
									if (!CheckCameraSpace(0, 3f, 3f, false))
									{
										break;
									}
								}
								else if (Record.GameStatusDragonize[1].IsValid())
								{
									if (!CheckCameraSpace(1, 3f, 3f, false))
									{
										break;
									}
								}

								if (CheckCameraSpace(0, -2f, 4f, false) || CheckCameraSpace(1, -2f, 4f, false) || CheckCameraSpace(0, -4f, 1f, false))
								{
									AboidStep();
									return;
								}

								break;
							}

							OutPos[SideDmg] = (OutPos[SideDmg] + dir).ToXHZ();
							count--;
							if (count == 0)
							{
								break;
							}
						}

						break;
					}

					OutPos[SideAtk] = (OutPos[SideAtk] - dir).ToXHZ();
					count--;
				}
				while (count != 0);
			}

			IsCalculated = false;
		}
	}
}
