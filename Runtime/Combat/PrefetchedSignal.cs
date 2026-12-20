using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	public sealed class PrefetchedSignal
	{
		private static PrefetchedSignal s_null;
		public string StateName { get; private set; }
		public int StateHash { get; private set; }
		public bool isInternalNull { get; private set; }
		public AnimationClip Clip { get; private set; }
		public PrefetchedCurve Curves { get; private set; }
		public float ClipLength { get; private set; }

		private AnimationEvent[] m_ClipEvents;
		public float FT2NT { get; private set; }
		public float AttackFarRange { get; private set; }
		public float AttackNearRange { get; private set; }
		public float ForwardCancel { get; private set; }
		public float RushForwardCancel { get; private set; }

		private float backwardCancelA;
		private float backwardCancelB;
		public float TransitionDuration { get; private set; }
		public Vector3 LocalRootMoved { get; private set; }
		public WeaponStyle WeaponStyle { get; private set; }
		public AnimationEvent HitSignal { get; private set; }
		public int HitCount { get; private set; }
		public float HitTime { get; private set; }
		public Vector3 LocalHitPos { get; private set; }
		public Vector3 LocalHitDir { get; private set; }

		public List<float> HitTimesNT;
		public List<AnimationEvent> HitSignals;
		public float ShootTime { get; private set; }
		public Vector3 LocalShootPos { get; private set; }
		public Vector3 LocalShootDir { get; private set; }
		public float HumanDieFallTime { get; private set; }

		private Vector3[] localDieFallPos = new Vector3[2];

		private float score;
		public static PrefetchedSignal Null
		{
			get
			{
				if (s_null != null)
				{
					return s_null;
				}

				s_null = CreateNull();
				return s_null;
			}
		}

		public bool IsKnockable
		{
			get
			{
				if (HitCount == 1)
				{
					return HitSignal.HitSlashType() == SlashType.Slash;
				}

				return false;
			}
		}

		public float HitOrShootTime
		{
			get
			{
				float hitTime = HitTime;
				if (hitTime <= 0f)
				{
					hitTime = ShootTime;
				}

				return hitTime;
			}
		}

		public float Score
		{
			get
			{
				return score;
			}

			set
			{
				score = Mathf.Max(value, 0f);
			}
		}

		public bool IsAttackRangeValid
		{
			get
			{
				return AttackNearRange < AttackFarRange;
			}
		}

		private static PrefetchedSignal CreateNull()
		{
			PrefetchedSignal prefetchedSignal = new PrefetchedSignal("Base Layer.Null", 0, null, null, null, null);
			prefetchedSignal.Clip = new AnimationClip();
			return prefetchedSignal;
		}

		public float BackwardCancel(float ratio)
		{
			return backwardCancelA + (backwardCancelB - backwardCancelA) * ratio;
		}

		public float BackwardCancelNT(float ratio)
		{
			return Mathf.Min(FT2NT * (backwardCancelA + (backwardCancelB - backwardCancelA) * ratio), 1f);
		}

		public Vector3 WorldRootMoved(Transform t)
		{
			return t.TransformPoint(LocalRootMoved);
		}

		public Vector3 WorldDieFallPos(Transform t, int index)
		{
			int dieFallIndex = Mathf.Clamp(index, 0, 1);
			Vector3 position = t.position;
			Vector3 start = position;
			start.x = position.x;
			start.z = position.z;
			Vector3 end = t.TransformPoint(localDieFallPos[dieFallIndex]);
			end.y += 1f;
			float startY = position.y + 1f;
			Vector3 distanceStart = new Vector3(start.x, startY, start.z);
			float distance = Vector3.Distance(end, distanceStart);
			Vector3 result;
			if (!(distance < 0.3f))
			{
				Vector3 direction = (end - distanceStart).normalized;
				start.y = startY;
				RaycastHit hit;
				if (Physics.SphereCast(start, 0.1f, direction, out hit, distance, Layer.Mask.Border))
				{
					result = hit.point - direction;
				}
				else
				{
					result = end;
				}
			}
			else
			{
				result = distanceStart;
			}

			return FXZEx.ToXHZ(result);
		}

		public PrefetchedSignal(string stateName, int stateHash, GameObject bodyGO, AnimationClip bodyAnim, GameObject rideGO, AnimationClip rideAnim)
		{
			StateName = stateName;
			Clip = bodyAnim;
			StateHash = stateHash;
			ClipLength = 100f;
			isInternalNull = true;
			AnimationClip clip = Clip;
			if (clip)
			{
				ClipLength = bodyAnim.length;
				isInternalNull = Clip.name.Contains("Nul0AM");
				m_ClipEvents = Clip.events;
			}

			float clipLength = ClipLength;
			AttackFarRange = 15f;
			AttackNearRange = 2f;
			backwardCancelB = clipLength;
			TransitionDuration = 0.13333334f;
			FT2NT = 1f / clipLength;
			ForwardCancel = 0f;
			RushForwardCancel = 0f;
			backwardCancelA = clipLength;
			if (bodyGO)
			{
				Curves = GetPrefetchedCurve(clip);
				ImportFromSignals(m_ClipEvents);
			}

			if (StateHash == -1444953082)
			{
				WeaponStyle = WeaponStyle.Special;
			}
		}

		private PrefetchedCurve GetPrefetchedCurve(AnimationClip clip)
		{
			foreach (AnimationEvent animationEvent in m_ClipEvents)
			{
				if (animationEvent.functionName == "汎用Object" && animationEvent.stringParameter == "PC")
				{
					return animationEvent.objectReferenceParameter as PrefetchedCurve;
				}
			}

			return null;
		}

		private void ImportFromSignals(AnimationEvent[] events)
		{
			HitCount = 0;
			for (int i = 0; i < events.Length; i++)
			{
				AnimationEvent ev = events[i];
				string functionName = ev.functionName;
				if (functionName == null)
				{
					continue;
				}

				switch (functionName)
				{
					case "遷移時間":
						TransitionDuration = ev.floatParameter;
						break;
					case "前キャンセル":
						ForwardCancel = ev.time;
						if (RushForwardCancel == 0f)
						{
							RushForwardCancel = ev.time;
						}

						break;
					case "後キャン始":
						backwardCancelA = ev.time;
						break;
					case "後キャンセル":
						backwardCancelA = ev.time;
						backwardCancelB = ev.time;
						break;
					case "後キャン終":
						backwardCancelB = ev.time;
						break;
					case "Vec3":
					{
						Vector3 vec = Quantizer.FItoVec3(ev.floatParameter, ev.intParameter);
						switch (ev.stringParameter)
						{
							case "命中方向":
							case "HD":
								LocalHitDir = vec;
								break;
							case "SD":
							case "発射方向":
								LocalShootDir = vec;
								break;
							case "SP":
							case "発射位置":
								LocalShootPos = vec;
								break;
							case "HP":
							case "命中位置":
								LocalHitPos = vec;
								break;
							case "ルート移動後":
								LocalRootMoved = vec;
								break;
						}

						break;
					}

					case "魔法動作1":
						WeaponStyle = WeaponStyle.Magic;
						break;
					case "最終位置":
						LocalRootMoved = Quantizer.ItoFXZ(ev.intParameter);
						break;
					case "突進前キャン":
						RushForwardCancel = ev.time;
						break;
					case "命中":
						WeaponStyle = WeaponStyle.Hit;
						if (HitTimesNT == null)
						{
							HitTimesNT = new List<float>();
						}

						if (HitSignals == null)
						{
							HitSignals = new List<AnimationEvent>();
						}

						HitCount++;
						HitTimesNT.Add(ev.time * FT2NT);
						HitSignals.Add(ev);
						if (!ev.HitIsDummy())
						{
							HitSignal = ev;
							HitTime = ev.time;
						}

						break;
					case "死亡落下":
						if (HumanDieFallTime == 0f)
						{
							float time = ev.time;
							if (time == 0f)
							{
								time = ev.floatParameter;
							}

							HumanDieFallTime = time;
							if (ev.intParameter == 0)
							{
								Vector3 defaultPos = default(Vector3);
								defaultPos.z = -5.787f;
								localDieFallPos[1] = defaultPos;
								localDieFallPos[0] = defaultPos;
							}
							else
							{
								Vector3 dieFallPos = Quantizer.ItoFXZ(ev.intParameter);
								localDieFallPos[1] = dieFallPos;
								localDieFallPos[0] = dieFallPos;
							}
						}
						else
						{
							localDieFallPos[1] = Quantizer.ItoFXZ(ev.intParameter);
						}

						break;
					case "発射":
						WeaponStyle = WeaponStyle.Shoot;
						ShootTime = ev.time;
						if (HitTimesNT == null)
						{
							HitTimesNT = new List<float>();
						}

						if (HitSignals == null)
						{
							HitSignals = new List<AnimationEvent>();
						}

						HitTimesNT.Add(ev.time * FT2NT);
						HitSignals.Add(ev);
						break;
					case "攻撃可能範囲":
						AttackNearRange = ev.AttackNearRange();
						AttackFarRange = ev.AttackFarRange();
						break;
				}
			}
		}
	}
}
