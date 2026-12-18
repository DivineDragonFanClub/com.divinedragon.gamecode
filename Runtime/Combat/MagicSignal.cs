using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	public sealed class MagicSignal
	{
		public MagicLevels level;
		public float frame;
		public MagicCommand command;
		public GameObject prefab;
		public string parentName;
		public ParticleConnect connect;
		public int intParameter;
		public float floatParameter;
		public string stringParameter;
		public float Time
		{
			get
			{
				return frame / 60f;
			}
		}

		public MagicSignal()
		{
			level = MagicLevels._123;
			floatParameter = -1f;
		}
	}
}
