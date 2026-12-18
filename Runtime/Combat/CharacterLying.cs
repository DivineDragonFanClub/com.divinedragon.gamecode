using UnityEngine;

namespace Combat
{
	public abstract class CharacterLying : MonoBehaviour
	{
		protected const float HumanCollideRadius = 0.8f;
		private Character _cp;
		private bool isRunning;
		protected Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponentInParent<Character>();
				}

				return _cp;
			}
		}

		public void Run(int dieHash)
		{
			MyStart(dieHash);
			RunScheduler();
		}

		public void MakeDeadPose()
		{
			CharacterIKFoot iKFoot = CP.IKFoot;
			if (iKFoot)
			{
				iKFoot.SetActive(false);
			}

			MakeMyDeadPose();
			RunScheduler();
		}

		private void RunScheduler()
		{
			if (!isRunning)
			{
				isRunning = true;
			}
		}

		private void Update()
		{
			if (isRunning)
			{
				MyUpdate();
			}
		}

		private void LateUpdate()
		{
			if (isRunning)
			{
				MyLateUpdate();
			}
		}

		protected abstract void MyStart(int dieHash);
		protected abstract void MakeMyDeadPose();
		protected virtual void MyUpdate()
		{
		}

		protected abstract void MyLateUpdate();
		protected CharacterLying()
		{
		}
	}
}
