namespace Combat
{
	internal sealed class ActionDisableSkip : State
	{
		public override string Name
		{
			get
			{
				return "DisableSkip";
			}
		}

		public override void OnEnter()
		{
			CombatWorld instance = CombatWorld.Instance;
			DisposeBrain(instance.Characters[2]);
			DisposeBrain(instance.Characters[3]);
			instance.Skip.Disable();
			instance.FadeOutHUD();
			instance.Timespace.ResetWorldAndUserTimeScale();
			Exit();
			static void DisposeBrain(Character c)
			{
				if (c)
				{
					c.DisposeGrandewBrain();
				}
			}
		}

		public ActionDisableSkip()
		{
		}
	}
}
