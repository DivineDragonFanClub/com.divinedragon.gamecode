namespace Combat
{
	internal sealed class ActionEnableLookIK : State
	{
		public override string Name
		{
			get
			{
				return "EnableLookIK";
			}
		}

		public override void OnEnter()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance)
			{
				Character character = instance.Characters[0];
				if (character != null)
				{
					if (character.LookAtIK_Head != null && character.LookAtIK_Head.solver != null)
					{
						character.LookAtIK_Head.solver.SetLookAtWeight(1f);
					}

					if (character.LookAtIK_Body != null && character.LookAtIK_Body.solver != null)
					{
						character.LookAtIK_Body.solver.SetLookAtWeight(1f);
					}
				}
			}

			Exit();
		}

		public ActionEnableLookIK()
		{
		}
	}
}
