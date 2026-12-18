namespace Combat
{
	internal sealed class ActionCamera : State
	{
		private CameraSituation m_Style;
		private bool m_Force;
		public override string Name
		{
			get
			{
				return "Camera";
			}
		}

		public ActionCamera(CameraSituation style, bool force = false)
		{
			m_Style = style;
			m_Force = force;
		}

		public override void OnEnter()
		{
			CameraManager manager = App.SingletonMonoBehaviour<CameraManager>.Instance;
			if ((object)manager != null)
			{
				manager.UpdateSituation(m_Style, m_Force);
			}

			Exit();
		}
	}
}
