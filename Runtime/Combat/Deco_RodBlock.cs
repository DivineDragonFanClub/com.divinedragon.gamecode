using UniRx;

namespace Combat
{
	internal sealed class Deco_RodBlock : Deco_Rod
	{
		public override string Name
		{
			get
{return default;}		}

		public override void OnEnter()
		{
			UseOnEnemyDamage();
			CombatWorld.Instance.Observable.OnSkipCombat.Subscribe(delegate (UniRx.Unit _)
			{
				UnityEngine.GameObject prefab = CombatWorld.Instance.Characters[m_Side].Magic.GetIceRockSkippedPrefab仕方なく();
				if (prefab == null)
				{
					return;
				}

				UnityEngine.GameObject exists = UnityEngine.Object.Instantiate(prefab);
				if (exists)
				{
					exists.tag = "Combat";
					UnityEngine.Transform transform = CombatWorld.Instance.Characters[m_Side].Joint["magic4"];
					if (transform)
					{
						UnityEngine.Vector3 p = transform.position;
						UnityEngine.Vector3 swapped = default(UnityEngine.Vector3);
						swapped.x = p.z;
						swapped.y = p.y;
						swapped.z = p.x;
						UnityEngine.Vector4 v = swapped.ToABCD();
						UnityEngine.Vector3 position = default(UnityEngine.Vector3);
						position.x = transform.position.z;
						position.z = transform.position.x;
						UnityEngine.Quaternion rotation = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.forward, Kaneko.LimitGroundNormal(v));
						position.y = v.w;
						exists.transform.SetPositionAndRotation(position, rotation);
					}
				}
			}).AddTo(m_ActionDisposer);
		}

		public Deco_RodBlock()
		{
		}
	}
}
