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

		// Ghidra fill: Combat.CombatLocationFortress$$SetRoughPos @ 0x7101eb0960
		protected override void SetRoughPos(int tryCount)
		{
			if ((uint)tryCount > 12)
			{
				base.IsCalculated = false;
				return;
			}

			float height0 = base.WorldPos[0].SampleHeight();
			float height1 = base.WorldPos[1].SampleHeight();
			HighSide = height0 <= height1 ? 1 : 0;
			LowSide = height1 < height0 ? 1 : 0;
			base.RoughPos[HighSide] = base.WorldPos[HighSide];
			float baseHeight = UnityEngine.Mathf.Max(height0, height1);
			float[] values = new float[4];
			values[0] = (UnityEngine.Vector3.forward + base.RoughPos[HighSide]).SampleHeight();
			values[1] = (UnityEngine.Vector3.right + base.RoughPos[HighSide]).SampleHeight();
			values[2] = (UnityEngine.Vector3.left + base.RoughPos[HighSide]).SampleHeight();
			values[3] = (UnityEngine.Vector3.back + base.RoughPos[HighSide]).SampleHeight();
			float maxHeight = UnityEngine.Mathf.Max(values);
			if (baseHeight + 0.35f <= maxHeight)
			{
				UnityEngine.Vector3 step = UnityEngine.Vector3.zero;
				if (values[0] == maxHeight)
				{
					step = UnityEngine.Vector3.forward;
				}

				if (values[1] == maxHeight)
				{
					step = UnityEngine.Vector3.right;
				}

				if (values[2] == maxHeight)
				{
					step = UnityEngine.Vector3.left;
				}

				if (values[3] == maxHeight)
				{
					step = UnityEngine.Vector3.back;
				}

				float prevHeight;
				float height;
				do
				{
					UnityEngine.Vector3 moved = step + base.RoughPos[HighSide];
					base.RoughPos[HighSide] = moved;
					height = base.RoughPos[HighSide].SampleHeight();
					prevHeight = baseHeight;
					baseHeight = height;
				}
				while (prevHeight + 0.35f < height);
			}

			float angle = s_RoughAngleTable[tryCount];
			FXZ diff = (base.WorldPos[LowSide] - base.RoughPos[HighSide]).normalized * 5f * 2f;
			UnityEngine.Vector3 rotated = UnityEngine.Quaternion.Euler(0f, angle, 0f) * (UnityEngine.Vector3)diff;
			UnityEngine.Vector3 lowPos = rotated + base.WorldPos[HighSide];
			base.RoughPos[LowSide] = lowPos;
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
			dir = UnityEngine.Vector3.Normalize(dir);
			UnityEngine.Vector3 offset = dir * sides.Item1 + dir * sides.Item1;
			base.OutPos[0] = (offset + base.RoughPos[0]).ToXHZ();
			offset = dir * sides.Item2 + dir * sides.Item2;
			base.OutPos[1] = (offset + base.RoughPos[1]).ToXHZ();
			FXZ forward = base.OutPos[HighSide] - base.OutPos[LowSide];
			forward = forward.normalized;
			int count = 6;
			do
			{
				if (!UnityEngine.Physics.CheckSphere(base.OutPos[HighSide], 0.3f, Layer.Mask.Objects | Layer.Mask.Border))
				{
					if (base.OutPos[LowSide].y - base.OutPos[HighSide].y <= 8f)
					{
						float lowGround = base.RoughPos[LowSide].SampleHeight();
						float highY = base.OutPos[HighSide].y;
						float highGround = base.WorldPos[HighSide].SampleHeight();
						if (UnityEngine.Mathf.Abs(base.OutPos[LowSide].y - lowGround) <= 1.5f && UnityEngine.Mathf.Abs(highY - highGround) <= 1.5f && !base.IsRotateTooMuch())
						{
							if (!base.IsFlying[LowSide])
							{
								if (!base.CanFly[HighSide])
								{
									return;
								}

								float ground = base.OutPos[HighSide].SampleHeight();
								float flyHeight = base.GetHeightForFly(base.OutPos[HighSide], base.OutPos[LowSide].y + 1f - ground, false);
								base.OutPos[HighSide].y = flyHeight;
								base.SetFlying[HighSide] = true;
								return;
							}

							if (base.IsFlying[HighSide])
							{
								base.OutPos[LowSide].y += 1f;
								base.OutPos[HighSide].y = base.OutPos[LowSide].y;
								base.SetFlying[0] = true;
								base.SetFlying[1] = true;
								return;
							}

							base.OutPos[LowSide].y += 0.5f;
							base.SetFlying[LowSide] = true;
							return;
						}
					}

					break;
				}

				base.OutPos[HighSide] = (base.OutPos[HighSide] + forward).ToXHZ();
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
