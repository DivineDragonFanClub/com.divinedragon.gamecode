using System;
using System.Runtime.InteropServices;
using System.Text;
using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterEffect
	{
		private Character CP;
		private static Transform GetTransform(Character chr, AnimationEvent ev)
		{
			CharacterJoint joint = chr.Joint;
			string stringParameter = ev.stringParameter;
			Transform transform = joint[stringParameter];
			bool isNull = transform == null;
			return transform;
		}

		private static ParticleSystem GetParticle(Character chr, AnimationEvent ev)
		{
			ParticleSystem particleSystem = ev.objectReferenceParameter as ParticleSystem;
			if (particleSystem == null)
			{
				GameObject gameObject = ev.objectReferenceParameter as GameObject;
				if (gameObject)
				{
					particleSystem = gameObject.GetComponent<ParticleSystem>();
				}
			}

			bool isNull = particleSystem == null;
			return particleSystem;
		}

		public CharacterEffect(Character chr)
		{
			GameObject go;
			CP = chr;
			if (CP.Signal)
			{
				go = chr.gameObject;
				CP.Signal.Subjectパーティクル削除.Subscribe(delegate (Character c)
				{
					AnimationEvent playingEvent = c.PlayingEvent;
					if (playingEvent != null)
					{
						Transform transform = GetTransform(c, playingEvent);
						if (!(transform == null))
						{
							ParticleSystem particle = GetParticle(c, playingEvent);
							if (!(particle == null))
							{
								string name = particle.name;
								ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
								foreach (ParticleSystem particleSystem in componentsInChildren)
								{
									if (particleSystem.name.StartsWith(name))
									{
										particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
										return;
									}
								}

								InstanceCache instance = InstanceCache.Instance;
								if (!(instance == null))
								{
									Transform usedEffectRoot = instance.UsedEffectRoot;
									if (!(usedEffectRoot == null))
									{
										ParticleSystem[] componentsInChildren2 = usedEffectRoot.GetComponentsInChildren<ParticleSystem>();
										foreach (ParticleSystem particleSystem2 in componentsInChildren2)
										{
											if (particleSystem2.name.StartsWith(name))
											{
												particleSystem2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
												return;
											}
										}
									}
								}
							}
						}
					}
				}).AddTo(go);
				CP.Signal.Subjectパーティクル.Subscribe(delegate (Character c)
				{
					AnimationEvent ev = c.PlayingEvent;
					c.DoOnceOnLateUpdate(delegate
					{
						SignalEffect(CP, ev);
					}).AddTo(go);
				}).AddTo(go);
				CP.Signal.Subject命中パーティクル.Subscribe(delegate (Character c)
				{
					if (c.Phase.hitType.Any(Phase.HitType.Hit))
					{
						c.Signal.Subjectパーティクル.OnNext(c);
					}
				}).AddToWorldDisposer(go);
			}
		}

		public static void SignalEffect(Character chr, AnimationEvent ev)
		{
			if (chr == null)
			{
				return;
			}

			ParticleSystem particle = GetParticle(null, ev);
			if (particle == null)
			{
				return;
			}

			if (ev.stringParameter.IndexOf('&') > 0)
			{
				TR tr = chr.Joint.GetTR_AtoB(ev.stringParameter);
				GameObject gameObject = EffectHandle.Create(particle.gameObject, null, false);
				if (gameObject)
				{
					gameObject.transform.SetTR(tr);
				}

				return;
			}

			Transform transform = GetTransform(chr, ev);
			if (transform == null)
			{
				return;
			}

			GameObject gameObject2;
			switch (ev.intParameter)
			{
				case 0:
				case 2:
					gameObject2 = EffectHandle.Create(particle.gameObject, null, false);
					if (gameObject2)
					{
						gameObject2.transform.SetPositionAndRotation(transform.position, transform.rotation);
					}

					break;
				case 1:
					gameObject2 = EffectHandle.Create(particle.gameObject, transform, false);
					break;
				case 3:
					gameObject2 = EffectHandle.Create(particle.gameObject, null, false);
					if (gameObject2)
					{
						gameObject2.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
					}

					break;
				case 4:
				{
					gameObject2 = EffectHandle.Create(particle.gameObject, null, false);
					Vector3 position = transform.position;
					Vector4 vector = position.ToWideABCD();
					if (gameObject2)
					{
						Vector3 normal = Kaneko.LimitGroundNormal(vector);
						gameObject2.transform.SetPositionAndRotation(new Vector3(position.x, vector.w, position.z), Kaneko.QuaternionFromNormal(normal));
					}

					break;
				}

				case 5:
				{
					gameObject2 = EffectHandle.Create(particle.gameObject, null, false);
					Vector3 direction = chr.PlayingStore.HitSignal.HitSlashDir();
					Quaternion rotation = Quaternion.LookRotation(chr.transform.TransformDirection(direction));
					if (gameObject2)
					{
						gameObject2.transform.SetPositionAndRotation(transform.position, rotation);
					}

					break;
				}

				case 6:
				{
					gameObject2 = EffectHandle.Create(particle.gameObject, null, false);
					Vector3 position2 = transform.position;
					Vector4 vector2 = position2.ToWideABCD();
					if (gameObject2)
					{
						gameObject2.transform.SetPositionAndRotation(new Vector3(position2.x, vector2.w, position2.z), Quaternion.identity);
					}

					break;
				}

				default:
					gameObject2 = null;
					break;
			}

			bool isNull = gameObject2 == null;
		}

		public GameObject Create(GameObject prefab, [Optional] Transform parent)
		{
			GameObject gameObject = null;
			if (!(prefab == null))
			{
				gameObject = EffectHandle.Create(prefab, parent, false);
				if (gameObject)
				{
					EmittersConstraint componentInChildren = gameObject.GetComponentInChildren<EmittersConstraint>();
					if (componentInChildren != null)
					{
						componentInChildren.Remap(CP);
					}
				}
			}

			return gameObject;
		}

		public void CreateHit(in TR tr, SlashType slashType, int effectLevel)
		{
			string hitEffectName = GetHitEffectName(slashType, effectLevel);
			if (hitEffectName.IsNotNull())
			{
				EffectCatalog.Create(hitEffectName, tr.position, tr.forward);
			}
		}

		public void CreatePairingHit(GameObject prefab, in TR tr)
		{
			GameObject gameObject = EffectHandle.Create(prefab, null, false);
			if (gameObject)
			{
				gameObject.transform.SetTR(tr);
			}
		}

		private string GetHitEffectName(SlashType slashType, int level)
		{
			string[] array = new string[3]
			{
				"Hit_Slash_",
				"Hit_Sting_",
				"Hit_Blow_"
			};
			string[] array2 = new string[3]
			{
				"00",
				"01",
				"02"
			};
			StringBuilder stringBuilder = new StringBuilder();
			if ((uint)slashType < 3u)
			{
				stringBuilder.Append(array[(int)slashType]);
				if ((uint)level < 3u)
				{
					stringBuilder.Append(array2[level]);
					return stringBuilder.ToString();
				}
			}

			return "";
		}

		public void CreateGuard()
		{
			Observable.TimerFrame(0).Subscribe(delegate
			{
				PrivateEffectCatalog privateEffectCatalog = CP.Builder.PrivateEffectCatalog;
				if (privateEffectCatalog && privateEffectCatalog.GuardEffectPrefab)
				{
					TR tr = CP.Joint.GetTR_AtoB(privateEffectCatalog.GuardEffectNodeName);
					CP.Effect.Create(privateEffectCatalog.GuardEffectPrefab).transform.SetTR(tr);
				}
				else
				{
					Vector3 c_spine2_jnt_position = CP.Joint.c_spine2_jnt_position;
					Character enemy = CP.Enemy;
					Vector3 vector = (((object)enemy == null) ? Vector3.zero : enemy.Joint.c_spine2_jnt_position);
					EffectCatalog.Create("Hit_Guard_Weapon_00", c_spine2_jnt_position, vector - c_spine2_jnt_position);
					CP.Sound.Play("Damage_N");
				}
			});
		}

		public void CreateParry()
		{
			Vector3 c_spine2_jnt_position = CP.Joint.c_spine2_jnt_position;
			Character enemy = CP.Enemy;
			Vector3 vector = (((object)enemy == null) ? Vector3.zero : enemy.Joint.c_spine2_jnt_position);
			EffectCatalog.Create("Hit_Special_Parry_00", c_spine2_jnt_position, vector - c_spine2_jnt_position);
			CP.Sound.Play("Parry");
		}

		public void CreateEfficacyHit()
		{
			Vector3 c_spine2_jnt_position = CP.Joint.c_spine2_jnt_position;
			Character enemy = CP.Enemy;
			Vector3 vector = (((object)enemy == null) ? Vector3.zero : enemy.Joint.c_spine2_jnt_position);
			EffectCatalog.Create("Hit_Special_01", c_spine2_jnt_position, vector - c_spine2_jnt_position);
		}

		public void CreateBreak()
		{
			EffectCatalog.Create("Hit_Special_Break_00", CP.Joint.c_spine2_jnt_position);
			CombatWorld.Instance.Timespace.MultiplyToWorldTimeScale(0.6f, 0.7f);
		}

		public void CreateSmash()
		{
			EffectCatalog.Create("Hit_Special_Smash_00", CP.Joint.c_spine2_jnt_position);
		}
	}
}
