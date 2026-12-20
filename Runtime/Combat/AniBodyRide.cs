using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Combat
{
	public class AniBodyRide
	{
		private bool initialized;
		public GameObject gameObject { get; set; }
		public Animator animator { get; set; }
		public AnimationClip[] clips { get; set; }
		public string[] clipNames { get; set; }

		public int playingIndex;

		public AniBodyRide(GameObject go)
		{
			if (!go)
			{
				return;
			}

			gameObject = go;
			animator = go.GetComponent<Animator>();
			if (animator != null && (object)animator.runtimeAnimatorController != null && animator.runtimeAnimatorController.animationClips != null)
			{
				List<AnimationClip> list = new List<AnimationClip>();
				list.AddRange(animator.runtimeAnimatorController.animationClips);
				list.Sort((AnimationClip A, AnimationClip B) =>
				{
					int startIndex = A.name.LastIndexOf('_');
					int startIndex2 = B.name.LastIndexOf('_');
					return A.name.Substring(startIndex).CompareTo(B.name.Substring(startIndex2));
				});
				clips = list.ToArray();
				if (clips != null)
				{
					clipNames = clips.Select((AnimationClip x) => x.name).ToArray();
					initialized = true;
				}
			}
		}
	}
}
