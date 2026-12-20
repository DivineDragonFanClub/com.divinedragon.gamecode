namespace Combat
{
	public class CombatLocationFortress : BaseCombatLocation
	{
		private int HighSide { get; set; }
		private int LowSide { get; set; }

		protected override int RoughPosCount
		{
			get
			{
				return 13;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 5;
			}
		}

		public CombatLocationFortress(CombatRecord record) : base(record)
		{
		}

		private static readonly float[] s_RoughAngleTable = new float[13] { 0f, 15f, -15f, 30f, -30f, 45f, -45f, 60f, -60f, 75f, -75f, 90f, -90f };

		protected override void SetRoughPos(int tryCount)
		{
			if ((uint)tryCount > 12)
			{
				IsCalculated = false;
				return;
			}

			float height0 = FXZEx.SampleHeight(WorldPos[0]);
			float height1 = FXZEx.SampleHeight(WorldPos[1]);
			HighSide = (height0 > height1) ? 0 : 1;
			LowSide = (height1 < height0) ? 1 : 0;
			RoughPos[HighSide] = WorldPos[HighSide];
			float baseHeight = UnityEngine.Mathf.Max(height0, height1);
			float[] values = new float[4];
			UnityEngine.Vector3 offset0 = UnityEngine.Vector3.forward;
			values[0] = FXZEx.SampleHeight(offset0 + RoughPos[HighSide]);
			UnityEngine.Vector3 offset1 = UnityEngine.Vector3.right;
			values[1] = FXZEx.SampleHeight(offset1 + RoughPos[HighSide]);
			UnityEngine.Vector3 offset2 = UnityEngine.Vector3.left;
			values[2] = FXZEx.SampleHeight(offset2 + RoughPos[HighSide]);
			UnityEngine.Vector3 offset3 = UnityEngine.Vector3.back;
			values[3] = FXZEx.SampleHeight(offset3 + RoughPos[HighSide]);
			float maxHeight = UnityEngine.Mathf.Max(values);
			if (baseHeight + 0.35f <= maxHeight)
			{
				UnityEngine.Vector3 dir = UnityEngine.Vector3.zero;
				if (values[0] == maxHeight)
				{
					dir = UnityEngine.Vector3.forward;
				}

				if (values[1] == maxHeight)
				{
					dir = UnityEngine.Vector3.right;
				}

				if (values[2] == maxHeight)
				{
					dir = UnityEngine.Vector3.left;
				}

				if (values[3] == maxHeight)
				{
					dir = UnityEngine.Vector3.back;
				}

				float prev;
				float cur = baseHeight;
				do
				{
					RoughPos[HighSide] = dir + RoughPos[HighSide];
					float h = FXZEx.SampleHeight(RoughPos[HighSide]);
					prev = cur + 0.35f;
					cur = h;
				}
				while (!(cur <= prev));
			}

			float angle = 0f;
			switch (tryCount)
			{
				case 0:
					angle = 0f;
					break;
				case 1:
					angle = 15f;
					break;
				case 2:
					angle = -15f;
					break;
				case 3:
					angle = 30f;
					break;
				case 4:
					angle = -30f;
					break;
				case 5:
					angle = 45f;
					break;
				case 6:
					angle = -45f;
					break;
				case 7:
					angle = 60f;
					break;
				case 8:
					angle = -60f;
					break;
				case 9:
					angle = 75f;
					break;
				case 10:
					angle = -75f;
					break;
				case 11:
					angle = 90f;
					break;
				case 12:
					angle = -90f;
					break;
			}

			FXZ scaled = (WorldPos[LowSide] - RoughPos[HighSide]).normalized * 5f * 2f;
			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, angle, 0f);
			RoughPos[LowSide] = rotation * (UnityEngine.Vector3)scaled + WorldPos[HighSide];
		}

		protected override void SetBattlePatern(int pattern)
		{
			(int, int) sides = (0, 0);
			switch (pattern)
			{
				case 0:
					break;
				case 1:
					sides = (1, 1);
					break;
				case 2:
					sides = (-1, -1);
					break;
				case 3:
					sides = (1, -1);
					break;
				case 4:
					sides = (-1, 1);
					break;
				default:
					base.IsCalculated = false;
					return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			UnityEngine.Vector3 dir = rotation * (UnityEngine.Vector3)(base.RoughPos[0] - base.RoughPos[1]);
			dir.y = 0f;
			dir = UnityEngine.Vector3.Normalize(dir);
			UnityEngine.Vector3 offset = dir * sides.Item1 + dir * sides.Item1;
			base.OutPos[0] = (offset + base.RoughPos[0]).ToXHZ();
			offset = dir * sides.Item2 + dir * sides.Item2;
			base.OutPos[1] = (offset + base.RoughPos[1]).ToXHZ();
			FXZ forward = base.OutPos[LowSide] - base.OutPos[HighSide];
			forward = forward.normalized;
			int count = 6;
			do
			{
				if (!UnityEngine.Physics.CheckSphere(base.OutPos[LowSide], 0.3f, Layer.Mask.Objects | Layer.Mask.Border))
				{
					if (!(base.OutPos[HighSide].y - base.OutPos[LowSide].y > 8f))
					{
						float lowGround = base.RoughPos[HighSide].SampleHeight();
						float highY = base.OutPos[LowSide].y;
						float highGround = base.WorldPos[LowSide].SampleHeight();
						if (!(UnityEngine.Mathf.Abs(base.OutPos[HighSide].y - lowGround) > 1.5f) && !(UnityEngine.Mathf.Abs(highY - highGround) > 1.5f) && !base.IsRotateTooMuch())
						{
							if (!base.IsFlying[HighSide])
							{
								if (!base.CanFly[LowSide])
								{
									return;
								}

								float ground = base.OutPos[LowSide].SampleHeight();
								float flyHeight = base.GetHeightForFly(base.OutPos[LowSide], base.OutPos[HighSide].y + 1f - ground, false);
								base.OutPos[LowSide].y = flyHeight;
								base.SetFlying[LowSide] = true;
								return;
							}

							if (base.IsFlying[LowSide])
							{
								base.OutPos[HighSide].y += 1f;
								base.OutPos[LowSide].y = base.OutPos[HighSide].y;
								base.SetFlying[0] = true;
								base.SetFlying[1] = true;
								return;
							}

							base.OutPos[HighSide].y += 0.5f;
							base.SetFlying[HighSide] = true;
							return;
						}
					}

					break;
				}

				base.OutPos[LowSide] = (base.OutPos[LowSide] + forward).ToXHZ();
				count--;
			}
			while (count != 0);
			base.IsCalculated = false;
		}

		protected override void CalcLocation()
		{
			if (base.IsFlying[HighSide] && base.IsFlying[LowSide])
			{
				return;
			}

			FXZ dir = new FXZ(0f, 0f);
			float dist;
			if (!base.IsBigDragon[HighSide])
			{
				int mapDistance = UnityEngine.Mathf.Max(1, base.Record.MapDistance - 1);
				dir = (base.OutPos[LowSide] - base.OutPos[HighSide]).normalized;
				float wall = GetDist2Wall(HighSide, dir, mapDistance * 5, false);
				wall = GetDist2Cliff(HighSide, dir, wall, false);
				if ((float)(mapDistance * 5) <= wall)
				{
					base.IsCalculated = false;
					return;
				}

				dist = wall - base.CharaBodySize[HighSide];
			}
			else
			{
				base.OutPos[HighSide] = base.WorldPos[HighSide];
				dir = (base.OutPos[LowSide] - base.OutPos[HighSide]).normalized;
				dist = 1.5f;
			}

			base.OutPos[HighSide] = base.OutPos[HighSide] + dir * dist;
			if (!base.IsFlying[HighSide])
			{
				base.OutPos[HighSide] = base.OutPos[HighSide].ToXHZ();
			}

			base.OutPos[LowSide] = base.OutPos[LowSide] + dir * dist;
			if (!base.CanFly[LowSide])
			{
				base.OutPos[LowSide] = base.OutPos[LowSide].ToXHZ();
			}

			if (IsStandable(LowSide, false))
			{
				float limit = GetDist2CliffOrWall(LowSide, dir, 15f, false);
				if (0f < limit)
				{
					int step = 1;
					do
					{
						base.OutPos[LowSide] = base.OutPos[LowSide] + dir;
						if (!base.CanFly[LowSide])
						{
							base.OutPos[LowSide] = base.OutPos[LowSide].ToXHZ();
						}

						if (IsShootable(false))
						{
							AboidStep(LowSide, 0.2f);
							return;
						}
					}
					while ((float)step++ < limit);
				}
			}

			base.IsCalculated = false;
		}
	}
}
