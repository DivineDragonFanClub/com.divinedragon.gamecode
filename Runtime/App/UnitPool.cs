using System;

namespace App
{
	public class UnitPool
	{
		public const int UnitMax = 250;
		public const int MapForceUnitMax = 64;
		public const int GuestMax = 20;
		private const int Version = 0;
		private static Unit[] s_Units;
		private static Force[] s_Forces;
		public static void Initialize()
		{
			if (s_Units == null)
			{
				s_Units = new Unit[250];
				for (int i = 0; i < 250; i++)
				{
					s_Units[i] = new Unit(true);
				}
			}

			if (s_Forces == null)
			{
				s_Forces = new Force[8];
				for (int i = 0; i < 8; i++)
				{
					s_Forces[i] = new Force();
				}
			}

			Reset();
		}

		public static void Reset()
		{
			for (int i = 0; i < 8; i++)
			{
				s_Forces[i].Initialize((Force.Type)i);
			}

			for (int j = 0; j < 250; j++)
			{
				s_Units[j].Initialize(j + 1);
				s_Forces[7].JoinLast(s_Units[j]);
			}
		}

		public static Unit GetHero(bool considerRelay = false)
		{
#if UNITY_EDITOR
			// Edit-mode AssetTable lookups can run before any in-game forces exist.
			if (s_Forces == null) return null;
#endif
			if (considerRelay && Relay.IsValid())
			{
				Unit relay = null;
				foreach (Unit unit in UnitEnum.GetUsedForce())
				{
					if (!unit.Person.IsHero())
					{
						continue;
					}

					if (relay != null && !unit.GetStatus().Test(Unit.Status.Guest))
					{
						continue;
					}

					relay = unit;
				}

				return relay;
			}

			foreach (Unit unit in UnitEnum.GetUsedForce())
			{
				if (!unit.GetStatus().Test(Unit.Status.Guest | Unit.Status.Vision | Unit.Status.Summon) && unit.Person.IsHero())
				{
					return unit;
				}
			}

			return null;
		}

		public static Unit GetFromPerson(PersonData person, bool considerRelay = false)
		{
			if (considerRelay && Relay.IsValid())
			{
				Unit relay = null;
				foreach (Unit unit in UnitEnum.GetUsedForce())
				{
					if (unit.Person != person)
					{
						continue;
					}

					if (relay != null && !unit.CheckStatus(Unit.Status.Guest))
					{
						continue;
					}

					relay = unit;
				}

				return relay;
			}

			foreach (Unit unit in UnitEnum.GetUsedForce())
			{
				if (unit.NotStatus(Unit.Status.Guest | Unit.Status.Vision | Unit.Status.Summon) && unit.Person == person)
				{
					return unit;
				}
			}

			return null;
		}

		public static Unit GetFromPerson(string pid, bool considerRelay = false)
		{
			PersonData person = StructData<PersonData>.Get(pid);
			return GetFromPerson(person, considerRelay);
		}

		public static Unit GetFromPerson(PersonData person, uint forceMask)
		{
			if (person == null)
			{
				return null;
			}

			if (s_Units == null)
			{
				return null;
			}

			Unit unit;
			if ((forceMask & 1) != 0)
			{
				unit = s_Forces[0].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 1) & 1) != 0)
			{
				unit = s_Forces[1].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 2) & 1) != 0)
			{
				unit = s_Forces[2].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 3) & 1) != 0)
			{
				unit = s_Forces[3].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 4) & 1) != 0)
			{
				unit = s_Forces[4].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 5) & 1) != 0)
			{
				unit = s_Forces[5].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			if (((forceMask >> 6) & 1) != 0)
			{
				unit = s_Forces[6].GetUnitFromPerson(person);
				if (unit != null)
				{
					return unit;
				}
			}

			return null;
		}

		public static Unit GetFromPerson(string pid, uint forceMask)
		{
			return GetFromPerson(StructData<PersonData>.Get(pid), forceMask);
		}

		public static Force GetForce(int index)
		{
			return s_Forces[index];
		}

		public static int CalcIdent(Unit unit)
		{
			if (unit == null)
			{
				return 0;
			}

			uint pidHash = (uint)Ut.Hash_FNV_1(unit.Pid);
			JobData job = unit.Job;
			string jid = job != null ? job.Jid : StructData<JobData>.Get(0).Jid;
			uint jidHash = (uint)Ut.Hash_FNV_1(jid);
			return (int)((jidHash + pidHash + (uint)unit.Index * 0x10000) & 0x7FFFFFFF);
		}

		public static Unit GetFromIdent(Force.Type force, int ident)
		{
			foreach (Unit unit in UnitEnum.Get(force))
			{
				if (unit.Ident == ident)
				{
					return unit;
				}
			}

			return null;
		}

		public UnitPool()
		{
		}
	}
}
