namespace Combat
{
	internal sealed class ActionDisableFootIK : State
	{
		private bool m_IsOnlyHorse;
		private bool m_IsOnlyDragonic;
		public override string Name
		{
			get
			{
				return "DisableFootIK";
			}
		}

		public ActionDisableFootIK(bool isOnlyHorse = false, bool isOnlyDragonic = false)
		{
			m_IsOnlyHorse = isOnlyHorse;
			m_IsOnlyDragonic = isOnlyDragonic;
		}

		public override void OnEnter()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance)
			{
				Character[] characters = instance.Characters;
				foreach (Character character in characters)
				{
					if (character && character.IKFoot)
					{
						if (m_IsOnlyHorse)
						{
							character.IKFoot.DeactivateIfHorse();
						}
						else if (m_IsOnlyDragonic)
						{
							character.IKFoot.DeactivateIfDragonic();
						}
						else
						{
							character.IKFoot.SetActive(false);
						}
					}
				}
			}

			Exit();
		}
	}
}
