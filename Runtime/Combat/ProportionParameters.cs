using System;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	public sealed class ProportionParameters
	{
		public float ScaleAll;
		public float ScaleHead;
		public float ScaleNeck;
		public float ScaleTorso;
		public float ScaleShoulders;
		public float ScaleArms;
		public float ScaleHands;
		public float ScaleLegs;
		public float ScaleFeet;
		public float VolumeArms;
		public float VolumeLegs;
		public float VolumeBust;
		public float VolumeAbdomen;
		public float VolumeTorso;
		public float HipJointHeight;
		public float AnkleHeight;
		private Transform[] targetNodes;
		private Vector3[] proportionScales;
		private int writeCount;

		public void ImportLegScaleParamsFromModel(Transform root)
		{
			Transform transform = Kaneko.FindInChildren(root, "proportion_loc");
			if (transform)
			{
				HipJointHeight = transform.transform.localScale.x;
				AnkleHeight = transform.transform.localScale.y;
			}
		}

		public ProportionParameters()
		{
			ScaleAll = 1f;
			ScaleHead = 1f;
			ScaleNeck = 1f;
			ScaleTorso = 1f;
			ScaleShoulders = 1f;
			ScaleArms = 1f;
			ScaleHands = 1f;
			ScaleLegs = 1f;
			ScaleFeet = 1f;
			VolumeArms = 1f;
			VolumeLegs = 1f;
			VolumeBust = 1f;
			VolumeAbdomen = 1f;
			VolumeTorso = 1f;
			HipJointHeight = 0.91f;
			AnkleHeight = 0.1f;
		}

		public ProportionParameters(ProportionParameters rhs)
		{
			ScaleAll = rhs.ScaleAll;
			ScaleHead = rhs.ScaleHead;
			ScaleNeck = rhs.ScaleNeck;
			ScaleTorso = rhs.ScaleTorso;
			ScaleShoulders = rhs.ScaleShoulders;
			ScaleArms = rhs.ScaleArms;
			ScaleHands = rhs.ScaleHands;
			ScaleLegs = rhs.ScaleLegs;
			ScaleFeet = rhs.ScaleFeet;
			VolumeArms = rhs.VolumeArms;
			VolumeLegs = rhs.VolumeLegs;
			VolumeBust = rhs.VolumeBust;
			VolumeAbdomen = rhs.VolumeAbdomen;
			VolumeTorso = rhs.VolumeTorso;
		}

		public void CopyFrom(ProportionParameters rhs)
		{
			ScaleAll = rhs.ScaleAll;
			ScaleHead = rhs.ScaleHead;
			ScaleNeck = rhs.ScaleNeck;
			ScaleTorso = rhs.ScaleTorso;
			ScaleShoulders = rhs.ScaleShoulders;
			ScaleArms = rhs.ScaleArms;
			ScaleHands = rhs.ScaleHands;
			ScaleLegs = rhs.ScaleLegs;
			ScaleFeet = rhs.ScaleFeet;
			VolumeArms = rhs.VolumeArms;
			VolumeLegs = rhs.VolumeLegs;
			VolumeBust = rhs.VolumeBust;
			VolumeAbdomen = rhs.VolumeAbdomen;
			VolumeTorso = rhs.VolumeTorso;
			HipJointHeight = rhs.HipJointHeight;
			AnkleHeight = rhs.AnkleHeight;
		}

		public void ImportFromAssetResult(AssetTable.Result r)
		{
			ScaleAll = r.ScaleAll;
			ScaleHead = r.ScaleHead;
			ScaleNeck = r.ScaleNeck;
			ScaleTorso = r.ScaleTorso;
			ScaleShoulders = r.ScaleShoulders;
			ScaleArms = r.ScaleArms;
			ScaleHands = r.ScaleHands;
			ScaleLegs = r.ScaleLegs;
			ScaleFeet = r.ScaleFeet;
			VolumeArms = r.VolumeArms;
			VolumeLegs = r.VolumeLegs;
			VolumeBust = r.VolumeBust;
			VolumeAbdomen = r.VolumeAbdomen;
			VolumeTorso = r.VolumeTorso;
		}

		public void Calculate(CharacterJoint j)
		{
			if (targetNodes == null && j.IsAvailable)
			{
				targetNodes = new Transform[32];
				if (proportionScales == null)
				{
					proportionScales = new Vector3[32];
				}

				float ankleRatio = HipJointHeight > 0f ? AnkleHeight / HipJointHeight : 0.10989011f;
				writeCount = 0;
				float torso = ScaleTorso;
				float feet = (ankleRatio * ScaleFeet - ankleRatio) + 1f;
				float legs = ScaleLegs * 0.5f + 0.5f;
				sxyz(j.c_trans, feet * ScaleAll * ScaleLegs);
				sxyz(j.c_neck_jnt, (ScaleHead / ScaleTorso) * ScaleNeck);
				sxyz(j.c_head_jnt, ScaleHead / ScaleNeck);
				sxyz(j.c_spine1_jnt, (legs * ((torso * 0.2f + 0.8f) / ScaleLegs)) / feet);
				sxyz(j.c_spine2_jnt, (torso * 0.8f + 0.2f) / legs);
				sxyz(j.l_leg1_jnt, 1f / feet);
				sxyz(j.r_leg1_jnt, 1f / feet);
				sxyz(j.l_cla_jnt, ScaleShoulders);
				sxyz(j.r_cla_jnt, ScaleShoulders);
				sxyz(j.l_leg3_jnt, ScaleFeet);
				sxyz(j.r_leg3_jnt, ScaleFeet);
				sxyz(j.l_arm1_jnt, (ScaleArms / ScaleShoulders) / ScaleTorso);
				sxyz(j.r_arm1_jnt, (ScaleArms / ScaleShoulders) / ScaleTorso);
				sxyz(j.l_arm3_jnt, ScaleHands);
				sxyz(j.r_arm3_jnt, ScaleHands);
				if (j.c_spine1vol_jnt)
				{
					s_yz(j.l_shldrArmr_jnt, VolumeArms);
					s_yz(j.r_shldrArmr_jnt, VolumeArms);
					s_yz(j.l_arm1vol_jnt, VolumeArms);
					s_yz(j.r_arm1vol_jnt, VolumeArms);
					s_yz(j.l_arm2vol_jnt, VolumeArms);
					s_yz(j.r_arm2vol_jnt, VolumeArms);
					s_yz(j.l_leg1vol_jnt, VolumeLegs);
					s_yz(j.r_leg1vol_jnt, VolumeLegs);
					s_yz(j.l_leg2vol_jnt, VolumeLegs);
					s_yz(j.r_leg2vol_jnt, VolumeLegs);
					sxyz(j.l_bust_jnt, VolumeBust);
					sxyz(j.r_bust_jnt, VolumeBust);
					s_y_(j.c_spine1vol_jnt, VolumeAbdomen * 1.9f + -0.9f);
					s__z(j.c_spine1vol_jnt, VolumeAbdomen);
					s_yz(j.c_spine2vol_jnt, VolumeTorso);
				}
			}

			if (targetNodes == null || writeCount < 1)
			{
				return;
			}

			for (int i = 0; i < writeCount; i++)
			{
				Transform node = targetNodes[i];
				if (node)
				{
					node.localScale = proportionScales[i];
				}
			}

			void sxyz(Transform t, float value)
			{
				if (value != 1f && t)
				{
					proportionScales[writeCount] = new Vector3(value, value, value);
					int index = writeCount;
					writeCount = index + 1;
					targetNodes[index] = t;
				}
			}

			void s_yz(Transform t, float value)
			{
				if (value != 1f && t)
				{
					proportionScales[writeCount] = new Vector3(1f, value, value);
					int index = writeCount;
					writeCount = index + 1;
					targetNodes[index] = t;
				}
			}

			void s_y_(Transform t, float value)
			{
				if (value != 1f && t)
				{
					proportionScales[writeCount] = new Vector3(1f, value, 1f);
					int index = writeCount;
					writeCount = index + 1;
					targetNodes[index] = t;
				}
			}

			void s__z(Transform t, float value)
			{
				if (value != 1f && t)
				{
					proportionScales[writeCount] = new Vector3(1f, 1f, value);
					int index = writeCount;
					writeCount = index + 1;
					targetNodes[index] = t;
				}
			}
		}

		public void Flush()
		{
			targetNodes = null;
		}
	}
}
