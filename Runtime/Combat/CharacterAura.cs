using System;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterAura : MonoBehaviour
	{
		private GameObject m_AppearEffect;
		private GameObject m_DisappearEffect;
		[Header("紋章士の出現時間（秒）")]
		[Range(0f, 1f)]
		public float AppearDuration = 0.13333334f;
		[Header("紋章士の消滅時間（秒）")]
		[Range(0f, 1f)]
		public float DisappearDuration = 0.13333334f;
		private Character _cp;
		private IDisposable m_FadeDisposable;
		private bool m_IsAppear;
		private float m_DisappearDelayTime;
		public FXZ LastDisappearPosition { get; private set; }

		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		private Iron19CharacterFader fader
		{
			get
			{
				return CP.DitherFade;
			}
		}

		public bool IsVisible
		{
			get
			{
				return m_IsAppear;
			}
		}

		private void Start()
		{
			CP.CallOnSetupDone(delegate
			{
				MyStart();
			});
		}

		private void MyStart()
		{
			PrivateEffectCatalog privateEffectCatalog = CP.Builder.PrivateEffectCatalog;
			if (!(privateEffectCatalog == null))
			{
				m_AppearEffect = privateEffectCatalog.AppearEffect;
				m_DisappearEffect = privateEffectCatalog.DisappearEffect;
				m_IsAppear = true;
			}
		}

		public void SetAppear(bool visible)
		{
			if (m_FadeDisposable != null)
			{
				m_FadeDisposable.Dispose();
				m_FadeDisposable = null;
			}

			m_DisappearDelayTime = 0f;
			m_IsAppear = visible;
			CharacterBuilder builder = CP.Builder;
			if (builder.IsVisible != visible)
			{
				builder.SetVisibleForced(visible);
			}

			Iron19CharacterSuperEngage materialEngage = CP.MaterialEngage;
			if ((object)materialEngage != null)
			{
				materialEngage.SetSuperEngage(true);
			}

			CP.DitherFade.SetFadeAlpha(visible ? 1f : 0f);
		}

		public void Appear(bool isEndOfCombat = false)
		{
			m_DisappearDelayTime = 0f;
			if (!m_IsAppear)
			{
				m_IsAppear = true;
				PlayTriggerEffect(m_AppearEffect);
				CharacterBuilder builder = CP.Builder;
				if (!builder.IsVisible)
				{
					builder.SetVisibleForced(true);
				}

				if (m_FadeDisposable != null)
				{
					m_FadeDisposable.Dispose();
				}

				m_FadeDisposable = Kaneko.ManualTween(null, AppearDuration, (float progress) =>
				{
					if (fader)
					{
						fader.SetFadeAlpha(progress);
					}

					return true;
				});
			}
		}

		private void RelocateToSpace()
		{
			Character cp = CP;
			Character master = CP.Master;
			if (cp == null || master == null)
			{
				return;
			}

			Vector3 origin = cp.transform.position;
			Vector3 candidate = origin;
			Vector3 masterPosition = master.transform.position;
			for (int i = 0; i < 50; i++)
			{
				if (FXZ.SqrDistance(masterPosition, candidate) > 1.44f && !Physics.CheckSphere(candidate, 1f, Layer.Mask.Border))
				{
					cp.Move.WarpTo(candidate);
					return;
				}

				Vector2 insideUnitCircle = App.Random.Combat.insideUnitCircle;
				float scale = (float)i * 0.2f + 1f;
				candidate.x = origin.x + scale * insideUnitCircle.x;
				candidate.z = origin.z + scale * insideUnitCircle.y;
			}
		}

		private void RelocateForCombatEnd()
		{
			Character cp = CP;
			Character master = CP.Master;
			if (cp == null || master == null)
			{
				return;
			}

			Vector3 position = cp.transform.position;
			Vector3 masterPosition = master.transform.position;
			if (position.y < masterPosition.y)
			{
				cp.GroundLevel = masterPosition.y;
				cp.Move.WarpTo(position);
			}
		}

		public void Disappear(float delayTime = 0f, bool silent = false)
		{
			if (!m_IsAppear)
			{
				return;
			}

			if (delayTime > 0f)
			{
				m_DisappearDelayTime = delayTime;
				return;
			}

			m_IsAppear = false;
			LastDisappearPosition = CP.Pos2D;
			if (!silent)
			{
				PlayTriggerEffect(m_DisappearEffect);
				if (m_FadeDisposable != null)
				{
					m_FadeDisposable.Dispose();
				}

				m_FadeDisposable = Kaneko.ManualTween(null, DisappearDuration, (float progress) =>
				{
					if (fader)
					{
						fader.SetFadeAlpha(1f - progress);
					}

					if (progress >= 1f)
					{
						CharacterBuilder builder2 = CP.Builder;
						if (builder2.IsVisible)
						{
							builder2.SetVisibleForced(false);
						}
					}

					return true;
				});
			}
			else
			{
				CP.DitherFade.SetFadeAlpha(0f);
				CharacterBuilder builder = CP.Builder;
				if (builder.IsVisible)
				{
					builder.SetVisibleForced(false);
				}
			}
		}

		private void PlayTriggerEffect(GameObject fx)
		{
			if (fx == null)
			{
				return;
			}

			GameObject gameObject = CP.Effect.Create(fx);
			if (gameObject == null)
			{
				return;
			}

			Vector3 position = CP.Joint.c_hip_jnt.position;
			gameObject.transform.position = new Vector3(position.x, position.y - 1f, position.z);
			Transform c_ride_loc = CP.Joint.c_ride_loc;
			if ((bool)c_ride_loc)
			{
				GameObject gameObject2 = CP.Effect.Create(fx);
				if (!(gameObject2 == null))
				{
					Vector3 position2 = CP.Joint.c_ride_loc.position;
					gameObject2.transform.position = new Vector3(position2.x, position2.y - 1f, position2.z);
				}
			}
		}

		private void Update()
		{
			float num = m_DisappearDelayTime;
			if (0f < num)
			{
				num -= CP.Timespace.DeltaTime;
				m_DisappearDelayTime = num;
				if (num <= 0f)
				{
					m_DisappearDelayTime = 0f;
					Disappear();
				}
			}
		}

		public CharacterAura()
		{
		}
	}
}
