using System.Collections.Generic;
using Combat;
using UnityEngine;

namespace App.Talk3D
{
	public class TalkSequence : SingletonProcInst<TalkSequence>
	{
		public enum PlayMode
		{
			Manual,
			AutoPlay
		}

		protected override void OnCreate()
{}
		protected override void OnDispose()
{}	}
}
