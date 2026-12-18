using System.Collections.Generic;

namespace App
{
	public class GodWeaponRefineData : StructDataArray<GodWeaponRefineData>
	{

		public string Iid { get; private set; }
		public ushort PowerMat { get; private set; }
		public ushort HitMat { get; private set; }
		public ushort CriticalMat { get; private set; }
		public ushort AvoidMat { get; private set; }
		public ushort SecureMat { get; private set; }
		public ushort TechMat { get; private set; }
		public ushort QuickMat { get; private set; }
		public ushort DefMat { get; private set; }
		public ushort MdefMat { get; private set; }
		public ushort EfficacyHorseMat { get; private set; }
		public ushort EfficacyArmorMat { get; private set; }
		public ushort EfficacyFlyMat { get; private set; }
		public ushort EfficacyDragonMat { get; private set; }
		public ushort EfficacyMorphMat { get; private set; }
		public ushort PowerCapa { get; private set; }
		public ushort HitCapa { get; private set; }
		public ushort CriticalCapa { get; private set; }
		public ushort AvoidCapa { get; private set; }
		public ushort SecureCapa { get; private set; }
		public ushort TechCapa { get; private set; }
		public ushort QuickCapa { get; private set; }
		public ushort DefCapa { get; private set; }
		public ushort MdefCapa { get; private set; }
		public ushort EfficacyHorseCapa { get; private set; }
		public ushort EfficacyArmorCapa { get; private set; }
		public ushort EfficacyFlyCapa { get; private set; }
		public ushort EfficacyDragonCapa { get; private set; }
		public ushort EfficacyMorphCapa { get; private set; }
		public sbyte Power { get; private set; }
		public sbyte Hit { get; private set; }
		public sbyte Critical { get; private set; }
		public sbyte Avoid { get; private set; }
		public sbyte Secure { get; private set; }
		public sbyte Tech { get; private set; }
		public sbyte Quick { get; private set; }
		public sbyte Def { get; private set; }
		public sbyte Mdef { get; private set; }

		public static void Load()
		{
			StructDataArray<GodWeaponRefineData>.Load("Item", "エンゲージ武器強化", null);
		}

		public GodWeaponRefineData()
		{
			;
		}
	}
}
