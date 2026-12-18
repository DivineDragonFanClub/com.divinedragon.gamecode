using UnityEngine;

namespace Combat
{
	public abstract class MagicSub : MonoBehaviour
	{
		[HideInInspector]
		public MagicBulletSettings BulletSettings = new MagicBulletSettings
		{
			HomeNodeName = "reserve1_loc",
			TargetNodeName = ">c_hip_jnt",
			DecayFrame = 60f,
			MoveSpeed = 20f
		};
		[HideInInspector]
		public MagicSignalTrack Trackヒット時処理 = new MagicSignalTrack("ヒット時処理", "", false);
		[HideInInspector]
		public MagicSignalTrack Trackミス時処理 = new MagicSignalTrack("ミス時処理", "", false);
		[HideInInspector]
		public MagicSignalTrack Trackガード時処理 = new MagicSignalTrack("ガード時処理", "", false);
		[HideInInspector]
		public MagicSignalTrack Trackパリィ時処理 = new MagicSignalTrack("パリィ時処理", "", false);
		[HideInInspector]
		public MagicSignalTrack Track衝突時処理 = new MagicSignalTrack("衝突時処理", "", false);
		[HideInInspector]
		public MagicSignalTrack Track自然消滅処理 = new MagicSignalTrack("自然消滅処理", "", false);
		public MagicSignalTrack Track(int i)
		{
			switch (i)
			{
				case 0:
					return Trackヒット時処理;
				case 1:
					return Trackミス時処理;
				case 2:
					return Trackガード時処理;
				case 3:
					return Trackパリィ時処理;
				case 4:
					return Track衝突時処理;
				case 5:
					return Track自然消滅処理;
				default:
					return null;
			}
		}

		public abstract void Setup(Character chr, in Vector3 initialStartPos, in Vector3 initialEndPos);
		protected void ManualUpdate()
		{
		}

		protected MagicSub()
		{
		}
	}
}
