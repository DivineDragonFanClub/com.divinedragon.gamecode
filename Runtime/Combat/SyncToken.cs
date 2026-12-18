namespace Combat
{
	internal sealed class SyncToken
	{
		private enum State : byte
		{
			None,
			Waiting,
			Reached
		}

		private State[] state;
		public void Join(Character chara)
		{
			int index = ChrToIndex(chara);
			state[index] = State.Waiting;
		}

		public void Join(int index)
		{
			state[index] = State.Waiting;
		}

		public void Reach(Character chara)
		{
			state[ChrToIndex(chara)] = State.Reached;
		}

		public bool IsArrivedEveryone()
		{
			CombatWorld world = CombatWorld.Instance;
			if (world == null)
			{
				return true;
			}

			for (int i = 0; i < state.Length; i++)
			{
				if (state[i] == State.Waiting)
				{
					Character chr = IndexToChr(world, i);
					if (!(chr == null))
					{
						return false;
					}

					state[i] = State.None;
				}
			}

			return true;
		}

		private static int ChrToIndex(Character chara)
		{
			int index = chara.Side;
			if (Side.IsChain(index))
			{
				index = Side.IsChainAtk(chara.Side) ? chara.ChainId + 4 : chara.ChainId + 28;
			}

			return index;
		}

		private static Character IndexToChr(CombatWorld world, int i)
		{
			if ((uint)i < 4)
			{
				return world.Characters[i];
			}

			if ((uint)(i - 4) < 24)
			{
				return world.ChainAttackers[i - 4];
			}

			int index = i * 2 - 50;
			if (world.Characters[index])
			{
				return world.Characters[index];
			}

			return world.Characters[i * 2 - 49];
		}

		public SyncToken()
		{
			state = new State[32];
		}
	}
}
