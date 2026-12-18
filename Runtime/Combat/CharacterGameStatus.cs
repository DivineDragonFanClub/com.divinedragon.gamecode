using App;

namespace Combat
{
	public sealed class CharacterGameStatus
	{
		public CharacterAppearance Appearance;
		public string EmblemIdentifier { get; private set; }

		private int m_Side;
		private bool m_bStun;
		public Unit Unit { get; private set; }
		public PersonData Person { get; private set; }
		public JobData Job { get; private set; }
		public Force Force { get; private set; }
		public string Name { get; private set; }
		public int MaxHP { get; private set; }
		public int HP { get; private set; }
		public int MaxStun { get; private set; }
		public int StunValue { get; private set; }
		public int EngageCount { get; private set; }
		public int MapX { get; private set; }
		public int MapY { get; private set; }
		public int BattleX { get; private set; }
		public int BattleY { get; private set; }
		public UnitItem Weapon { get; private set; }
		public EngageStyle EngageStyle { get; private set; }
		public int StarRushComboCount789 { get; set; }
		public float 後キャン発動位置 { get; private set; }
		public float ブレイク時後キャン発動位置 { get; private set; }
		public float 重い動作速度 { get; private set; }
		public float 素早い動作速度 { get; private set; }
		public FXZ WorldPos { get; set; }

		public bool IsEmpty
		{
			get
			{
				if (this != null && Unit != null)
				{
					return (int)Unit.Force.ForceType == 7;
				}

				return true;
			}
		}

		public bool IsStun
		{
			get
			{
				return m_bStun;
			}
		}

		public WeaponStyle WeaponStyle
		{
			get
			{
				if (Appearance != null)
				{
					return Appearance.WeaponStyle;
				}

				return 0;
			}
		}

		public bool IsEngaging
		{
			get
			{
				return (uint)((int)EngageStyle - 1) < 2;
			}
		}

		public bool IsDying
		{
			get
			{
				if (m_bStun)
				{
					return true;
				}

				return HP * 3 < MaxHP;
			}
		}

		public bool IsDead
		{
			get
			{
				if (0 < HP)
				{
					return false;
				}

				return 0 < MaxHP;
			}
		}

		public bool IsHPMax
		{
			get
			{
				int hp = HP;
				if (0 < hp)
				{
					return hp == MaxHP;
				}

				return false;
			}
		}

		public ItemData.UseTypes RodUseType
		{
			get
			{
				if ((object)Weapon != null)
				{
					return Weapon.UseType;
				}

				return ItemData.UseTypes.None;
			}
		}

		public void Stun()
		{
			m_bStun = true;
		}

		public void SetEngageStyleAsEngAttackPairedGrandew()
		{
			EngageStyle = EngageStyle.EngageAttack;
		}

		public void Clear()
		{
			Unit = null;
			Person = null;
			Job = null;
			Force = null;
			Name = null;
			Appearance = null;
			EngageCount = 0;
			MaxHP = 0;
			HP = 0;
			MaxStun = 0;
			StunValue = 0;
			MapX = -1;
			MapY = -1;
		}

		public void Import(Unit unit, bool isHpMax, params string[] conditions)
		{
			UnitItem weapon = unit.ItemList.GetEquipped();
			Import(unit, weapon, conditions);
			if (isHpMax)
			{
				HP = MaxHP;
			}
		}

		public void Import(Unit unit, UnitItem weapon, params string[] conditions)
		{
			Unit = unit;
			m_Side = 0;
			Person = Unit.Person;
			Job = Unit.Job;
			Force = Unit.Force;
			MapX = Unit.X;
			MapY = Unit.Z;
			Name = Unit.GetName();
			MaxHP = Unit.GetMaxHp();
			HP = Unit.Hp;
			MaxStun = 1;
			StunValue = Unit.PrivateSkill.Test(SkillData.StunSkill) ? 1 : 0;
			m_bStun = ((int)Unit.MaskSkill.GetBadStates() >> 10 & 1) != 0;
			Weapon = weapon;
			EngageStyle = CalcEngageStyle();
			Appearance = CharacterAppearance.CreateFromGameStatus(this, 1, conditions);
			WeaponStyle weaponStyle = Appearance != null ? Appearance.WeaponStyle : WeaponStyle.DoNothing;
			char mode = WeaponStyleEx.ToNML(weaponStyle);
			Appearance[10].ChangeNML(mode);
			Appearance[11].ChangeNML(mode);
			WorldPos = Map.CellToWorld(MapX, MapY);
		}

		public void Import(GodUnit god, params string[] conditions)
		{
			Unit = new Unit(true);
			Unit.Person = StructData<PersonData>.Get(1);
			Unit.Job = StructData<JobData>.Get(1);
			Unit.ItemAdd(StructData<ItemData>.Get(2));
			Unit.ItemEquip();
			if (god == null || god.Parent == null || god.Parent.Force == null)
			{
				Unit.Force = UnitPool.GetForce(0);
			}
			else
			{
				Unit.Force = god.Parent.Force;
			}

			Appearance = CharacterAppearance.CreateFromGodUnit(god, conditions);
			WeaponStyle weaponStyle = Appearance != null ? Appearance.WeaponStyle : 0;
			char mode = weaponStyle.ToNML();
			Appearance[(AssetType)10].ChangeNML(mode);
			Appearance[(AssetType)11].ChangeNML(mode);
		}

		public void Import(int side_, BattleCalculator calc, BattleSide.Type sideType, int mapDistance)
		{
			m_Side = side_;
			BattleInfoSide side = calc.Info.GetSide(sideType);
			Unit = side.GetParticipationUnit();
			if (Unit == null)
			{
				return;
			}

			if (Unit.Person == null)
			{
				return;
			}

			GodUnit godUnit = side.GodUnit;
			if (godUnit != null && godUnit.Data != null)
			{
				var data = godUnit.Data;
				var parent = godUnit.Parent;
				if (parent != null && parent.GetStatus().Test(Unit.Status.Engaging) && data.ChangeData.Length == 2)
				{
					data = data.MainData;
				}

				if (data != null && Kaneko.IsNotNull(data.Nickname))
				{
					string[] parts = data.Nickname.Split('_');
					if (parts.Length > 2)
					{
						int startIndex = parts[2].StartsWith("Enemy") ? 5 : 0;
						EmblemIdentifier = parts[2].Substring(startIndex, 3);
						if (EmblemIdentifier != null)
						{
							if (EmblemIdentifier == "Kam")
							{
								EmblemIdentifier = "Cor";
							}
							else if (EmblemIdentifier == "Lea")
							{
								EmblemIdentifier = "Lei";
							}
							else if (EmblemIdentifier == "Lue")
							{
								EmblemIdentifier = "Ler";
							}
							else if (EmblemIdentifier == "Lin")
							{
								EmblemIdentifier = "Lyn";
							}
							else if (EmblemIdentifier == "Eph")
							{
								EmblemIdentifier = "Eir";
							}
						}
					}
				}
			}

			UnitItem weapon = side.UnitItem;
			string[] assetConditions = calc.GetAssetConditions(sideType);
			ImportImpl(weapon, mapDistance, assetConditions);
			BattleX = side.X;
			BattleY = side.Z;
		}

		internal void Import(int side, string pid, string jid, string iid, int x, int z, string[] conditions)
		{
			m_Side = side;
			Unit unit = new Unit(true);
			unit.Person = StructData<PersonData>.Get(pid);
			unit.Job = StructData<JobData>.Get(jid);
			unit.Force = UnitPool.GetForce(0);
			unit.X = x;
			unit.Z = z;
			unit.Hp = 20;
			Unit = unit;
			Unit.ItemAdd(iid);
			ImportImpl(new UnitItem(iid), 1, conditions);
		}

		public void ImportEmpty()
		{
			m_Side = 1;
			Unit unit = new Unit(true);
			unit.Person = StructData<PersonData>.Get(0);
			unit.Job = StructData<JobData>.Get(0);
			unit.Force = UnitPool.GetForce(7);
			Unit = unit;
			UnitItem weapon = new UnitItem(string.Empty);
			ImportImpl(weapon, 1, System.Array.Empty<string>());
			MaxHP = HP;
		}

		private void ImportImpl(UnitItem weapon, int mapDistance = 1, params string[] conditions)
		{
			Person = Unit.Person;
			Job = Unit.Job;
			Force = Unit.Force;
			MapX = Unit.X;
			MapY = Unit.Z;
			BattleX = MapX;
			BattleY = MapY;
			Name = Unit.GetName();
			MaxHP = Unit.GetMaxHp();
			HP = Unit.Hp;
			MaxStun = 1;
			StunValue = Unit.PrivateSkill.Test(SkillData.StunSkill) ? 1 : 0;
			m_bStun = ((int)Unit.MaskSkill.GetBadStates() >> 10 & 1) != 0;
			Weapon = weapon;
			EngageStyle = CalcEngageStyle();
			後キャン発動位置 = SystemCalculatorInstance<GameCalculator>.Instance.RunCommand("後キャン発動位置", Unit, null);
			ブレイク時後キャン発動位置 = SystemCalculatorInstance<GameCalculator>.Instance.RunCommand("ブレイク時後キャン発動位置", Unit, null);
			重い動作速度 = SystemCalculatorInstance<GameCalculator>.Instance.RunCommand("重い動作速度", Unit, null);
			素早い動作速度 = SystemCalculatorInstance<GameCalculator>.Instance.RunCommand("素早い動作速度", Unit, null);
			if (Appearance == null)
			{
				Appearance = CharacterAppearance.CreateFromGameStatus(this, mapDistance, conditions);
			}

			WeaponStyle weaponStyle = Appearance != null ? Appearance.WeaponStyle : WeaponStyle.DoNothing;
			char mode = WeaponStyleEx.ToNML(weaponStyle);
			Appearance[10].ChangeNML(mode);
			Appearance[11].ChangeNML(mode);
			WorldPos = Map.CellToWorld(MapX, MapY);
		}

		private EngageStyle CalcEngageStyle()
		{
			EngageStyle engageStyle = EngageStyle.None;
			if (this != null)
			{
				if (Unit == null || Unit.GodUnit == null)
				{
					return EngageStyle.None;
				}

				if (Unit.GetStatus().Test(App.Unit.Status.EngageAttack))
				{
					engageStyle = EngageStyle.EngageAttack;
				}
				else
				{
					return Unit.IsEngaging() ? EngageStyle.Engaging : EngageStyle.None;
				}
			}

			return engageStyle;
		}

		public void InitForViewer(int side, CharacterAppearance ap, EngageStyle engageStyle = EngageStyle.None)
		{
			m_Side = side;
			Unit = new Unit(true);
			Unit.Person = StructData<PersonData>.Get(1);
			Unit.Job = StructData<JobData>.Get(1);
			Unit.ItemAdd(StructData<ItemData>.Get(2));
			Unit.ItemEquip();
			Unit.Force = UnitPool.GetForce(Side.IsPlayerSide(side) ? 0 : 1);
			Person = Unit.Person;
			Job = Unit.Job;
			Force = Unit.Force;
			Name = "";
			Appearance = ap;
			MaxHP = 30;
			HP = 30;
			MaxStun = 8;
			StunValue = 0;
			EngageStyle = engageStyle;
		}

		public void SyncParams(Phase phase)
		{
			HP = phase.HP[m_Side];
			MaxHP = phase.MaxHP[m_Side];
			EngageCount = phase.EngageCount[m_Side];
			CombatWorld world = CombatWorld.Instance;
			if (world != null)
			{
				Character character = world.Characters[m_Side];
				if (character)
				{
					character.HUD.TryUpdateValues(HP, MaxHP, EngageCount);
				}
			}
		}

		public void RemoveWeapons()
		{
			if (Unit != null && Appearance != null)
			{
				CharacterAppearance appearance = Appearance;
				appearance[(AssetType)6].Name = "";
				appearance[(AssetType)7].Name = "";
				for (int i = 0; i < Appearance.AccTargets.Length; i++)
				{
					if (appearance.AccTargets[i] == "l_shld_loc")
					{
						appearance[(AssetType)(i + 12)].Name = "";
					}
				}
			}
		}

		public CharacterGameStatus()
		{
		}
	}
}
