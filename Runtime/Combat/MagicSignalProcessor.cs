using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class MagicSignalProcessor : MonoBehaviour
	{
		private Character CP;
		private MagicFlying m_FlyingObject;
		private CharacterNodeConstraint m_CachedNodeConstraint;
		private Phase m_Phase;
		private float m_DecayTime;
		private bool m_IsFocusEnemyPassed;
		private bool m_bReached;
		public Magic Magic { get; private set; }

		private MagicSignalTimeline TL開始時処理;
		private MagicSignalTimeline TL魔法動作1処理;
		private MagicSignalTimeline TL魔法動作2処理;
		private MagicSignalTimeline TL魔法動作3処理;
		private MagicSignalTimeline TLヒット時処理;
		private MagicSignalTimeline TLミス時処理;
		private MagicSignalTimeline TLガード時処理;
		private MagicSignalTimeline TLパリィ時処理;
		private MagicSignalTimeline TL衝突時処理;
		private MagicSignalTimeline TL自然消滅処理;
		private MagicSignalTimeline TL打撃命中処理;
		private List<GameObject> m_ManagedObjects;
		private List<GameObject> m_DeletedObjects;
		private int m_KnockoffAttackHash;
		public void OnEnterAttack(Character owner, Magic catalog, float worldHitTime)
		{
			CP = owner;
			m_Phase = CP.Phase;
			Magic = catalog;
			if ((int)CP.WeaponStyle == 1)
			{
				OnEnterMagicSwordHit(owner, catalog);
				return;
			}

			TL開始時処理 = new MagicSignalTimeline(Magic.Track開始時処理);
			TL魔法動作1処理 = new MagicSignalTimeline(Magic.Track魔法動作1処理);
			TL魔法動作2処理 = new MagicSignalTimeline(Magic.Track魔法動作2処理);
			TL魔法動作3処理 = new MagicSignalTimeline(Magic.Track魔法動作3処理);
			TLヒット時処理 = new MagicSignalTimeline(Magic.Trackヒット時処理);
			TLミス時処理 = new MagicSignalTimeline(Magic.Trackミス時処理);
			TLガード時処理 = new MagicSignalTimeline(Magic.Trackガード時処理);
			TLパリィ時処理 = new MagicSignalTimeline(Magic.Trackパリィ時処理);
			TL衝突時処理 = new MagicSignalTimeline(Magic.Track衝突時処理);
			TL自然消滅処理 = new MagicSignalTimeline(Magic.Track自然消滅処理);
			TL打撃命中処理 = new MagicSignalTimeline(Magic.Track打撃命中処理);
			m_FlyingObject = GetComponent<MagicFlying>();
			TL開始時処理.Start();
			UniRx.DisposableExtensions.AddTo(UniRx.ObservableExtensions.Subscribe(UniRx.Observable.FirstOrDefault(CP.Signal.Subject魔法動作1), _ =>
			{
				if (RuntimeAnimUtil.IsAttack(CP.PlayingHash))
				{
					TL魔法動作1処理.Start();
				}
			}), gameObject);
			UniRx.DisposableExtensions.AddTo(UniRx.ObservableExtensions.Subscribe(UniRx.Observable.FirstOrDefault(CP.Signal.Subject魔法動作2), _ =>
			{
				if (RuntimeAnimUtil.IsAttack(CP.PlayingHash))
				{
					TL魔法動作2処理.Start();
				}
			}), gameObject);
			UniRx.DisposableExtensions.AddTo(UniRx.ObservableExtensions.Subscribe(UniRx.Observable.FirstOrDefault(CP.Signal.Subject魔法動作3), _ =>
			{
				if (RuntimeAnimUtil.IsAttack(CP.PlayingHash))
				{
					TL魔法動作3処理.Start();
				}
			}), gameObject);
			RegisterObservers(worldHitTime);
		}

		private void RegisterObservers(float worldHitTime)
		{
			float delay = worldHitTime - CombatTimespace.Time;
			Magic.MakeAvoidObserver(CP, delay);
			float flyingTime = Magic.FlyingTime;
			Kaneko.DoLater(delay + flyingTime * -0.4f, () => CallOnFocusEnemy()).AddToWorldDisposer(gameObject);
			m_bReached = false;
			Character grandew = CP.Grandew;
			if (grandew && m_Phase.hitType.Any((Phase.HitType)0x10c))
			{
				System.IObservable<Character> first = UniRx.Observable.FirstOrDefault(grandew.Observable.OnImpactAdjusted);
				UniRx.ObservableExtensions.Subscribe(first, _ => HitProcess());
				grandew.Timespace.SetImpactAdjust(worldHitTime);
			}

			Kaneko.DoLater(delay, HitProcess).AddToWorldDisposer(gameObject);
		}

		public void HitProcess()
		{
			if (!(CP == null) && !m_bReached)
			{
				m_bReached = true;
				CallOnFocusEnemy();
				CP.Signal.命中(null);
				m_DecayTime = 0f;
				Phase.HitType hitType = m_Phase.hitType;
				MagicSignalTimeline timeline;
				if (hitType.Any(Phase.HitType.Hit))
				{
					timeline = TLヒット時処理;
				}
				else if (hitType.Any(Phase.HitType.Miss))
				{
					timeline = TLミス時処理;
				}
				else if (hitType.Any(Phase.HitType.Guard系))
				{
					timeline = TLガード時処理;
				}
				else
				{
					if (!hitType.Any(Phase.HitType.Knockoff))
					{
						return;
					}

					timeline = TLパリィ時処理;
				}

				if (timeline.Time < 0f)
				{
					timeline.Start();
				}
			}
		}

		private void LateUpdate()
		{
			UpdateTimeline(TL開始時処理);
			UpdateTimeline(TL魔法動作1処理);
			UpdateTimeline(TL魔法動作2処理);
			UpdateTimeline(TL魔法動作3処理);
			UpdateTimeline(TLヒット時処理);
			UpdateTimeline(TLミス時処理);
			UpdateTimeline(TLガード時処理);
			UpdateTimeline(TLパリィ時処理);
			UpdateTimeline(TL衝突時処理);
			UpdateTimeline(TL自然消滅処理);
			UpdateTimeline(TL打撃命中処理);
			if (0f <= m_DecayTime)
			{
				if (m_DecayTime <= Magic.BulletSettings.DecayFrame * 0.016666668f)
				{
					m_DecayTime += CP.Timespace.DeltaTime;
					if (Magic.BulletSettings.DecayFrame * 0.016666668f <= m_DecayTime)
					{
						TL自然消滅処理.Start();
						TL衝突時処理.Stop();
					}

					Vector3 position = m_FlyingObject.transform.position;
					float height = FXZEx.SampleHeight(position);
					if (position.y < height)
					{
						TL衝突時処理.Start();
						TL自然消滅処理.Stop();
						m_DecayTime = 3.4028235e+38f;
					}
				}
				else if (transform.childCount == 0 && TL衝突時処理.Track.EndTime < TL衝突時処理.Time && TL自然消滅処理.Track.EndTime < TL自然消滅処理.Time)
				{
					Kaneko.Destroy(gameObject);
					return;
				}
			}
		}

		private void OnDestroy()
		{
			if (m_ManagedObjects == null)
			{
				return;
			}

			for (int i = m_ManagedObjects.Count - 1; i >= 0; i--)
			{
				Kaneko.Destroy(m_ManagedObjects[i]);
			}

			m_ManagedObjects.Clear();
		}

		public void OnEnterMagicSwordHit(Character owner, Magic catalog)
		{
			CP = owner;
			Magic = catalog;
			TL打撃命中処理 = new MagicSignalTimeline(Magic.Track打撃命中処理);
			TL開始時処理 = new MagicSignalTimeline(Magic.Track開始時処理);
			if (TL開始時処理.Time < 0f)
			{
				TL開始時処理.Start();
			}
		}

		public void OnHitMagicSwordHit()
		{
			MagicSignalTimeline timeline = TL打撃命中処理;
			if (timeline != null)
			{
				if (timeline.Time < 0f)
				{
					timeline.Start();
				}

				UpdateTimeline(timeline);
			}
		}

		public GameObject GetIceRockSkippedPrefab仕方なく()
		{
			if (TL打撃命中処理 != null && TL打撃命中処理.Track != null)
			{
				List<MagicSignal> signals = TL打撃命中処理.Track.Signals;
				if (!Kaneko.IsNull(signals))
				{
					foreach (MagicSignal signal in signals)
					{
						if (signal.prefab)
						{
							return signal.prefab;
						}
					}

					return null;
				}
			}

			return null;
		}

		private void UpdateTimeline(MagicSignalTimeline timeline)
		{
			if (timeline == null)
			{
				return;
			}

			float dt = CP.Timespace.DeltaTime;
			timeline.Advance(dt);
			float prevTime = timeline.PrevTime;
			float time = timeline.Time;
			foreach (MagicSignal ev in timeline.Track.Signals)
			{
				float t = ev.frame / 60f;
				if (!(prevTime <= t && t < time))
				{
					continue;
				}

				switch (ev.command)
				{
					case MagicCommand.エフェ生成:
						CmdCreate(ev, false);
						break;
					case MagicCommand.エフェ削除:
						CmdDelete(ev);
						break;
					case MagicCommand.魔弾発射:
						CmdShoot(ev);
						break;
					case MagicCommand.魔弾衝突:
						m_FlyingObject.SetPositionToEnd_IfUnShoot(Magic.TargetPosition);
						if (TL衝突時処理.Time < 0f)
						{
							TL衝突時処理.Start();
						}

						TL自然消滅処理.Stop();
						m_DecayTime = float.MaxValue;
						break;
					case MagicCommand.魔弾停止:
						m_FlyingObject.Stop();
						break;
					case MagicCommand.目標変更:
						CmdChangeTarget(ev);
						break;
					case MagicCommand.サウンド:
						CmdSound(ev);
						break;
					case MagicCommand.カメラ:
						CmdCamera(ev);
						break;
					case MagicCommand.カメラ戻す:
						CmdCameraResume(ev);
						break;
					case MagicCommand.ラジブラー:
						CmdRadialBlur(ev);
						break;
					case MagicCommand.背景暗さ:
						CmdBGBrightness(ev);
						break;
					case MagicCommand.ノード移動:
					{
						Character character = CP;
						if (character == null)
						{
							return;
						}

						Transform node = character.Joint[ev.stringParameter];
						if (node == null)
						{
							return;
						}

						Vector3 offset = Quantizer.FItoVec3(ev.floatParameter, ev.intParameter);
						if (offset.z == 0f && offset.y < -99f && offset.x == 0f)
						{
							Vector3 center = CombatWorld.Instance.Record.Calculator.Info.GetSide(App.BattleSide.Type.Defense).GetCenterPosition();
							Vector3 local = character.transform.worldToLocalMatrix.MultiplyPoint(center);
							offset = new Vector3(local.x, 0f, local.z);
							if (offset.sqrMagnitude < 25f)
							{
								if (Kaneko.IsZero(offset))
								{
									offset = new Vector3(0f, 0f, 5f);
								}
								else
								{
									offset = offset.normalized * 5f;
								}
							}
						}

						CharacterNodeConstraint constraint = transform.GetComponentInParent<CharacterNodeConstraint>();
						if (constraint)
						{
							constraint.SetNodeOffset(node, offset);
						}

						break;
					}

					case MagicCommand.新エフェ生成:
						CmdCreate(ev, true);
						break;
				}
			}
		}

		private void CmdCreate(MagicSignal ev, bool uncached = false)
		{
			if (ev != null && !(ev.prefab == null) && !m_DeletedObjects.Contains(ev.prefab))
			{
				System.IDisposable disposable = Kaneko.DoOnceOnLateUpdate(CP, () => CmdCreateImpl(ev, uncached));
				UniRx.DisposableExtensions.AddTo<System.IDisposable>(disposable, gameObject);
			}
		}

		private void CmdCreateImpl(MagicSignal ev, bool uncached)
		{
			Vector3 startPos = default(Vector3);
			Vector3 endPos = default(Vector3);
			GameObject item = CmdCreateGO(ev, uncached);
			MagicSub sub = item.GetComponent<MagicSub>();
			if (sub)
			{
				startPos = Magic.InitialStartPos;
				endPos = Magic.InitialEndPos;
				sub.Setup(CP, in startPos, in endPos);
			}

			m_ManagedObjects.Add(item);
		}

		private GameObject CmdCreateGO(MagicSignal ev, bool uncached)
		{
			TR tr = default;
			Transform parent;
			if (Kaneko.IsNull(ev.parentName))
			{
				parent = m_FlyingObject.transform;
			}
			else
			{
				if (ev.parentName.IndexOf('&') > 0)
				{
					tr = CP.Joint.GetTR_AtoB(ev.parentName);
					GameObject attached = EffectHandle.Create(ev.prefab, null, false);
					TREx.SetTR(attached.transform, tr);
					return attached;
				}

				if (ev.parentName.IndexOf('|') > 0)
				{
					string[] parts = ev.parentName.Split(new char[] { '|' });
					if (parts.Length == 2)
					{
						parent = CP.Joint[parts[0]];
						if (parent == null)
						{
							parent = CP.Joint[parts[1]];
						}
					}
					else
					{
						parent = CP.transform;
					}
				}
				else
				{
					parent = CP.Joint[ev.parentName];
				}
			}

			GameObject go = null;
			Transform target;
			Vector3 position;
			Quaternion rotation;
			switch (ev.connect)
			{
				case ParticleConnect.未設定:
				case ParticleConnect.の姿勢:
					go = EffectHandle.Create(ev.prefab, null, uncached);
					target = go.transform;
					position = parent.position;
					rotation = parent.rotation;
					break;
				case ParticleConnect.に接続:
					go = EffectHandle.Create(ev.prefab, parent, uncached);
					return go;
				case ParticleConnect.の位置:
					go = EffectHandle.Create(ev.prefab, null, uncached);
					target = go.transform;
					position = parent.position;
					rotation = Quaternion.identity;
					break;
				case ParticleConnect.の地面:
				{
					go = EffectHandle.Create(ev.prefab, null, uncached);
					Vector4 abcd = FXZEx.ToWideABCD(parent.position);
					position = new Vector3(parent.position.x, abcd.w, parent.position.z);
					Vector3 normal = Kaneko.LimitGroundNormal(abcd);
					rotation = Kaneko.QuaternionFromNormal(in normal);
					target = go.transform;
					break;
				}

				case ParticleConnect.の地面水平:
				{
					go = EffectHandle.Create(ev.prefab, null, uncached);
					Vector4 abcd = FXZEx.ToABCD(parent.position);
					position = new Vector3(parent.position.x, abcd.w, parent.position.z);
					target = go.transform;
					rotation = Quaternion.identity;
					break;
				}

				default:
					return go;
			}

			target.SetPositionAndRotation(position, rotation);
			return go;
		}

		private void CmdDelete(MagicSignal ev)
		{
			if (!(ev.prefab == null))
			{
				m_DeletedObjects.Add(ev.prefab);
				string prefabName = ev.prefab.name;
				foreach (GameObject go in m_ManagedObjects)
				{
					if (go == null)
					{
						continue;
					}

					if (!go.name.StartsWith(prefabName))
					{
						continue;
					}

					EffectHandle handle = go.GetComponent<EffectHandle>();
					if (!(handle == null))
					{
						float time = ev.floatParameter;
						if (0f <= time)
						{
							if (time == 0f)
							{
								handle.StopAndClear();
							}
							else
							{
								handle.Stop();
								ParticleFadeoutComponent fade = go.GetComponent<ParticleFadeoutComponent>();
								if (!(fade == null))
								{
									fade.SetLife(time);
								}
							}
						}
						else
						{
							handle.Stop();
						}
					}

					break;
				}
			}
		}

		private void CmdShoot(MagicSignal ev)
		{
			if (m_CachedNodeConstraint == null)
			{
				if (CP)
				{
					m_CachedNodeConstraint = CP.Builder.Body.GetComponent<CharacterNodeConstraint>();
				}
			}

			if (m_CachedNodeConstraint)
			{
				m_CachedNodeConstraint.LateUpdate();
			}

			Vector3 endPos;
			if (m_KnockoffAttackHash == 0)
			{
				endPos = Magic.TargetPosition;
			}
			else
			{
				Character enemy = CP.Enemy;
				endPos = enemy.transform.TransformPoint(enemy.Prefetched[m_KnockoffAttackHash].LocalHitPos);
			}

			MagicFlying flying = m_FlyingObject;
			flying.transform.SetParent(CombatWorld.Instance?.transform, true);
			float arrivalTime;
			if (Magic.BulletSettings.ArrivalType == MagicArrivalType.Flying)
			{
				arrivalTime = Magic.WorldHitTime - CombatTimespace.Time;
			}
			else
			{
				arrivalTime = 0f;
			}

			Vector3 startPos = flying.transform.position;
			flying.Shoot(startPos, endPos, arrivalTime);
		}

		private void CmdCollideFlying(MagicSignal ev)
		{
			MagicFlying flyingObject = m_FlyingObject;
			Vector3 targetPosition = Magic.TargetPosition;
			flyingObject.SetPositionToEnd_IfUnShoot(targetPosition);
			TL衝突時処理.Start();
			TL自然消滅処理.Stop();
			m_DecayTime = float.MaxValue;
		}

		private void CmdStopFlying(MagicSignal ev)
		{
			m_FlyingObject.Stop();
		}

		private void CmdChangeTarget(MagicSignal ev)
		{
			Character enemy = CP.Enemy;
			Vector3 direction = enemy.transform.TransformDirection(enemy.PlayingStore.LocalHitDir);
			if (0.01f <= direction.z * direction.z + direction.x * direction.x + direction.y * direction.y)
			{
				m_FlyingObject.ChangeStartEndPos(m_FlyingObject.transform.position, direction + direction + m_FlyingObject.transform.position);
			}
		}

		private void CmdSound(MagicSignal ev)
		{
			UnityEngine.Transform target;
			if (!string.IsNullOrEmpty(ev.parentName))
			{
				target = CP.Joint[ev.parentName];
			}
			else if (m_FlyingObject)
			{
				target = m_FlyingObject.transform;
			}
			else
			{
				target = CP.Enemy.transform;
			}

			if (target == null)
			{
				target = CP.transform;
			}

			App.GameSound.PostEvent(ev.stringParameter, target.gameObject);
		}

		private void CmdCutChange(MagicSignal ev)
		{
		}

		private void CallOnFocusEnemy()
		{
			if (!m_IsFocusEnemyPassed && CP)
			{
				m_IsFocusEnemyPassed = true;
				CP.Observable.OnFocusEnemy.OnNext(UniRx.Unit.Default);
			}
		}

		private void CmdCamera(MagicSignal ev)
		{
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.intParameter = ev.intParameter;
			animationEvent.stringParameter = ev.stringParameter;
			CP.PlayingEvent = animationEvent;
			CP.Signal.Subjectカメラ.OnNext(CP);
		}

		private void CmdCameraResume(MagicSignal ev)
		{
			CP.Signal.Subjectカメラ戻す.OnNext(null);
		}

		private void CmdRadialBlur(MagicSignal ev)
		{
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.floatParameter = ev.floatParameter;
			CP.PlayingEvent = animationEvent;
			CP.Signal.Subjectラジアルブラー.OnNext(CP);
		}

		private void CmdBGBrightness(MagicSignal ev)
		{
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.floatParameter = ev.floatParameter;
			CP.PlayingEvent = animationEvent;
			CP.Signal.Subject背景暗さ.OnNext(CP);
		}

		public MagicSignalProcessor()
		{
			m_DecayTime = -1f;
			m_ManagedObjects = new List<GameObject>(8);
			m_DeletedObjects = new List<GameObject>(8);
		}
	}
}
