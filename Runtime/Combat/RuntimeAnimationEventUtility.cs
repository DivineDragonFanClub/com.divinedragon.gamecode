using UnityEngine;

namespace Combat
{
	internal static class RuntimeAnimationEventUtility
	{
		public static AnimationEvent FindByName(this AnimationEvent[] events, string name)
		{
			foreach (AnimationEvent animationEvent in events)
			{
				if (animationEvent.functionName == name)
				{
					return animationEvent;
				}
			}

			return null;
		}
	}
}
