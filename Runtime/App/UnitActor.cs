using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	[ExecuteInEditMode]
	public abstract class UnitActor : MonoBehaviour
	{

		[Flags]
		public enum Status
		{
			Stasis = 1,
			Active = 2,
			Moved = 4,
			Reload = 8,
			GodIn = 0x10,
			GodOut = 0x20,
			PassHeight = 0x40,
			HasEffect = 0x80
		}

		public class StatusField : BitFieldTemplate32<Status>
		{
			protected override int ToInt(Status value)
			{
				return (int)value;
			}

			public StatusField()
			{
				;
			}
		}

		private GameObject m_Models;
		private UnitModel m_UnitModel;
		private UnitModel m_GodModel;
		private GameObject m_Effect;
		private Unit m_Unit;
		private StatusField m_Status;
		private BindHolder m_Binder;
		private Vector3 m_Position;
		private InterpolatorRotation m_Rotation;
		private Quaternion m_SlopeRotation;
		private Vector3 m_SlopeOffset;
		private InterpolatorVector3 m_Moving;
		private const int SHAKE_COUNT = 16;
		private int m_ShakeCount;
		private float m_ShakeScale;
		private Vector3 m_ShakeOffset;
		public Unit Unit
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Unit;
			}

			set
			{
				m_Unit = value;
			}
		}

		public Vector3 Position
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Position;
			}

			set
			{
				m_Position = value;
				CommitPosition();
			}
		}

		public Vector3 Direction
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				Quaternion rotation = Quaternion.AngleAxis(m_Rotation.Goal, new UnityEngine.Vector3(0f, 1f, 0f));
				return rotation * new UnityEngine.Vector3(0f, 0f, 1f);
			}
		}

		public static AssetTable.Modes GetAssetMode()
		{
			if (SingletonClass<GameUserData>.Instance.Sequence != (GameUserData.Sequences)6)
			{
				return (AssetTable.Modes)1;
			}

			return (AssetTable.Modes)3;
		}

		private static GodUnit GetGodUnit(Unit unit)
		{
			if (unit == null)
			{
				return null;
			}

			GodUnit godLink = unit.GodUnit;
			if (godLink == null && unit.ActualGodUnit == null)
			{
				return null;
			}

			if (unit.GetStatus().Test(Unit.Status.Engaging))
			{
				return null;
			}

			if (godLink == null)
			{
				return unit.ActualGodUnit;
			}

			return godLink;
		}

		private static Unit GetHauntUnit(Unit unit)
		{
			if (unit != null)
			{
				if (unit.ActualGodUnit == null)
				{
					return null;
				}

				if (unit.GetStatus().Test(Unit.Status.Engaging))
				{
					var god = unit.ActualGodUnit;
					Unit parent = god.Parent;
					var data = god.Data;
					if (parent != null && parent.GetStatus().Test(Unit.Status.Engaging))
					{
						data = data.MainData;
					}

					return data.GetEngageHauntUnit();
				}
			}

			return null;
		}

		private void TryCreateUnitModel()
		{
			if (m_UnitModel == null)
			{
				m_UnitModel = UnitModel.Create("UnitModel", m_Unit, null, m_Models);
			}
		}

		private void TryCreateGodUnitModel(bool reverse)
		{
			if (m_GodModel == null)
			{
				m_GodModel = UnitModel.Create("GodModel", m_Unit, m_Unit.GodUnit, m_Models);
				m_GodModel.GodOut(0f);
			}

			if (m_GodModel != null)
			{
				m_GodModel.transform.localPosition = new UnityEngine.Vector3(reverse ? 1.25f : -1.25f, 0f, -1.25f);
			}
		}

		public bool LoadAsync(params string[] conditions)
		{
			AssetTable.Modes mode = GetAssetMode();
			Unit unit = m_Unit;
			GodUnit godUnit = null;
			bool result;
			if (unit == null)
			{
				unit = GetHauntUnit(null);
				if (m_UnitModel != null)
				{
					Ut.DestroyGameObject(ref m_UnitModel);
				}

				result = false;
			}
			else
			{
				godUnit = GetGodUnit(unit);
				unit = GetHauntUnit(m_Unit);
				TryCreateUnitModel();
				AssetTable.Shared.Setup(mode, m_Unit, m_Unit.ItemList.GetEquipped(), conditions);
				result = m_UnitModel.LoadAsync(AssetTable.Shared);
				AssetTable.Shared.Clear();
			}

			if (godUnit == null)
			{
				if (unit == null)
				{
					if (m_GodModel != null)
					{
						Ut.DestroyGameObject(ref m_GodModel);
					}

					PlayAnim(GetIdleAnim(), UnitAnim.Times.Normal);
					return result;
				}

				TryCreateGodUnitModel(true);
				AssetTable.Shared.Setup(mode, unit, unit.ItemList.GetEquipped(), conditions);
			}
			else
			{
				TryCreateGodUnitModel(false);
				GodData godData = godUnit.Data;
				if (godData != null && godUnit.Parent != null)
				{
					godData = godUnit.Data;
					if (godUnit.Parent.CheckStatus(Unit.Status.Engaging))
					{
						godData = godData.MainData;
					}
				}

				AssetTable.Shared.Setup(mode, godData, godUnit.IsDarkness, conditions);
			}

			result |= m_GodModel.LoadAsync(AssetTable.Shared);
			AssetTable.Shared.Clear();
			PlayAnim(GetIdleAnim(), UnitAnim.Times.Normal);
			return result;
		}

		public void Unload()
		{
			Ut.DestroyGameObject<UnitModel>(ref m_UnitModel);
			Ut.DestroyGameObject<UnitModel>(ref m_GodModel);
		}

		public void Awake()
		{
			m_Models = Ut.FindChildGameObject(gameObject, "Models");
		}

		public void PreTick()
		{
			UpdateStatus();
			UpdateMoving();
			UpdateShake();
			UpdateRotate();
			UpdateEffect();
			if ((object)m_UnitModel != null)
			{
				m_UnitModel.PreTick();
			}

			if ((object)m_GodModel != null)
			{
				m_GodModel.PreTick();
			}
		}

		public void PostTick()
		{
			if ((object)m_UnitModel != null)
			{
				m_UnitModel.PostTick();
			}

			if ((object)m_GodModel != null)
			{
				m_GodModel.PostTick();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void UpdateEffect()
		{
			EffectData effect = null;
			SkillArray maskSkill = m_Unit.MaskSkill;
			if (SkillData.GazeDiagonallySkill != null && maskSkill.Test(SkillData.GazeDiagonallySkill))
			{
				if (m_Status.Test(Status.HasEffect))
				{
					return;
				}

				if (!StructData<EffectData>.TryGet("スキルコマンド_G2", out effect))
				{
					return;
				}

				m_Effect = effect.PlayBmap(gameObject).SetEndless(true);
				m_Status.Set(Status.HasEffect);
			}
			else
			{
				if (m_Status.Not(Status.HasEffect))
				{
					return;
				}

				Ut.DestroyGameObject(m_Effect);
				m_Effect = null;
				m_Status.Clear(Status.HasEffect);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void UpdateStatus()
		{
			if (m_Status.Test(Status.Reload | Status.GodIn | Status.GodOut))
			{
				if (m_Status.Test(Status.Reload))
				{
					LoadAsync(System.Array.Empty<string>());
					m_Status.Clear(Status.Reload);
				}

				if (m_Status.Test(Status.GodIn | Status.GodOut))
				{
					if (m_Status.Test(Status.GodIn) && (object)m_GodModel != null)
					{
						m_GodModel.GodIn(0.125f);
					}

					if (m_Status.Test(Status.GodOut) && (object)m_GodModel != null)
					{
						m_GodModel.GodOut(0.125f);
					}

					m_Status.Clear(Status.GodIn | Status.GodOut);
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void UpdateMoving()
		{
			if (!m_Moving.Tick(true))
			{
				if (!m_Status.Test(Status.Moved))
				{
					return;
				}

				if (m_UnitModel && m_UnitModel.GetAnim() == UnitAnim.Types.RunLoop)
				{
					ResetIdleAnim();
				}

				m_Status.Clear(Status.Moved);
				return;
			}

			UnityEngine.Vector3 next = m_Moving.Next;
			float nextHeight = MapHeight.Instance != null ? MapHeight.Instance.Get(next.x, next.z, MapHeight.Layers.Over) : 0f;
			UnityEngine.Vector3 prev = m_Moving.Prev;
			float prevHeight = MapHeight.Instance != null ? MapHeight.Instance.Get(prev.x, prev.z, MapHeight.Layers.Over) : 0f;
			UnityEngine.Vector3 value = m_Moving.Value;
			float diff = nextHeight - prevHeight;
			float height;
			if (diff > 1.25f)
			{
				float rate = 1f - m_Moving.GetRate();
				height = nextHeight - diff * rate * rate * rate;
			}
			else
			{
				float rate = m_Moving.GetRate();
				if (diff < -1.25f)
				{
					rate = rate * rate * rate;
				}

				height = prevHeight + diff * rate;
			}

			m_Position.x = value.x;
			m_Position.y = height;
			m_Position.z = value.z;
			CommitPosition();
			m_Status.Set(Status.Moved);
		}

		[MethodImpl((MethodImplOptions)256)]
		private void UpdateRotate()
		{
			if (!m_Rotation.Tick(true))
			{
				return;
			}

			CommitRotation();
		}

		[MethodImpl((MethodImplOptions)256)]
		private void UpdateShake()
		{
			if (m_ShakeScale != 0f)
			{
				m_ShakeCount += GameTime.VsyncDeltaCount;
				if (0xf < m_ShakeCount || GameSkip.IsBlackOrFadeOut())
				{
					m_ShakeCount = 0;
					m_ShakeScale = 0f;
					m_ShakeOffset = Vector3.zero;
				}
				else
				{
					Vector3 direction = transform.localRotation * new Vector3(0f, 0f, 1f);
					float sign = ((m_ShakeCount >> 2) & 1) == 0 ? 0.25f : -0.25f;
					m_ShakeOffset = direction * m_ShakeScale * sign;
				}

				CommitPosition();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public UnitAnim.Types GetIdleAnim()
		{
			if (m_UnitModel)
			{
				return m_UnitModel.GetIdleAnim();
			}

			return UnitAnim.Types.None;
		}

		public void SetIdleAnim(UnitAnim.Types type, UnitAnim.Times time = UnitAnim.Times.Normal)
		{
			if (m_UnitModel)
			{
				m_UnitModel.SetIdleAnim(type, time);
			}

			if (m_GodModel)
			{
				m_GodModel.SetIdleAnim(type, time);
			}
		}

		public void ResetIdleAnim()
		{
			UnitSequence.Action action = SingletonScriptableObject<UnitSequence>.Instance.待機中;
			if (action.起動モーション != UnitAnim.Types.None)
			{
				PlayAnim(action.起動モーション, UnitAnim.Times.Fast);
			}

			if (action.常駐モーション != UnitAnim.Types.None)
			{
				SetIdleAnim(action.常駐モーション, UnitAnim.Times.Normal);
			}

			if (action.正面回転)
			{
				RotationFixed();
			}
		}

		public void PlayAnim(UnitAnim.Types type, UnitAnim.Times time = UnitAnim.Times.Normal)
		{
			if (m_UnitModel)
			{
				m_UnitModel.PlayAnim(type, time);
			}

			if (m_GodModel)
			{
				m_GodModel.PlayAnim(type, time);
			}
		}

		private void CommitPosition()
		{
			float x = m_Position.x;
			float y = m_Position.y;
			float z = m_Position.z;
			Vector3 sizeOffset;
			if (m_Unit != null && m_Unit.Person != null && m_Unit.Person.BmapSize > 1)
			{
				float offset = (m_Unit.Person.BmapSize - 1) * 5f * 0.5f;
				sizeOffset = new Vector3(offset, 0f, offset);
			}
			else
			{
				sizeOffset = Vector3.zero;
			}

			if (sizeOffset != Vector3.zero)
			{
				x += sizeOffset.x;
				z += sizeOffset.z;
				if (m_Status.Test(Status.PassHeight))
				{
					y += sizeOffset.y;
				}
				else
				{
					y = Map.GetHeight(x, z);
				}
			}

			transform.localPosition = new Vector3(x + m_SlopeOffset.x + m_ShakeOffset.x, y + m_SlopeOffset.y + m_ShakeOffset.y, z + m_SlopeOffset.z + m_ShakeOffset.z);
		}

		private void CommitRotation()
		{
			Transform transform = m_Models.transform;
			transform.localRotation = m_SlopeRotation * Quaternion.Euler(0f, m_Rotation, 0f);
		}

		public void Rotation(float angle)
		{
			float rate = UnityEngine.Mathf.DeltaAngle(this.m_Rotation, angle);
			rate = UnityEngine.Mathf.Abs(rate) / 360f;
			Unit unit = this.m_Unit;
			if (unit != null && unit.Person != null && unit.Person.BmapSize > 2)
			{
				rate += rate;
			}

			bool isFadeOut = Fade.IsFadeOut();
			this.m_Unit.Angle = angle;
			float time = 0f;
			if (!isFadeOut)
			{
				time = rate;
			}

			this.m_Rotation.Set(angle, time);
			if (time == 0f)
			{
				CommitRotation();
			}
		}

		private float GetFrontDelta(float angle, float range)
		{
			float current = Ut.RoundDeg(angle);
			float toBack = UnityEngine.Mathf.Abs(UnityEngine.Mathf.DeltaAngle(current, 180f));
			float toFront = UnityEngine.Mathf.Abs(UnityEngine.Mathf.DeltaAngle(current, 0f));
			float result = current;
			if (toBack + (90f - range) * -0.5f <= toFront)
			{
				float limit = 180f;
				if (current > 180f)
				{
					limit = range + 180f;
					if (current > limit)
					{
						result = limit;
					}
				}
				else
				{
					limit -= range;
					if (limit > current)
					{
						result = limit;
					}
				}
			}
			else
			{
				if (current <= 180f)
				{
					if (range < current)
					{
						result = range;
					}
				}
				else
				{
					float limit = 360f - range;
					if (limit > current)
					{
						result = limit;
					}
				}
			}

			return result - current;
		}

		private void RotationFixed()
		{
			float range = GameParam.GetFloat((m_Unit != null && m_Unit.Job != null && m_Unit.Job.IsRider()) ? "騎乗ユニット旋回範囲" : "歩兵ユニット旋回範囲");
			if (range < 90f)
			{
				float angle = m_Rotation;
				float front = GameParam.GetFloat((m_Unit != null && m_Unit.Job != null && m_Unit.Job.IsRider()) ? "騎乗ユニット正面角度" : "歩兵ユニット正面角度");
				float delta = GetFrontDelta(angle + front, range);
				Rotation(Ut.RoundDeg(angle + delta));
			}
		}
	}
}
