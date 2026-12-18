using UnityEngine;

namespace Combat
{
	public abstract class Magic : LaunchBehaviour
	{
		[HideInInspector]
		public MagicBulletSettings BulletSettings;
		private MagicSignalProcessor m_SignalProcessor;
		public Vector3 InitialStartPos { get; private set; }
		public Vector3 InitialEndPos { get; private set; }

		[HideInInspector]
		public MagicSignalTrack Track開始時処理;
		[HideInInspector]
		public MagicSignalTrack Track魔法動作1処理;
		[HideInInspector]
		public MagicSignalTrack Track魔法動作2処理;
		[HideInInspector]
		public MagicSignalTrack Track魔法動作3処理;
		[HideInInspector]
		public MagicSignalTrack Trackヒット時処理;
		[HideInInspector]
		public MagicSignalTrack Trackミス時処理;
		[HideInInspector]
		public MagicSignalTrack Trackガード時処理;
		[HideInInspector]
		public MagicSignalTrack Trackパリィ時処理;
		[HideInInspector]
		public MagicSignalTrack Track衝突時処理;
		[HideInInspector]
		public MagicSignalTrack Track自然消滅処理;
		[HideInInspector]
		public MagicSignalTrack Track打撃命中処理;
		private Transform _homeNode;
		private Transform _targetNode;
		public Transform HomeNode
		{
			get
			{
				if (_homeNode == null)
				{
					_homeNode = CP.Joint[BulletSettings.HomeNodeName];
				}

				return _homeNode;
			}
		}

		public Transform TargetNode
		{
			get
			{
				if (_targetNode == null)
				{
					_targetNode = CP.Joint[BulletSettings.TargetNodeName];
				}

				return _targetNode;
			}
		}

		public Vector3 TargetPosition
		{
			get
			{
				if (CP.Enemy != null)
				{
					return TargetNode.position;
				}

				return CP.transform.position + Vector3.up * CP.GetTall() + CP.transform.forward * 5f;
			}
		}

		public MagicSignalTrack Track(int i)
		{
			switch (i)
			{
				case 0:
					return Track開始時処理;
				case 1:
					return Track魔法動作1処理;
				case 2:
					return Track魔法動作2処理;
				case 3:
					return Track魔法動作3処理;
				case 4:
					return Trackヒット時処理;
				case 5:
					return Trackミス時処理;
				case 6:
					return Trackガード時処理;
				case 7:
					return Trackパリィ時処理;
				case 8:
					return Track衝突時処理;
				case 9:
					return Track自然消滅処理;
				case 10:
					return Track打撃命中処理;
				default:
					return null;
			}
		}

		public override void RecalcFlyingTime()
		{
			FlyingTime = 0.5f;
			if (HomeNode == null)
			{
				return;
			}

			if (TargetNode == null && CP.Enemy)
			{
				return;
			}

			InitialStartPos = HomeNode.position;
			Vector3 targetPosition = TargetPosition;
			InitialEndPos = targetPosition;
			MagicBulletSettings settings = BulletSettings;
			if (settings.ArrivalType == MagicArrivalType.ConstantTime)
			{
				FlyingTime = settings.ConstantArrivalFrame * 0.016666668f;
				return;
			}

			float distance = Vector3.Distance(InitialStartPos, targetPosition);
			if (distance <= 5f)
			{
				distance = 5f;
			}

			distance /= settings.MoveSpeed;
			if (2f < distance)
			{
				distance = 2f;
			}

			FlyingTime = distance;
		}

		public override void OnCharacterSetup(Character owner)
		{
		}

		public override void OnEnterAttack()
		{
			_targetNode = null;
			WeaponInstance = new GameObject("MagicFlying");
			WeaponInstance.tag = "CombatS";
			WeaponInstance.transform.SetParent(HomeNode, false);
			m_SignalProcessor = WeaponInstance.AddComponent<MagicSignalProcessor>();
			Kaneko.GetOrAddComponent<MagicFlying>(WeaponInstance).SetEase(BulletSettings.EaseType, BulletSettings.EasePower);
			RecalcFlyingTime();
		}

		public override void OnHitTimePredicted(float worldHitTime)
		{
			WorldHitTime = worldHitTime;
			m_SignalProcessor.OnEnterAttack(CP, this, worldHitTime);
		}

		public void OnHitMagicSwordHit()
		{
			m_SignalProcessor.OnHitMagicSwordHit();
		}

		public GameObject GetIceRockSkippedPrefab仕方なく()
		{
			return m_SignalProcessor.GetIceRockSkippedPrefab仕方なく();
		}

		protected Magic()
		{
			BulletSettings = new MagicBulletSettings();
			Track開始時処理 = new MagicSignalTrack("開始時処理（Attackモーション開始時）", "Attackモーション開始時", false);
			Track魔法動作1処理 = new MagicSignalTrack("魔法動作1処理（「魔法動作1」信号を通過した時）", "「魔法動作1」信号を通過した時", false);
			Track魔法動作2処理 = new MagicSignalTrack("魔法動作2処理（「魔法動作2」信号を通過した時）", "「魔法動作2」信号を通過した時", false);
			Track魔法動作3処理 = new MagicSignalTrack("魔法動作3処理（「魔法動作3」信号を通過した時）", "「魔法動作3」信号を通過した時", false);
			Trackヒット時処理 = new MagicSignalTrack("ヒット時処理（魔弾が命中した時）", "魔弾が命中した時", false);
			Trackミス時処理 = new MagicSignalTrack("ミス時処理（相手が回避した時）", "相手が回避した時", false);
			Trackガード時処理 = new MagicSignalTrack("ガード時処理（相手がガードした時）", "相手がガードした時", false);
			Trackパリィ時処理 = new MagicSignalTrack("パリィ時処理（魔弾が打ち返された時）", "魔弾が打ち返された時", false);
			Track衝突時処理 = new MagicSignalTrack("衝突時処理（「魔弾衝突」が呼ばれた時）", "「魔弾衝突」が呼ばれた時", false);
			Track自然消滅処理 = new MagicSignalTrack("自然消滅処理（ミス後、規定時間が経過した時）", "ミス後、規定時間が経過した時", false);
			Track打撃命中処理 = new MagicSignalTrack("打撃命中処理（魔法剣での殴りが命中した時）", "魔法剣での殴りが命中した時", false);
		}
	}
}
