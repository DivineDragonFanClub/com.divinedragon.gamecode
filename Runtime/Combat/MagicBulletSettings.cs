using System;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	public sealed class MagicBulletSettings
	{
		[HideInInspector]
		public string HomeNodeName;
		[HideInInspector]
		public string TargetNodeName;
		[HideInInspector]
		public float DecayFrame;
		[HideInInspector]
		public MagicArrivalType ArrivalType;
		[HideInInspector]
		public float MoveSpeed;
		[HideInInspector]
		public Curve.Type EaseType;
		[HideInInspector]
		public int EasePower;
		[HideInInspector]
		public float ConstantArrivalFrame;

		public MagicBulletSettings()
		{
			HomeNodeName = "reserve1_loc";
			TargetNodeName = ">c_hip_jnt";
			DecayFrame = 60f;
			MoveSpeed = 20f;
		}
	}
}
