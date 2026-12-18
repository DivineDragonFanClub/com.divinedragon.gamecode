using System.Collections.Generic;
using App;

namespace Combat
{
	public sealed class SkillStack
	{
		public class Packet
		{
			public int FromSide { get; private set; }
			public int ToSide { get; private set; }
			public SkillData Data { get; private set; }

			public void ChangeSideFromTo_For絆神竜破(int old, int @new)
			{
				if (FromSide == old)
				{
					FromSide = @new;
				}

				if (ToSide == old)
				{
					ToSide = @new;
				}
			}

			public Packet(int fromSide, int toSide, SkillData data)
			{
				Data = data;
				FromSide = fromSide;
				ToSide = toSide;
			}

			public bool IsEqualTo(int fromSide, int toSide, SkillData data)
			{
				if (FromSide == fromSide && ToSide == toSide)
				{
					return Data == data;
				}

				return false;
			}
		}

		public List<Packet> list;
		private int[] damages;

		public IEnumerator<Packet> GetEnumerator()
		{
			return list.GetEnumerator();
		}

		public int Damages(int side)
		{
			if (side >= 0 && side < damages.Length)
			{
				return damages[side];
			}

			return 0;
		}

		public bool HasDamage()
		{
			return damages[0] != 0 || damages[1] != 0;
		}

		public void PushSkill(SkillData data, int fromSide, int toSide, int plDamage = 0, int enDamage = 0)
		{
			if (data == null || (data.PrivateFlag & SkillData.PrivateFlags.HasEffect) == 0)
			{
				return;
			}

			foreach (Packet item in list)
			{
				if (item.IsEqualTo(fromSide, toSide, data))
				{
					return;
				}
			}

			list.Add(new Packet(fromSide, toSide, data));
			damages[0] += plDamage;
			damages[1] += enDamage;
		}

		public void ClearDamages()
		{
			for (int i = 0; i < damages.Length; i++)
			{
				damages[i] = 0;
			}
		}

		public SkillStack CloneAndClearIfNotNull()
		{
			SkillStack skillStack = null;
			if (!this.IsNull())
			{
				skillStack = new SkillStack();
				foreach (Packet item in list)
				{
					if (item != null)
					{
						skillStack.list.Add(item);
					}
				}

				if (0 < damages.Length)
				{
					int i = 0;
					do
					{
						skillStack.damages[i] = damages[i];
						damages[i] = 0;
						i++;
					}
					while (i < damages.Length);
				}

				list.Clear();
			}

			return skillStack;
		}

		public Phase CreatePhaseForPopup(Phase src)
		{
			Phase phase = new Phase();
			phase.AttackSide = Side.ToMaster(src.AttackSide);
			phase.HP[0] = src.HP[0];
			phase.Damage[0] = ((damages.Length >= 1) ? damages[0] : 0);
			phase.HP[1] = src.HP[1];
			phase.Damage[1] = ((damages.Length >= 2) ? damages[1] : 0);
			return phase;
		}

		public void PreloadForAssetLoader()
		{
			foreach (Packet item in list)
			{
				item.Data.PreloadForAdhocAssetLoader();
			}
		}

		public float CalcFreezeDuration()
		{
			float result = 0f;
			CombatWorld instance = CombatWorld.Instance;
			if (instance)
			{
				foreach (Packet item in list)
				{
					if (item.Data.IsTimeStop())
					{
						result = instance.Timespace.SkillDisplayFreezeDuration;
						break;
					}
				}
			}

			return result;
		}

		public SkillStack()
		{
			list = new List<Packet>();
			damages = new int[2];
		}
	}
}
