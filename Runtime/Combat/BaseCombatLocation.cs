using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public abstract class BaseCombatLocation
	{
		public bool IsCalculated { get; protected set; }
		public bool IsLocated { get; protected set; }
		public int TryCount { get; protected set; }
		public int Pattern { get; protected set; }
		public bool UseOpenStyle { get; protected set; }
		protected CombatRecord Record { get; }
		protected FXZ[] WorldPos { get; set; } = new FXZ[2];
		protected int[] DamageCount { get; set; } = new int[2];
		protected float[] CharaTall { get; set; } = new float[2];
		protected float[] CharaBodySize { get; set; } = new float[2];
		protected bool[] IsRiding { get; set; } = new bool[2];
		protected bool[] IsFlying { get; set; } = new bool[2];
		protected bool[] CanFly { get; set; } = new bool[2];
		protected bool[] IsBigDragon { get; set; } = new bool[2];
		protected FXZ[] RoughPos { get; set; } = new FXZ[2];
		protected Vector3[] OutPos { get; set; } = new Vector3[2];
		public FXZ[] OutDir { get; protected set; } = new FXZ[2];
		protected bool[] SetFlying { get; set; } = new bool[2];
		protected bool SkipCheckOverWall { get; set; }

		private static GameParam.Holder m_PlayerDirHolder = new GameParam.Holder("ユニット詳細_自キャラ配置方向");
		private static GameParam.Holder m_EnemyDirHolder = new GameParam.Holder("ユニット詳細_敵キャラ配置方向");
		public Vector3 this[int i]
		{
			get
			{
				if (Side.IsChain(i))
				{
					return OutPos[Side.ToMaster(i)];
				}

				return OutPos[i];
			}
		}

		protected float StandardFlyingHight
		{
			get
			{
				GameUserData instance = SingletonClass<GameUserData>.Instance;
				if (instance != null && instance.Chapter != null)
				{
					string cid = instance.Chapter.Cid;
					if (cid != null)
					{
						if (cid == "CID_M011")
						{
							return 8f;
						}

						if (cid == "CID_M014")
						{
							return 3f;
						}

						if (cid == "CID_G002")
						{
							return 0.5f;
						}

						if (cid == "CID_G005")
						{
							return 0.5f;
						}

						if (cid == "CID_E005")
						{
							return 1f;
						}
					}
				}

				return 4f;
			}
		}

		protected float ShootFlyingHight
		{
			get
			{
				return 2f;
			}
		}

		protected float HeightOverFlyingHight
		{
			get
			{
				GameUserData userData = SingletonClass<GameUserData>.Instance;
				if (userData != null && userData.Chapter != null)
				{
					string cid = userData.Chapter.Cid;
					if (cid != null)
					{
						if (cid == "CID_M018")
						{
							return 6f;
						}

						if (cid == "CID_M019")
						{
							return 2f;
						}

						if (cid == "CID_S013")
						{
							return 2f;
						}

						if (cid == "CID_E003")
						{
							return 4f;
						}

						if (cid == "CID_E006")
						{
							return 4f;
						}
					}
				}

				return 0f;
			}
		}

		protected float StartDistance
		{
			get
			{
				CombatRecord record = Record;
				if (record == null)
				{
					return 8f;
				}

				CharacterGameStatus status = record.GameStatus[record.IsEnemyAttack ? 1 : 0];
				bool isEngaging = status != null && status.IsEngaging;
				bool runStart = CombatStyleExMethods.Any(record.CombatStyle, CombatStyle.RunStart);
				if (isEngaging && runStart)
				{
					return 10f;
				}

				if (!isEngaging && !runStart)
				{
					return 6f;
				}

				return 12f;
			}
		}

		protected virtual void LocateEmblem(int masterSide, Character master, Character emblem, LocationParams.LocateStyle locateStyle)
		{
			if (emblem == null)
			{
				return;
			}

			UnityEngine.Vector3 outPos = OutPos[masterSide];
			UnityEngine.Vector3 masterDir = OutDir[masterSide];
			LocationParams.LocateEmblem(master, emblem, outPos, masterDir, locateStyle);
			if (locateStyle == LocationParams.LocateStyle.Combat && (Record == null || !Record.CombatStyle.Any((CombatStyle)0x10000800)))
			{
				if (master.Builder.IsBrawl && emblem.Builder.IsBrawl)
				{
					return;
				}
			}

			emblem.GroundLevel = emblem.transform.position.y;
		}

		protected virtual void Setup(CharacterGameStatus[] gs)
		{
		}

		protected int SideAtk
		{
			get
			{
				return Record.IsEnemyAttack ? 1 : 0;
			}
		}

		protected int SideDmg
		{
			get
			{
				return Record.IsEnemyAttack ? 0 : 1;
			}
		}

		public static BaseCombatLocation CreateLocator(CombatRecord record)
		{
			if (record == null)
			{
				return new CombatLocationSolo(record);
			}

			if (record.CombatStyle.Any(CombatStyle.LastBoss))
			{
				GameUserData userData = SingletonClass<GameUserData>.Instance;
				if (userData != null && userData.Chapter != null && userData.Chapter.Cid == "CID_E006")
				{
					return new CombatLocationLastBoss(record);
				}
			}

			if (record.CombatStyle.Any(CombatStyle.Cannon))
			{
				return new CombatLocationCannon(record);
			}

			if (record.CombatStyle.Any(CombatStyle.JobIntro))
			{
				return new CombatLocationJobIntro(record);
			}

			if (!record.GameStatus[0].IsValid())
			{
				return new CombatLocationSolo(record);
			}

			if (!record.GameStatus[1].IsValid())
			{
				return new CombatLocationSolo(record);
			}

			if (CombatViewer.Instance != null)
			{
				return new CombatLocationViewer(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Training))
			{
				return new CombatLocationTraning(record);
			}

			if (record.CombatStyle.Any((CombatStyle)0xc0000))
			{
				return new CombatLocationChainAttack(record);
			}

			if (record.CombatStyle.Any(CombatStyle.EngageAttack))
			{
				return new CombatLocationEngageAttack(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Crosscut))
			{
				return new CombatLocationCrosscut(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Fortress))
			{
				return new CombatLocationFortress(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Rod))
			{
				return new CombatLocationRod(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Sky))
			{
				return new CombatLocationSky(record);
			}

			if (record.CombatStyle.Any(CombatStyle.Shoot))
			{
				return new CombatLocationShoot(record);
			}

			return new CombatLocationBrawl(record);
		}

		public void Calculate([Optional] CharacterGameStatus[] gs)
		{
			Vector3 diff = default(Vector3);
			if (gs != null || (Record != null && (gs = Record.GameStatus) != null))
			{
				BaseSetup(gs);
				Setup(gs);
			}

			TryCount = 0;
			while (TryCount < RoughPosCount)
			{
				IsCalculated = true;
				SetRoughPos(TryCount);
				if (IsCalculated)
				{
					Pattern = 0;
					while (Pattern < PatternCount)
					{
						IsCalculated = true;
						SetBattlePatern(Pattern);
						if (IsCalculated)
						{
							CalcLocation();
							if (IsOutOfMap())
							{
								IsCalculated = false;
							}
							else if (IsCalculated)
							{
								if (!(this is CombatLocationSolo))
								{
									diff = OutPos[1] - OutPos[0];
									OutDir[0] = diff;
									diff = OutPos[0] - OutPos[1];
									OutDir[1] = diff;
								}

								break;
							}
						}

						Pattern++;
					}

					if (IsCalculated)
					{
						return;
					}
				}

				TryCount++;
			}

			UseOpenStyle = true;
			Pattern = -1;
			if (!(this is CombatLocationSolo))
			{
				IsCalculated = LocateToOpenSpace(false);
				diff = OutPos[1] - OutPos[0];
				OutDir[0] = diff;
				diff = OutPos[0] - OutPos[1];
				OutDir[1] = diff;
				_ = UnityEngine.Application.isPlaying;
			}
			else
			{
				Vector3[] outPos = OutPos;
				Vector3 pos = MapCursor.GetPos().ToXHZ();
				outPos[1] = pos;
				outPos[0] = pos;
				OutDir[0] = GetSoloCharacterForward(false);
				OutDir[1] = GetSoloCharacterForward(true);
			}
		}

		public void Locate(Character[] charaArray, LocationParams.LocateStyle locateStyle)
		{
			for (int i = 0; i < 14; i++)
			{
				Character chara = charaArray[i];
				if (chara == null)
				{
					continue;
				}

				if (Side.IsChain(i))
				{
					bool isChainGrd = Side.IsChainGrd(i);
					if (locateStyle == LocationParams.LocateStyle.EngageAtk && isChainGrd)
					{
						int master = Side.ToMaster(i);
						LocateEmblem(master, charaArray[master], chara, LocationParams.LocateStyle.EngageAtk);
					}
					else
					{
						chara.transform.position = Vector3.one * -100f;
					}
				}
				else if (Side.IsPairedGrandew(i))
				{
					int master = Side.ToMaster(i);
					LocateEmblem(master, charaArray[master], chara, locateStyle);
				}
				else
				{
					CharacterGameStatus gs = chara.GameStatus;
					if (gs.IsValid() && gs.IsDead && !isStandingDie())
					{
						Vector4 wide = FXZEx.ToWideABCD(OutPos[i]);
						OutPos[i].y = wide.w;
						Quaternion rotation = Quaternion.LookRotation(OutDir[i], wide);
						chara.transform.SetPositionAndRotation(OutPos[i], rotation);
					}
					else
					{
						Kaneko.SetPositionAndForward(chara.transform, OutPos[i], OutDir[i]);
					}

					chara.Move.Stabilize();
					if (SetFlying[Side.ToMaster(i)])
					{
						chara.GroundLevel = OutPos[i].y;
					}
				}
			}

			IsLocated = true;
			bool isStandingDie()
			{
				CombatWorld world = CombatWorld.Instance;
				if (!(world == null) && world.Record != null)
				{
					return world.Record.CombatStyle.Any(CombatStyle.StandingDie);
				}

				return false;
			}
		}

		protected abstract int RoughPosCount { get; }

		protected BaseCombatLocation(CombatRecord record)
		{
			Record = record;
		}

		private void BaseSetup(CharacterGameStatus[] gs)
		{
			bool clearFly = false;
			for (int i = 0; i < 2; i++)
			{
				if (!CharacterGameStatusEx.IsValid(gs[i]))
				{
					continue;
				}

				WorldPos[i] = gs[i].WorldPos;
				DamageCount[i] = 0;
				CharaTall[i] = gs[i].Appearance.GetTall();
				CharaBodySize[i] = gs[i].Appearance.GetBodySize();
				IsRiding[i] = gs[i].Appearance.IsRide;
				IsFlying[i] = gs[i].Unit.Job.IsFly();
				CanFly[i] = IsFlying[i] || gs[i].Unit.CheckStatus(Unit.Status.Engaging);
				IsBigDragon[i] = gs[i].Appearance.IsBigDragon || gs[i].Appearance.IsWyrm;
				if (!IsFlying[i])
				{
					if (gs[i].Unit.CheckStatus(Unit.Status.Engaging))
					{
						if (gs[i].Unit.ActualGodUnit.Gid == "GID_カミラ" || gs[i].Unit.ActualGodUnit.Gid == "GID_相手カミラ")
						{
							IsFlying[i] = true;
						}
					}
				}

				if (IsBigDragon[i])
				{
					UnitItem weapon = gs[i].Weapon;
					if ((object)weapon != null && weapon.GetData().Flag.Test(ItemData.Flags.Dragon))
					{
						CanFly[i] = false;
						IsFlying[i] = false;
					}
				}

				if (Record != null)
				{
					if (Record.LastPhase.IsDead(i))
					{
						if (gs[i].Unit.CheckStatus(Unit.Status.Engaging))
						{
							Unit unit = gs[i].Unit;
							if (unit.CheckStatus(Unit.Status.IgnoreImmortal) || (unit.ExtraHpStockCount + unit.HpStockCount == 0 && !unit.MaskSkill.Test(SkillData.ImmortalSkill)))
							{
								if (!unit.MaskSkill.Test("SID_立往生") && UnitUtil.GetDieType(unit) > UnitUtil.DieType.Exist)
								{
									clearFly = true;
								}
							}
						}
					}
				}

				if (CombatViewer.Instance != null)
				{
					IsFlying[i] = gs[i].Appearance.IsFlying;
				}
			}

			if (clearFly)
			{
				CanFly[1] = false;
				IsFlying[1] = false;
				CanFly[0] = false;
				IsFlying[0] = false;
			}

			if (Record != null)
			{
				foreach (Phase phase in Record.PhaseArray)
				{
					if (Side.IsMaster(phase.DamageSide))
					{
						DamageCount[phase.DamageSide]++;
					}
				}
			}
		}

		protected abstract void SetRoughPos(int tryCount);
		protected abstract int PatternCount { get; }

		protected abstract void SetBattlePatern(int pattern);
		protected abstract void CalcLocation();
		protected (int, int) GetTileXY(int dist, int tile)
		{
			int x = 0;
			int y = 0;
			if (dist != 0)
			{
				int num = tile < 0 ? tile + 3 : tile;
				var dir = new (int, int)[]
				{
					(0, 1),
					(1, 0),
					(0, -1),
					(-1, 0)
				};
				var diag = new (int, int)[]
				{
					(-1, -1),
					(-1, 1),
					(1, 1),
					(1, -1)
				};
				int index = tile % 4;
				x = dir[index].Item1 * dist + (num >> 2) * diag[index].Item1;
				y = dir[index].Item2 * dist + (num >> 2) * diag[index].Item2;
			}

			return (x, y);
		}

		protected (int, int) GetTileXY(int id)
		{
			int dist;
			int offset;
			if (id < 1)
			{
				dist = 0;
				offset = -1;
			}
			else
			{
				dist = 0;
				int size = 4;
				int stride = 2;
				int start = 0;
				int prev;
				do
				{
					prev = start;
					if (dist == 99)
					{
						return (0, 0);
					}

					start = size + stride * dist;
					dist++;
					size += 4;
					stride += 2;
				}
				while (start < id);
				offset = ~prev;
			}

			return GetTileXY(dist, offset + id);
		}

		protected bool IsMoveOverWall()
		{
			MapImage mapImage = SingletonClass<MapImage>.Instance;
			if (mapImage == null || mapImage.Terrain == null)
			{
				return false;
			}

			if (IsMoveOverWall(0))
			{
				return true;
			}

			return IsMoveOverWall(1);
		}

		protected bool IsMoveOverWall(int side)
		{
			if (SkipCheckOverWall)
			{
				return false;
			}

			var(x, z) = GetTileXY(side);
			var(gX, gZ) = GetTileXY(side, 1);
			bool canFly = CanFly[side];
			if (x == gX)
			{
				if (z < gZ)
				{
					for (int i = z + 1; i != gZ; i++)
					{
						if (IsWall(x, i, true, canFly))
						{
							return true;
						}
					}
				}
				else
				{
					for (int i = z - 1; gZ < i; i--)
					{
						if (IsWall(x, i, true, canFly))
						{
							return true;
						}
					}
				}
			}
			else if (z == gZ)
			{
				if (x < gX)
				{
					for (int i = x + 1; i != gX; i++)
					{
						if (IsWall(i, z, true, canFly))
						{
							return true;
						}
					}
				}
				else
				{
					for (int i = x - 1; gX < i; i--)
					{
						if (IsWall(i, z, true, canFly))
						{
							return true;
						}
					}
				}
			}
			else
			{
				int dirX = x < gX ? 1 : -1;
				if (!IsWall(x + dirX, z, true, canFly) && !IsOverWall(x + dirX, z, gX, gZ, canFly))
				{
					return false;
				}

				int dirZ = z < gZ ? 1 : -1;
				if (IsWall(x, z + dirZ, true, canFly) || IsOverWall(x, z + dirZ, gX, gZ, canFly))
				{
					return true;
				}
			}

			return false;
		}

		private bool IsOverWall(int sX, int sZ, int gX, int gZ, bool isFly)
		{
			if (sX == gX)
			{
				if (sZ < gZ)
				{
					while (++sZ != gZ)
					{
						if (IsWall(sX, sZ, true, isFly))
						{
							return true;
						}
					}
				}
				else
				{
					while (--sZ > gZ)
					{
						if (IsWall(sX, sZ, true, isFly))
						{
							return true;
						}
					}
				}
			}
			else if (sZ == gZ)
			{
				if (sX < gX)
				{
					while (++sX != gX)
					{
						if (IsWall(sX, sZ, true, isFly))
						{
							return true;
						}
					}
				}
				else
				{
					while (--sX > gX)
					{
						if (IsWall(sX, sZ, true, isFly))
						{
							return true;
						}
					}
				}
			}
			else
			{
				int dirX = -1;
				if (sX < gX)
				{
					dirX = 1;
				}

				if (!IsWall(sX + dirX, sZ, true, isFly))
				{
					if (!IsOverWall(sX + dirX, sZ, gX, gZ, isFly))
					{
						return false;
					}
				}

				int dirZ = -1;
				if (sZ < gZ)
				{
					dirZ = 1;
				}

				if (IsWall(sX, sZ + dirZ, true, isFly) || IsOverWall(sX, sZ + dirZ, gX, gZ, isFly))
				{
					return true;
				}
			}

			return false;
		}

		private bool IsWall(int side, bool isBrawl)
		{
			return IsWall(App.Map.WorldToCell(OutPos[side].x), App.Map.WorldToCell(OutPos[side].z), isBrawl, CanFly[side]);
		}

		private bool IsWall(int x, int z, bool isBrawl, bool isFly)
		{
			if (SingletonClass<MapImage>.Instance != null)
			{
				MapImage mapImage = SingletonClass<MapImage>.Instance;
				if (((mapImage.Z2 - z) * (z - mapImage.Z1) | (mapImage.X2 - x) * (x - mapImage.X1)) >= 0)
				{
					App.TerrainData terrain = StructData<App.TerrainData>.TryGet(SingletonClass<MapImage>.Instance.Terrain.Get(x, z));
					if (!terrain.IsImmobile() && terrain.Prohibition != App.TerrainData.Prohibitions.All && (isFly || !isBrawl || terrain.Prohibition != App.TerrainData.Prohibitions.Near))
					{
						return terrain.Prohibition == App.TerrainData.Prohibitions.Ground && !isFly;
					}
				}
			}

			return true;
		}

		protected bool IsOverBorder(bool isDebug = false)
		{
			RaycastHit hit;
			Vector3 from = Vector3.up * CharaTall[0] + OutPos[0];
			Vector3 to = Vector3.up * CharaTall[1] + OutPos[1];
			Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
			FXZ diff = from - to;
			Vector3 side = rotation * diff.normalized;
			if (Physics.Linecast(from, to, out hit, Layer.Mask.Border))
			{
				return true;
			}

			if (Physics.Linecast(to, from, out hit, Layer.Mask.Border))
			{
				return true;
			}

			Vector3 offset = side * 0.5f;
			if (Physics.Linecast(from + offset, to + offset, out hit, Layer.Mask.Border))
			{
				return true;
			}

			if (Physics.Linecast(to + offset, from + offset, out hit, Layer.Mask.Border))
			{
				return true;
			}

			if (Physics.Linecast(from - offset, to - offset, out hit, Layer.Mask.Border))
			{
				return true;
			}

			return Physics.Linecast(to - offset, from - offset, out hit, Layer.Mask.Border);
		}

		protected bool IsOverHeadBorder(bool isDebug = false)
		{
			RaycastHit hit = default;
			CombatRecord record = Record;
			if (record == null)
			{
				return false;
			}

			bool brawl = record.CombatStyle.Any(CombatStyle.Brawl);
			Vector3 p0 = Vector3.up * (CharaTall[0] + 1f) + OutPos[0];
			Vector3 p1 = Vector3.up * (CharaTall[1] + 1f) + OutPos[1];
			FXZ half = (p1 - p0).normalized * 0.5f;
			Vector3 a = p0 + half;
			Vector3 b = p1 - half;
			if (brawl)
			{
				Vector3 rot = Quaternion.Euler(0f, 90f, 0f) * half;
				if (Physics.Linecast(a + rot, b + rot, out hit, Layer.Mask.Border))
				{
					return true;
				}

				if (Physics.Linecast(b + rot, a + rot, out hit, Layer.Mask.Border))
				{
					return true;
				}

				if (Physics.Linecast(a - rot, b - rot, out hit, Layer.Mask.Border))
				{
					return true;
				}

				if (Physics.Linecast(b - rot, a - rot, out hit, Layer.Mask.Border))
				{
					return true;
				}

				return false;
			}

			if (IsOverHeadBorder(0, false))
			{
				return true;
			}

			if (IsOverHeadBorder(1, false))
			{
				return true;
			}

			return false;
		}

		protected bool IsOverHeadBorder(int side, bool isDebug = false)
		{
			UnityEngine.Vector3 center = UnityEngine.Vector3.up * (CharaTall[side] + 1f) + OutPos[side];
			return UnityEngine.Physics.CheckBox(center, new UnityEngine.Vector3(0.5f, 0.1f, 0.5f), UnityEngine.Quaternion.identity, Layer.Mask.Border);
		}

		protected bool IsRotateTooMuch()
		{
			float rotateAngle = GameParam.GetFloat("ｺﾝﾊﾞｯﾄ開始時ｶﾒﾗ回転角度");
			bool result = false;
			if (rotateAngle + 30f < 180f)
			{
				UnityEngine.Camera camera = MapCamera.GetCamera();
				if (camera == null)
				{
					result = false;
				}
				else
				{
					UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
					FXZ direction = rotation * (OutPos[0] - OutPos[1]);
					FXZ forward = camera.transform.forward;
					float angle = UnityEngine.Vector3.Angle(direction, forward);
					result = rotateAngle + 30f <= angle;
				}
			}

			return result;
		}

		protected bool IsStandable(bool isDebug = false)
		{
			if (!IsBigDragon[0])
			{
				if (!IsStandable(0, 1.9f, isDebug))
				{
					return false;
				}
			}
			else
			{
				if (!IsStandable(0, 5f, isDebug))
				{
					return false;
				}
			}

			float size;
			if (!IsBigDragon[1])
			{
				size = 1.9f;
			}
			else
			{
				size = 5f;
			}

			return IsStandable(1, size, isDebug);
		}

		protected bool IsStandable(int side, bool isDebug = false)
		{
			if (side < 2)
			{
				if (IsBigDragon[side])
				{
					return IsStandable(side, 5f, isDebug);
				}
			}

			return IsStandable(side, 1.9f, isDebug);
		}

		protected bool IsStandable(int side, float size, bool isDebug = false)
		{
			bool isBrawl = this is CombatLocationBrawl || this is CombatLocationChainAttack;
			if (SingletonClass<MapImage>.Instance != null && IsWall(side, isBrawl))
			{
				return false;
			}

			UnityEngine.Vector3 center = OutPos[side] + UnityEngine.Vector3.up * CharaTall[side];
			UnityEngine.Quaternion orientation = UnityEngine.Quaternion.identity;
			UnityEngine.Vector3 halfExtents = new UnityEngine.Vector3(size * 0.5f, 0.1f, size * 0.5f);
			return !UnityEngine.Physics.CheckBox(center, halfExtents, orientation, Layer.Mask.Border | Layer.Mask.Objects);
		}

		protected bool IsOutOfMap()
		{
			if (SingletonClass<MapImage>.Instance == null)
			{
				return false;
			}

			int startTileX = App.Map.WorldToCell(OutPos[0].x);
			int startTileZ = App.Map.WorldToCell(OutPos[0].z);
			int endTileX = App.Map.WorldToCell(OutPos[1].x);
			int endTileZ = App.Map.WorldToCell(OutPos[1].z);
			MapImage mapImage = SingletonClass<MapImage>.Instance;
			if (((mapImage.Z2 - startTileZ) * (startTileZ - mapImage.Z1) | (mapImage.X2 - startTileX) * (startTileX - mapImage.X1)) >= 0)
			{
				return false;
			}

			mapImage = SingletonClass<MapImage>.Instance;
			return ((mapImage.Z2 - endTileZ) * (endTileZ - mapImage.Z1) | (mapImage.X2 - endTileX) * (endTileX - mapImage.X1)) < 0;
		}

		protected void AboidStep()
		{
			AboidStep(0, 0.2f);
			AboidStep(1, 0.2f);
		}

		protected void AboidStep(int side, float dist = 0.2f)
		{
			if (CanFly[side])
			{
				return;
			}

			FXZ xz = ((FXZ)(OutPos[Side.ToEnemy(side)] - OutPos[side])).normalized * dist;
			float height1 = FXZEx.SampleHeight(OutPos[side] + xz);
			float height2 = FXZEx.SampleHeight(OutPos[side] - xz);
			float limit = (dist + dist) * 1.75f / 5f;
			if (limit < Mathf.Abs(height1 - height2))
			{
				OutPos[side] += xz;
			}

			Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
			Vector3 offset = rotation * (Vector3)xz;
			float height3 = FXZEx.SampleHeight(OutPos[side] + offset);
			float height4 = FXZEx.SampleHeight(OutPos[side] - offset);
			if (limit < height3 - height4)
			{
				OutPos[side] += offset;
			}

			if (limit < height4 - height3)
			{
				OutPos[side] -= offset;
			}
		}

		protected float GetHeightForFly(FXZ pos, float fly, bool isDebug = false)
		{
			UnityEngine.Vector3 offset = UnityEngine.Vector3.zero;
			float mapHeight = App.Map.GetHeight(pos);
			float groundHeight = pos.SampleHeight();
			float height;
			if (0f <= fly)
			{
				do
				{
					float overFlying = HeightOverFlyingHight;
					float flyHeight = UnityEngine.Mathf.Max(0f, fly);
					height = UnityEngine.Mathf.Max(mapHeight + overFlying, groundHeight + flyHeight);
					offset = (height + 3f) * UnityEngine.Vector3.up;
					UnityEngine.Vector3 center = offset + pos;
					if (!UnityEngine.Physics.CheckBox(center, new UnityEngine.Vector3(0.95f, 0.1f, 0.95f), UnityEngine.Quaternion.identity, Layer.Mask.Border))
					{
						return height;
					}

					fly -= 1f;
				}
				while (0f <= fly);
			}
			else
			{
				height = 0f;
			}

			return height;
		}

		protected float GetDist2CliffOrWall(int side, FXZ dir, float checkDist, bool isDebug = false)
		{
			float dist = GetDist2Wall(side, dir, checkDist, false);
			if (CanFly[side])
			{
				return dist;
			}

			return GetDist2Cliff(side, dir, dist, false);
		}

		protected float GetDist2Cliff(int side, FXZ dir, float checkDist, bool isDebug = false)
		{
			UnityEngine.Vector3 vector = UnityEngine.Quaternion.Euler(0f, 90f, 0f) * (UnityEngine.Vector3)dir;
			vector = vector.normalized;
			float num = CheckImpl(vector * 0.2f);
			float num2 = CheckImpl(vector * -0.2f);
			return UnityEngine.Mathf.Min(num, num2);
			float CheckImpl(UnityEngine.Vector3 norm)
			{
				UnityEngine.Vector3 pos = OutPos[side];
				UnityEngine.Vector3 start = pos + norm;
				float prevY = FXZEx.ToXHZ(start).y;
				UnityEngine.Vector3 sweep = start + norm;
				float dist = 0f;
				while (dist < checkDist)
				{
					UnityEngine.Vector3 point = sweep + dir * (dist + 0.1f);
					UnityEngine.Vector3 cur = FXZEx.ToXHZ(point);
					float dy = prevY - cur.y;
					prevY = cur.y;
					if (UnityEngine.Mathf.Abs(dy) > 0.6f)
					{
						return dist;
					}

					dist += 0.1f;
				}

				return checkDist;
			}
		}

		protected float GetDist2Wall(int side, FXZ dir, float checkDist, bool isDebug = false)
		{
			UnityEngine.RaycastHit hit = default(UnityEngine.RaycastHit);
			UnityEngine.Vector3 outPos = OutPos[side];
			UnityEngine.Vector3 origin = outPos + UnityEngine.Vector3.up * CharaTall[side];
			UnityEngine.Vector3 direction = dir;
			if (UnityEngine.Physics.Raycast(origin, direction, out hit, checkDist, Layer.Mask.Border))
			{
				checkDist = hit.distance;
			}

			return checkDist;
		}

		protected bool IsShootable(bool isDebug = false)
		{
			UnityEngine.RaycastHit hit1 = default(UnityEngine.RaycastHit);
			UnityEngine.RaycastHit hit2 = default(UnityEngine.RaycastHit);
			UnityEngine.Vector3 start = OutPos[0] + UnityEngine.Vector3.up * CharaTall[0];
			UnityEngine.Vector3 end = OutPos[1] + UnityEngine.Vector3.up * CharaTall[1];
			if (UnityEngine.Physics.Linecast(start, end, out hit1, Layer.Mask.Objects))
			{
				return false;
			}

			return !UnityEngine.Physics.Linecast(end, start, out hit2, Layer.Mask.Objects);
		}

		protected bool CheckCameraSpace(int side, float forwardDist, float sideDist, bool isDebug = false)
		{
			FXZ dir;
			if (this is CombatLocationSolo)
			{
				dir = OutDir[0];
			}
			else
			{
				UnityEngine.Vector3 diff = OutPos[1] - OutPos[0];
				dir = (FXZ)diff;
			}

			dir.Normalize();
			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			UnityEngine.Vector3 right = rotation * (UnityEngine.Vector3)dir;
			float scale = Side.IsEnemySide(side) ? -forwardDist : forwardDist;
			UnityEngine.Vector3 sideOffset = right * sideDist;
			UnityEngine.Vector3 offset = sideOffset + dir * scale;
			UnityEngine.Vector3 position = OutPos[side] + offset * 0.5f + UnityEngine.Vector3.up * 2.4f;
			return !UnityEngine.Physics.CheckSphere(position, 2.2f, Layer.Mask.Camera);
		}

		protected bool LocateForSolo(int side, int tryCount)
		{
			(int, int) tile = GetTileXY(tryCount);
			CharacterGameStatus gameStatus = Record.GameStatus[side];
			(int, int) mapPos = (gameStatus.MapX, gameStatus.MapY);
			int tileX = tile.Item1;
			int tileZ = tile.Item2;
			if (SingletonClass<MapImage>.Instance != null)
			{
				MapImage mapImage = SingletonClass<MapImage>.Instance;
				int cellX = mapPos.Item1 + tileX;
				int cellZ = mapPos.Item2 + tileZ;
				if (((mapImage.Z2 - cellZ) * (cellZ - mapImage.Z1) | (mapImage.X2 - cellX) * (cellX - mapImage.X1)) < 0)
				{
					return false;
				}
			}

			FXZ offset = new FXZ(tileX, tileZ);
			RoughPos[side] = gameStatus.WorldPos + offset * 5f;
			OutPos[side] = RoughPos[side].ToXHZ();
			if (IsFlying[side])
			{
				if (!IsFlying[Side.ToEnemy(side)])
				{
					float baseHeight = OutPos[side].y;
					float groundHeight = 0f;
					if (SingletonClass<MapHeight>.Instance != null)
					{
						groundHeight = SingletonClass<MapHeight>.Instance.Get(OutPos[side], MapHeight.Layers.Over);
					}

					OutPos[side].y = Mathf.Max(baseHeight + 2f, groundHeight + HeightOverFlyingHight);
				}
				else
				{
					OutPos[side].y = GetHeightForFly(OutPos[side], StandardFlyingHight, false);
				}

				SetFlying[side] = true;
			}

			if (OutPos[side].y < -80f)
			{
				return false;
			}

			if (IsMoveOverWall(side))
			{
				return false;
			}

			if (IsFlying[side] && IsOverHeadBorder(side, false))
			{
				return false;
			}

			float standSize = side < 2 && IsBigDragon[side] ? 5f : 1.9f;
			if (IsStandable(side, standSize, false))
			{
				return true;
			}

			if (!IsBigDragon[side])
			{
				return false;
			}

			float baseX = OutPos[side].x;
			float baseZ = OutPos[side].z;
			float baseY = OutPos[side].y;
			if (side < 2)
			{
				for (int i = 1; i < 9; i++)
				{
					int index = i;
					if (4 < i)
					{
						index = i + 4;
					}

					(int, int) offsetTile = GetTileXY(index);
					OutPos[side].x = baseX + (float)offsetTile.Item1 * 2.3f;
					OutPos[side].y = baseY;
					OutPos[side].z = baseZ + (float)offsetTile.Item2 * 2.3f;
					if (IsStandable(side, IsBigDragon[side] ? 5f : 1.9f, false))
					{
						return true;
					}
				}
			}
			else
			{
				for (int i = 1; i < 9; i++)
				{
					int index = i;
					if (4 < i)
					{
						index = i + 4;
					}

					(int, int) offsetTile = GetTileXY(index);
					OutPos[side].x = baseX + (float)offsetTile.Item1 * 2.3f;
					OutPos[side].y = baseY;
					OutPos[side].z = baseZ + (float)offsetTile.Item2 * 2.3f;
					if (IsStandable(side, 1.9f, false))
					{
						return true;
					}
				}
			}

			return false;
		}

		protected bool LocateToOpenSpace(bool isDebug = false)
		{
			float edgeLong = 14f;
			float edgeShort = 4f;
			float edge2Atk = 2f;
			float edge2Dmg = 4f;
			SetFlying[0] = false;
			SetFlying[1] = false;
			TryCount = 0;
			// Blob <PrivateImplementationDetails>.B2929CEA from global-metadata.dat (decomp printed { 0, 1, ..., 12 })
			if (CheckOpenSpace(new int[13] { 0, 15, -15, 30, -30, 45, -45, 60, -60, 75, -75, 90, -90 }, 0, 4))
			{
				return true;
			}

			// Blob <PrivateImplementationDetails>.69BFB77A from global-metadata.dat (decomp printed { 0, 1, 2, 3 })
			if (CheckOpenSpace(new int[4] { 105, -105, 120, -120 }, 0, 4))
			{
				return true;
			}

			// Blob <PrivateImplementationDetails>.B2929CEA from global-metadata.dat (decomp printed { 0, 1, ..., 12 })
			if (CheckOpenSpace(new int[13] { 0, 15, -15, 30, -30, 45, -45, 60, -60, 75, -75, 90, -90 }, 5, 10))
			{
				return true;
			}

			// Blob <PrivateImplementationDetails>.69BFB77A from global-metadata.dat (decomp printed { 0, 1, 2, 3 })
			if (CheckOpenSpace(new int[4] { 105, -105, 120, -120 }, 5, 10))
			{
				return true;
			}

			if (CheckOpenSpace(new int[1], 11, 40))
			{
				return true;
			}

			FXZ dir = (WorldPos[SideDmg] - WorldPos[SideAtk]).normalized;
			OutPos[SideDmg] = (WorldPos[SideDmg] + dir * 2f).ToXHZ();
			OutPos[SideAtk] = (WorldPos[SideDmg] - dir * 2f).ToXHZ();
			SetFlying[SideDmg] = OutPos[SideDmg].y <= -100f;
			SetFlying[SideAtk] = OutPos[SideAtk].y <= -100f;
			if (SetFlying[SideDmg])
			{
				UnityEngine.Vector3 dmgPos = OutPos[SideDmg];
				OutPos[SideDmg].y = SingletonClass<MapHeight>.Instance != null ? SingletonClass<MapHeight>.Instance.Get(dmgPos.x, dmgPos.z, MapHeight.Layers.Over) : 0f;
			}

			if (!SetFlying[SideAtk])
			{
				return false;
			}

			UnityEngine.Vector3 atkPos = OutPos[SideAtk];
			OutPos[SideAtk].y = SingletonClass<MapHeight>.Instance != null ? SingletonClass<MapHeight>.Instance.Get(atkPos.x, atkPos.z, MapHeight.Layers.Over) : 0f;
			return false;
			bool CheckOpenSpace(int[] degreeType, int startDist, int endDist)
			{
				for (int dist = startDist; dist <= endDist; dist++)
				{
					foreach (int degree in degreeType)
					{
						int count = System.Math.Max(dist * 4, 1);
						for (int tile = 0; tile < count; tile++)
						{
							(int x, int z) = GetTileXY(dist, tile);
							TryCount++;
							if (CheckOpenSpaceCore(x, z, degree, 0))
							{
								return true;
							}

							TryCount++;
							if (CheckOpenSpaceCore(x, z, degree, 1))
							{
								return true;
							}

							TryCount++;
							if (CheckOpenSpaceCore(x, z, degree, 2))
							{
								return true;
							}

							TryCount++;
							if (CheckOpenSpaceCore(x, z, degree, 3))
							{
								return true;
							}

							TryCount++;
							if (CheckOpenSpaceCore(x, z, degree, 4))
							{
								return true;
							}
						}
					}
				}

				return false;
			}

			bool CheckOpenSpaceCore(int x, int z, int degree, int pattern)
			{
				UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, (float)degree, 0f);
				FXZ baseDir = (WorldPos[SideDmg] - WorldPos[SideAtk]).normalized;
				UnityEngine.Vector3 rotatedDir = rotation * (UnityEngine.Vector3)baseDir;
				FXZ rotatedFxz = rotatedDir;
				float signedAngle = UnityEngine.Vector3.SignedAngle(UnityEngine.Vector3.forward, (UnityEngine.Vector3)rotatedFxz, UnityEngine.Vector3.up) / 15f;
				float snapped = UnityEngine.Mathf.Round(signedAngle);
				UnityEngine.Quaternion snapRotation = UnityEngine.Quaternion.Euler(0f, snapped * 15f, 0f);
				UnityEngine.Vector3 snappedDir = snapRotation * UnityEngine.Vector3.forward;
				FXZ dir = snappedDir;
				FXZ center = WorldPos[SideDmg] + new FXZ((float)x, (float)z) * 5f;
				FXZ dmgPos = center + dir * 2f;
				switch (pattern)
				{
					case 1:
						dmgPos = -dir * 2f + dmgPos;
						break;
					case 2:
					case 3:
					{
						float turn = pattern == 2 ? 90f : -90f;
						UnityEngine.Quaternion turnRotation = UnityEngine.Quaternion.Euler(0f, turn, 0f);
						UnityEngine.Vector3 turned = turnRotation * (UnityEngine.Vector3)dir;
						UnityEngine.Vector3 twice = turned + turned;
						dmgPos = twice + dmgPos;
						break;
					}

					case 4:
						dmgPos = dir * 2f + dmgPos;
						break;
				}

				FXZ atkPos = -dir * edgeLong + dmgPos;
				UnityEngine.Vector3 atkWorld = atkPos.ToXHZ();
				UnityEngine.Vector3 dmgWorld = dmgPos.ToXHZ();
				if (Record != null && Record.CombatStyle.Any(CombatStyle.Sky))
				{
					float atkHeight = GetHeightForFly(atkWorld, StandardFlyingHight, false);
					float dmgHeight = GetHeightForFly(dmgWorld, StandardFlyingHight, false);
					dmgWorld.y = UnityEngine.Mathf.Max(atkHeight, dmgHeight);
					atkWorld.y = dmgWorld.y;
				}
				else
				{
					if (atkWorld.y <= -80f)
					{
						return false;
					}

					if (dmgWorld.y <= -80f)
					{
						return false;
					}
				}

				UnityEngine.Vector3 boxCenter = (atkWorld + dmgWorld) * 0.5f + UnityEngine.Vector3.up * 1.5f;
				UnityEngine.Quaternion boxRotation = UnityEngine.Quaternion.LookRotation(dmgWorld - atkWorld);
				UnityEngine.Vector3 halfExtents = new UnityEngine.Vector3(edgeShort * 0.5f, 0.1f, edgeLong * 0.5f);
				if (UnityEngine.Physics.CheckBox(boxCenter, halfExtents, boxRotation, Layer.Mask.Border | Layer.Mask.Objects))
				{
					return false;
				}

				UnityEngine.Quaternion sideRotation = UnityEngine.Quaternion.Euler(0f, -90f, 0f);
				UnityEngine.Vector3 sideVec = sideRotation * (UnityEngine.Vector3)dir;
				UnityEngine.Vector3 half = sideVec * 0.5f;
				if (Record.IsEnemyAttack)
				{
					half = -half;
				}

				OutPos[SideAtk] = half + atkPos;
				OutPos[SideDmg] = half + dmgPos;
				if (IsOutOfMap())
				{
					return false;
				}

				float wallDist = GetDist2Wall(SideAtk, dir, edgeLong, false);
				float cliffDist = GetDist2Cliff(SideAtk, dir, wallDist, false);
				if (cliffDist < edgeLong)
				{
					return false;
				}

				OutPos[SideAtk] = (half + atkPos + dir * edge2Atk).ToXHZ();
				OutPos[SideDmg] = (half + dmgPos - dir * edge2Dmg).ToXHZ();
				if (Record != null && Record.CombatStyle.Any(CombatStyle.Sky))
				{
					float atkFly = GetHeightForFly(OutPos[SideAtk], StandardFlyingHight, false);
					float dmgFly = GetHeightForFly(OutPos[SideDmg], StandardFlyingHight, false);
					float flyHeight = UnityEngine.Mathf.Max(atkFly, dmgFly);
					OutPos[SideDmg].y = flyHeight;
					OutPos[SideAtk].y = flyHeight;
					if (IsOverHeadBorder(false))
					{
						return false;
					}

					SetFlying[SideDmg] = true;
					SetFlying[SideAtk] = true;
				}
				else
				{
					if (atkWorld.y == -100f)
					{
						return false;
					}

					if (dmgWorld.y == -100f)
					{
						return false;
					}
				}

				return !IsRotateTooMuch();
			}
		}

		public void RelocateToSpace(bool isStart)
		{
			CombatWorld combatWorld = CombatWorld.Instance;
			if (combatWorld == null)
			{
				return;
			}

			Character[] chrs = combatWorld.Characters;
			if (chrs[0] == null && chrs[1] == null)
			{
				return;
			}

			if (chrs[0] == null || chrs[1] == null)
			{
				OutPos[0] = new UnityEngine.Vector3(0f, 500f, 0f);
				OutDir[0] = UnityEngine.Vector3.right;
				OutPos[1] = new UnityEngine.Vector3(0f, 500f, 0f);
			}
			else
			{
				OutPos[0] = UnityEngine.Vector3.left * 6f + UnityEngine.Vector3.up * 500f;
				OutPos[1] = UnityEngine.Vector3.right * 6f + UnityEngine.Vector3.up * 500f;
				OutDir[0] = UnityEngine.Vector3.right;
			}

			OutDir[1] = UnityEngine.Vector3.left;
			LocationParams.LocateStyle style;
			if (isStart)
			{
				style = (LocationParams.LocateStyle)3;
				if (Record.CombatStyle.Any(CombatStyle.ChainAttack))
				{
					int attackRight = Record.AttackRight;
					if (Side.IsChain(attackRight))
					{
						style = (LocationParams.LocateStyle)0;
					}
					else
					{
						style = (LocationParams.LocateStyle)3;
					}
				}
			}
			else
			{
				if (Record != null)
				{
					bool isEnemyAttack = Record.IsEnemyAttack;
					int enemySide = Side.ToEnemy(isEnemyAttack ? 1 : 0);
					if (Record.LastPhase.IsDead(enemySide) && !Record.CombatStyle.Any(CombatStyle.StandingDie))
					{
						UnityEngine.Vector3 worldPos = chrs[enemySide].transform.position;
						float delta = worldPos.x - OutPos[enemySide].x; // Ghidra 0x7102132320 (decomp read worldPos.z)
						int attackSide = isEnemyAttack ? 1 : 0;
						OutPos[attackSide] += new UnityEngine.Vector3(delta, 0f, 0f);
						OutPos[enemySide] += new UnityEngine.Vector3(delta, 0f, 0f);
						UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
						UnityEngine.GameObject[] rootObjects = activeScene.GetRootGameObjects();
						for (int i = 0; i < rootObjects.Length; i++)
						{
							UnityEngine.GameObject gameObject = rootObjects[i];
							UnityEngine.Transform transform = gameObject.transform;
							UnityEngine.Vector3 position = transform.position;
							transform.position = new UnityEngine.Vector3(delta + position.x, position.y, position.z); // Ghidra 0x7102132320 (decomp swapped x/z)
							if (gameObject.name == "Effect")
							{
								gameObject.SetActive(false);
								gameObject.SetActive(true);
							}
						}
					}
				}

				style = (LocationParams.LocateStyle)1;
			}

			Locate(chrs, style);
		}

		public void LocateForWin(Character[] charaArray)
		{
			FXZ diff = default(FXZ);
			if (Record.CombatStyle.Any(CombatStyle.Training))
			{
				Locate(charaArray, LocationParams.LocateStyle.CombatWin);
				return;
			}

			if (Record.CombatStyle.Any(CombatStyle.EngageAttack))
			{
				RelocateToSpace(false);
				return;
			}

			bool isLeft = charaArray[0].IsLeftInScreenSpace;
			diff = charaArray[1].Pos2D - charaArray[0].Pos2D;
			float sqr = diff.sqrMagnitude;
			float radius = charaArray[0].Builder.Appearance.IsBigDragon ? 4.5f : 2.5f;
			LoadCurrentPos(charaArray);
			if (sqr <= 6.25f || UnityEngine.Physics.CheckBox(charaArray[0].Pos3D, new UnityEngine.Vector3((radius + radius) * 0.5f, 0.1f, (radius + radius) * 0.5f), UnityEngine.Quaternion.identity, Layer.Mask.Border | Layer.Mask.Camera))
			{
				LocateSoloForWin(0, false, diff, radius);
				charaArray[0].Move.Stabilize();
				if (Record.CombatStyle.Any(CombatStyle.StandingDie | CombatStyle.DieTalk))
				{
					LocateSoloForWin(1, true, -diff, radius);
					charaArray[1].Move.Stabilize();
				}
			}

			if (!Record.CombatStyle.Any(CombatStyle.StandingDie | CombatStyle.DieTalk))
			{
				charaArray[1].IsVisible = false;
				Character exists = charaArray[3];
				if (exists)
				{
					charaArray[3].IsVisible = false;
				}
			}

			OutPos[0].y = FXZEx.SampleHeight(OutPos[0]);
			float height = OutPos[0].y;
			float ground = charaArray[0].GroundLevel;
			if (height <= ground)
			{
				OutPos[0].y = UnityEngine.Mathf.Max(0f, ground - height) + OutPos[0].y;
			}

			SetFlying[0] = true;
			Locate(charaArray, LocationParams.LocateStyle.CombatWin);
		}

		private int LocateSoloForWin(int side, bool checkEnPos, FXZ forward, float checkRadius)
		{
			float startHeight = FXZEx.SampleHeight(OutPos[side]);
			if (SetFlying[side])
			{
				startHeight = GetHeightForFly(OutPos[side], StandardFlyingHight, false);
			}

			int baseX = (int)((OutPos[side].x + 1280f) * 0.2f);
			int baseZ = (int)((OutPos[side].z + 1280f) * 0.2f);
			bool isOK()
			{
				int cellX = (int)((OutPos[side].x + 1280f) * 0.2f);
				int cellZ = (int)((OutPos[side].z + 1280f) * 0.2f);
				if (SingletonClass<MapImage>.Instance != null)
				{
					MapImage mapImage = SingletonClass<MapImage>.Instance;
					if (((mapImage.Z2 - (cellZ - 256)) * ((cellZ - 256) - mapImage.Z1) | (mapImage.X2 - (cellX - 256)) * ((cellX - 256) - mapImage.X1)) < 0)
					{
						return false;
					}
				}

				if (checkEnPos)
				{
					FXZ diff = OutPos[Side.ToEnemy(side)] - OutPos[side];
					if (diff.sqrMagnitude < checkRadius * checkRadius)
					{
						return false;
					}

					if (Vector3.Angle(diff, forward) > 80f)
					{
						return false;
					}
				}

				if (!SetFlying[side])
				{
					OutPos[side].y = FXZEx.SampleHeight(OutPos[side]);
				}
				else
				{
					OutPos[side].y = GetHeightForFly(OutPos[side], StandardFlyingHight, false);
				}

				if (Mathf.Abs(OutPos[side].y - startHeight) > 1.5f)
				{
					return false;
				}

				float half = (checkRadius + 0.5f) * 0.5f;
				Vector3 center = OutPos[side] + Vector3.up * CharaTall[side];
				return !Physics.CheckBox(center, new Vector3(half, 0.1f, half), Quaternion.identity, Layer.Mask.Border | Layer.Mask.Camera);
			}

			int count = -1;
			while (!isOK() && count <= 99)
			{
				count++;
				(int, int) tile = GetTileXY(count);
				float posX = (float)(tile.Item1 + baseX) * 5f + 2.5f - 1280f;
				float posZ = (float)(tile.Item2 + baseZ) * 5f + 2.5f - 1280f;
				OutPos[side] = new FXZ(posX, posZ);
				if (IsBigDragon[side] && !isOK())
				{
					for (int i = 1; i < 9; i++)
					{
						int index = i;
						if (4 < i)
						{
							index = i + 4;
						}

						(int, int) offset = GetTileXY(index);
						OutPos[side] = new FXZ(posX + (float)offset.Item1 * 2.5f, posZ + (float)offset.Item2 * 2.5f);
						if (isOK())
						{
							break;
						}
					}
				}
			}

			if (count < 100)
			{
				return count;
			}

			OutPos[side] = new FXZ((float)baseX * 5f + 2.5f - 1280f, (float)baseZ * 5f + 2.5f - 1280f);
			OutPos[side].y = FXZEx.SampleHeight(OutPos[side]);
			return count;
		}

		public void LocateForSkip(Character[] charaArray)
		{
			if (Record.CombatStyle.Any(CombatStyle.Training))
			{
				Locate(charaArray, (LocationParams.LocateStyle)1);
				return;
			}

			if (Record.CombatStyle.Any(CombatStyle.EngageAttack))
			{
				RelocateToSpace(false);
				return;
			}

			if (charaArray.Length > 1)
			{
				if (charaArray[1] == null)
				{
					return;
				}

				if (CombatWorld.Instance.Record.FinishStyle.IsEnemyGroupKilled())
				{
					LocateForWin(charaArray);
					return;
				}

				Vector3[] outPos = OutPos;
				if (outPos.Length != 1 && outPos.Length != 0)
				{
					FXZ difference = outPos[0] - outPos[1];
					float distance = UnityEngine.Mathf.Min(5f, difference.magnitude);
					int enemy = Record.IsEnemyAttack ? 1 : 0;
					int other = enemy ^ 1;
					FXZ diff = charaArray[enemy].Pos2D - charaArray[other].Pos2D;
					if (distance * distance <= diff.sqrMagnitude)
					{
						LoadCurrentPos(charaArray);
					}
					else
					{
						FXZ direction = OutPos[other] - OutPos[enemy];
						FXZ displacement = direction.normalized * distance;
						OutPos[enemy] = OutPos[other] - displacement;
						if (!SetFlying[enemy])
						{
							OutPos[enemy] = FXZEx.ToXHZ(OutPos[enemy]);
						}

						if (!SetFlying[other])
						{
							OutPos[other] = FXZEx.ToXHZ(OutPos[other]);
						}
					}

					SetFlying[0] = true;
					SetFlying[1] = true;
					Locate(charaArray, (LocationParams.LocateStyle)1);
					return;
				}
			}
		}

		public void LocateForChainAttack(Character chain, Character[] chars, int attackHash, float chainAttackTime)
		{
			Locate(chars, (LocationParams.LocateStyle)(-1));
			Character masterChar = chars[Side.ToMaster(chain.Side)];
			Character enemyChar = chars[Side.ToEnemy(Side.ToMaster(chain.Side))];
			bool chainBrawl = chain.Builder.Appearance.IsBrawl;
			bool chainBig = chain.Builder.Appearance.IsBigDragon;
			float limit = chainBig ? 6f : 10f;
			float offsetRadius = chainBig ? 3f : 1.5f;
			int baseAngle = (chainBrawl || chainBig) ? 30 : 60;
			bool masterBig = masterChar.Builder.Appearance.IsBigDragon;
			float offsetDist = masterBig ? offsetRadius + 2f : offsetRadius;
			int angle = masterBig ? 40 : baseAngle;
			if (Side.IsEnemySide(chain.Side))
			{
				angle = -angle;
				if (Record.CombatStyle.Any(CombatStyle.EngageAttack))
				{
					angle = -angle;
				}
			}

			UnityEngine.Quaternion rot = UnityEngine.Quaternion.Euler(0f, angle, 0f);
			FXZ masterPos = masterChar.Pos2D;
			FXZ masterDir = masterChar.Dir2D;
			FXZ offset = new FXZ(rot * (UnityEngine.Vector3)masterDir * offsetDist);
			FXZ target = masterPos + offset;
			chain.transform.forward = (UnityEngine.Vector3)(enemyChar.Pos2D - target);
			FXZ dir = target - enemyChar.Pos2D;
			float dist = dir.magnitude;
			dir.Normalize();
			float wall = GetDist2Wall(enemyChar.Side, dir, dist, false);
			if (!CanFly[enemyChar.Side])
			{
				wall = GetDist2Cliff(enemyChar.Side, dir, wall, false);
			}

			if (wall < dist)
			{
				UnityEngine.Quaternion rot2 = UnityEngine.Quaternion.Euler(0f, -angle, 0f);
				FXZ masterPos2 = masterChar.Pos2D;
				FXZ masterDir2 = masterChar.Dir2D;
				FXZ offset2 = new FXZ(rot2 * (UnityEngine.Vector3)masterDir2 * offsetDist);
				FXZ target2 = masterPos2 + offset2;
				chain.transform.forward = (UnityEngine.Vector3)(enemyChar.Pos2D - target2);
				dir = target2 - enemyChar.Pos2D;
				dist = dir.magnitude;
				dir.Normalize();
				wall = GetDist2Wall(enemyChar.Side, dir, dist, false);
				if (!CanFly[enemyChar.Side])
				{
					wall = GetDist2Cliff(enemyChar.Side, dir, wall, false);
				}

				if (wall < dist)
				{
					dir = (masterChar.Pos2D - enemyChar.Pos2D).normalized;
					float m = (masterChar.Pos2D - enemyChar.Pos2D).magnitude;
					dist = UnityEngine.Mathf.Min(dist, m - 2.5f);
				}
			}

			PrefetchedSignal pf = chain.Prefetched[attackHash];
			if (chain.Builder.Appearance.IsBrawl)
			{
				float hit = UnityEngine.Mathf.Max(pf.HitTime + 0.1f, 0.7f);
				dist = (chainAttackTime - hit) * chain.Move.MaxRunSpeed + pf.AttackFarRange;
			}
			else
			{
				limit = pf.AttackFarRange * 0.9f;
			}

			limit = UnityEngine.Mathf.Min(dist, limit);
			chain.Move.WarpTo(enemyChar.Pos2D + dir * limit);
		}

		public void RelocateAfterChainGuard(Character[] charaArray, Character guard)
		{
			int enemySide = Side.ToEnemy(guard.Side);
			UnityEngine.Vector3 diff = charaArray[enemySide].transform.position - guard.transform.position;
			FXZ dir = diff;
			dir.Normalize();
			if (Side.IsEnemySide(guard.Side))
			{
				dir = dir * -1f;
			}

			float push = 0f;
			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			UnityEngine.Vector3 right = rotation * (UnityEngine.Vector3)dir;
			int master = Side.ToMaster(guard.Side);
			UnityEngine.Vector3 masterPos = charaArray[master].transform.position;
			float masterTall = charaArray[master].Builder.GetTall();
			UnityEngine.RaycastHit hit;
			if (UnityEngine.Physics.Raycast(masterPos + masterTall * UnityEngine.Vector3.up, right, out hit, 2.5f, Layer.Mask.Camera | Layer.Mask.Objects))
			{
				push = 2.5f - hit.distance;
			}

			charaArray[master].transform.position -= right * push;
			int masterGrandew = Side.ToGrandew(master);
			if (charaArray[masterGrandew] != null)
			{
				charaArray[Side.ToGrandew(master)].transform.position -= right * push;
			}

			if (push <= 0f)
			{
				return;
			}

			int enemy = Side.ToEnemy(master);
			UnityEngine.Vector3 enemyPos = charaArray[enemy].transform.position;
			float enemyTall = charaArray[enemy].Builder.GetTall();
			UnityEngine.Vector3 origin = enemyPos + enemyTall * UnityEngine.Vector3.up;
			UnityEngine.Vector3 direction = -right;
			UnityEngine.RaycastHit enemyHit;
			UnityEngine.Vector3 offset;
			if (UnityEngine.Physics.Raycast(origin, direction, out enemyHit, push, Layer.Mask.Camera | Layer.Mask.Objects))
			{
				offset = enemyHit.point - origin;
			}
			else
			{
				offset = direction * push;
			}

			charaArray[enemy].transform.position += offset;
			int enemyGrandew = Side.ToGrandew(enemy);
			if (charaArray[enemyGrandew] != null)
			{
				charaArray[Side.ToGrandew(enemy)].transform.position += offset;
			}
		}

		public void LocateEmblemAfterCombat(Character emblem)
		{
			if (emblem == null)
			{
				return;
			}

			if (CombatWorld.Instance == null)
			{
				return;
			}

			Character master = emblem.Master;
			UnityEngine.Vector3 pos = master.Pos3D;
			UnityEngine.Vector3 masterDir = master.transform.forward;
			LocationParams.LocateEmblem(master, emblem, pos, masterDir, (LocationParams.LocateStyle)0);
			emblem.GroundLevel = emblem.transform.position.y;
		}

		public void LoadCurrentPos(Character[] charaArray)
		{
			OutPos[0] = charaArray[0].transform.position.ToXHZ();
			OutPos[1] = charaArray[1].transform.position.ToXHZ();
			if (0f < charaArray[0].GroundLevel)
			{
				OutPos[0].y = charaArray[0].GroundLevel;
			}

			if (0f < charaArray[1].GroundLevel)
			{
				OutPos[1].y = charaArray[1].GroundLevel;
			}

			FXZ dir = (OutPos[1] - OutPos[0]).normalized;
			OutDir[0] = dir;
			OutDir[1] = -dir;
		}

		public static FXZ GetSoloCharacterForward(bool isEnemy)
		{
			FXZ forward = new FXZ(0f, -1f);
			GameObject light = GameObject.FindWithTag("CharaLight");
			if (light == null)
			{
				light = GameObject.FindWithTag("MainLight");
			}

			if (light != null)
			{
				Vector3 fwd = light.transform.forward;
				forward = (FXZ)fwd * -1f;
			}

			GameParam.Holder holder = isEnemy ? m_EnemyDirHolder : m_PlayerDirHolder;
			float angle = holder.GetFloat();
			Quaternion rotation = Quaternion.Euler(0f, -angle, 0f);
			Vector3 dir = (Vector3)forward.normalized;
			dir = rotation * dir;
			return (FXZ)dir;
		}
	}
}
