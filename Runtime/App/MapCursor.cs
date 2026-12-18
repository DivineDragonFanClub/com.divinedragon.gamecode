using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using nn.hid;

namespace App
{
	public class MapCursor : SingletonClass<MapCursor>
	{
		[Flags]
		private enum Flag
		{
			Hide = 1,
			Auto = 2
		}

		private class FlagField : BitFieldTemplate32<Flag>
		{
			protected override int ToInt(Flag value)
			{
				return (int)value;
			}

			public FlagField()
			{
				;
			}
		}

		public enum CursorTopType
		{
			Pointer,
			Attack,
			Talk,
			Rod,
			Dance,
			Cannon,
			Num
		}

		public enum AnimType
		{
			None = 1,
			In = 2,
			Out = 4
		}

		private const float MapCursorMoveOffset = 0.975f;
		private const int MOVE_WAIT_FRAME = 8;
		private const int MOVE_CENTER_FRAME = 12;
		private Vector3 m_Pos;
		private Vector3 m_OldPos;
		private Vector3 m_OrigPos;
		private Vector3 m_Rotate;
		private Vector3 m_Move;
		private Vector3 m_EnterPos;
		private int m_MoveCount;
		private bool m_IsRotateXSoundPlaying;
		private static CursorTopType m_CursorTop = CursorTopType.Pointer;
		private static AnimType m_CursorTopAnim = AnimType.None;
		private static AnimType m_CursorBottomAnim = AnimType.None;
		private Transform m_CursorIconBill;
		private int m_DistanceDir;
		private int m_AnalogCount;
		private int m_CenterCount;
		private float m_DistanceScale;
		private GameConfig.MapCursorMoveTyep m_MapCursorMoveType;
		private bool m_IsLockMoveType;
		private GameObject m_CursorTopObj;
		private GameObject m_CursorBottomObj;
		private MapPointerAnimManager m_CursorTopMgr;
		private MapCursorAnimManager m_CursorBottomMgr;
		private static MapPointerLocatorRoot m_MapPointerLocatorRoot = null;
		private static MapCursorLocatorRoot m_MapCursorLocatorRoot = null;
		private InterpolatorVector3 m_PositionTop;
		private InterpolatorVector3 m_PositionBottom;
		private MapMind.Type m_CursorMind;
		private Color m_Color;
		private FlagField m_Flags;

		public static bool IsLockMoveType
		{
			get
			{
				bool result = false;
				if (SingletonClass<MapCursor>.Instance != null)
				{
					result = SingletonClass<MapCursor>.Instance.m_IsLockMoveType;
				}

				return result;
			}

			set
			{
				if (SingletonClass<MapCursor>.Instance != null)
				{
					SingletonClass<MapCursor>.Instance.m_IsLockMoveType = value;
				}
			}
		}

		private static float GetCameraTiltClamp(float value, bool isMargin = true)
		{
			float num = GameParam.GetFloat("マップカメラ傾き近");
			float num2 = GameParam.GetFloat("マップカメラ傾き遠");
			if (num < num2 && isMargin)
			{
				float num3 = GameParam.GetFloat("マップカメラ傾き遊び");
				num3 = (num2 - num) * num3 / 100f;
				num += num3;
				num2 -= num3;
			}

			return UnityEngine.Mathf.Clamp(value, num, num2);
		}

		private static float GetCameraTiltRate(float tilt)
		{
			float num = GameParam.GetFloat("マップカメラ傾き近");
			float num2 = GameParam.GetFloat("マップカメラ傾き遠");
			if (num2 <= num)
			{
				num = 0f;
			}
			else
			{
				num = (tilt - num) / (num2 - num);
			}

			return num;
		}

		private float GetCameraDistance()
		{
			float near = GameParam.GetFloat("マップカメラ距離近");
			float far = GameParam.GetFloat("マップカメラ距離遠");
			float rate = GetCameraTiltRate(m_OrigPos.z);
			return m_DistanceScale * UnityEngine.Mathf.Lerp(near, far, rate);
		}

		public MapCursor()
		{
			m_Pos.y = 2.5f;
			m_Pos.z = 2.5f;
			float height = Map.GetHeight(2.5f, 2.5f);
			m_Pos.x = height;
			m_OldPos.z = m_Pos.z;
			m_OrigPos.x = height;
			m_OrigPos.y = m_Pos.y;
			m_OrigPos.z = GetCameraTiltClamp((GameParam.GetFloat("マップカメラ傾き近") + GameParam.GetFloat("マップカメラ傾き遠")) * 0.5f, true);
			m_Rotate = new Vector3(0f, 0f, 0f);
			m_Move = Vector3.zero;
			m_EnterPos = Vector3.zero;
			m_MoveCount = 0;
		}

		protected override void OnUpdate()
		{
			m_PositionTop.Set(CalcCursorTopPos(), 0f);
			if (m_CursorIconBill != null)
			{
				UnityEngine.Camera main = UnityEngine.Camera.main;
				if (main != null)
				{
					m_CursorIconBill.LookAt(main.transform, main.transform.up);
				}
			}

			UnityEngine.Vector3 bottom = CalcCursorBottomPos();
			if (!m_PositionBottom.IsFirst)
			{
				if (GameSkip.IsBlackOrFadeOut())
				{
					m_PositionBottom.Set(bottom, 0f);
				}
				else if (!m_Flags.Test(Flag.Auto))
				{
					if (m_PositionBottom.IsRunning)
					{
						if (m_PositionBottom.Next != bottom)
						{
							m_PositionBottom.Next = bottom;
						}
					}
					else
					{
						UnityEngine.Vector3 current = m_PositionBottom.Value;
						float speed = GetCursorSpeed();
						float x = GetMovePos(current.x, bottom.x, speed);
						float y = GetMovePos(current.y, bottom.y, speed);
						float z = GetMovePos(current.z, bottom.z, speed);
						m_PositionBottom.Set(new UnityEngine.Vector3(x, y, z), 0f);
					}
				}
				else
				{
					UnityEngine.Vector3 current = m_PositionBottom;
					UnityEngine.Vector3 diff = new UnityEngine.Vector3(bottom.x - current.x, 0f, bottom.z - current.z);
					float time = 0f;
					if (diff != UnityEngine.Vector3.zero)
					{
						time = UnityEngine.Mathf.Clamp(diff.magnitude * 0.2f * 0.0625f, 0.25f, 0.5f);
					}

					m_PositionBottom.Set(bottom, time);
					m_Flags.Clear(Flag.Auto);
				}
			}
			else
			{
				m_PositionBottom.Set(bottom, 0f);
			}

			if ((object)m_MapCursorLocatorRoot != null)
			{
				float speed = GetCursorSpeed();
				m_MapCursorLocatorRoot.ScaleCursor((int)(speed != float.PositiveInfinity ? speed : -speed));
			}

			m_PositionBottom.Tick();
			if (m_CursorTopObj)
			{
				m_CursorTopObj.transform.position = m_PositionTop;
			}

			if (m_CursorBottomObj)
			{
				m_CursorBottomObj.transform.position = m_PositionBottom;
			}

			ToggleCursorMoveSize();
		}

		private void ToggleCursorMoveSize()
		{
			int x1 = 0;
			int z1 = 0;
			int x2 = 0;
			int z2 = 0;
			if (!m_IsLockMoveType)
			{
				if (m_MapCursorMoveType != SingletonClass<GameConfig>.Instance.MapCursorMove)
				{
					m_MapCursorMoveType = SingletonClass<GameConfig>.Instance.MapCursorMove;
					int x = (int)((m_Pos.x + 1280f) * 0.2f) - 256;
					int z = (int)((m_Pos.z + 1280f) * 0.2f) - 256;
					Unit unit = SingletonClass<MapImage>.Instance.GetTargetUnit(x, z);
					if (m_MapCursorMoveType == GameConfig.MapCursorMoveTyep.Unit)
					{
						if (unit == null)
						{
							if (!Map.GetBreakableRect(x, z, out x1, out z1, out x2, out z2))
							{
								return;
							}
						}
						else
						{
							if (unit.Person == null)
							{
								return;
							}

							if (unit.Person.BmapSize < 2)
							{
								return;
							}
						}

						m_EnterPos.x = m_Pos.x;
						m_EnterPos.z = m_Pos.z;
					}
					else
					{
						if (unit != null && unit.Person != null && unit.Person.BmapSize > 1)
						{
							m_Pos = unit.Position;
						}

						if ((object)m_MapCursorLocatorRoot != null)
						{
							m_MapCursorLocatorRoot.InitMapCursor();
						}

						m_EnterPos = UnityEngine.Vector3.zero;
					}
				}
			}
		}

		private Vector3 CalcCursorTopPos()
		{
			Vector3 pos = m_Pos;
			float offset;
			Unit unit = GetCursorUnit();
			if (unit == null)
			{
				if (SingletonProcInst<MapSequenceTargetSelect>.Instance != null)
				{
					int x = GetX();
					int z = GetZ();
					pos = Map.BreakableCenterPosition(x, z);
				}

				offset = 1.25f;
			}
			else
			{
				if (SingletonProcInst<MapSequenceTargetSelect>.Instance != null)
				{
					if (!IsLockMoveType || GetMapCursorMoveType() != (GameConfig.MapCursorMoveTyep)0)
					{
						UnitActor actor = unit.Actor;
						if (actor)
						{
							pos = actor.Position;
							Unit actorUnit = actor.Unit;
							if (actorUnit == null || actorUnit.Person == null || actorUnit.Person.BmapSize < 2)
							{
								goto Finish;
							}

							float shift = (actorUnit.Person.BmapSize - 1) * 2.5f;
							pos.x += shift;
							pos.z += shift;
							pos.y = Map.GetHeight(pos.x, pos.z);
						}
						else
						{
							pos.x = Map.CellToWorld(unit.X);
							pos.z = Map.CellToWorld(unit.Z);
							pos.y = Map.GetHeight(pos.x, pos.z);
						}
					}
				}

				Finish:
					int moveType = (int)unit.Job.MoveType;
				if (moveType == 4)
				{
					if (unit.Person == null)
					{
						return pos;
					}

					int size = unit.Person.BmapSize;
					if (size == 5)
					{
						offset = 15f;
					}
					else if (size == 3)
					{
						offset = 10f;
					}
					else if (size == 2)
					{
						offset = 7.5f;
					}
					else
					{
						return pos;
					}
				}
				else if (moveType == 3)
				{
					offset = 7.5f;
				}
				else
				{
					offset = 6f;
				}
			}

			pos.y += offset;
			return pos;
		}

		private Vector3 CalcCursorBottomPos()
		{
			Vector3 pos = m_Pos;
			bool isFound = false;
			Unit unit = GetCursorUnit();
			if (m_MapCursorMoveType == GameConfig.MapCursorMoveTyep.Unit || SingletonProcInst<MapSequenceTargetSelect>.Instance != null)
			{
				if (unit == null)
				{
					pos = Map.BreakableCenterPosition(GetX(), GetZ());
					isFound = true;
				}
				else if (unit.Person != null && unit.Person.BmapSize >= 2)
				{
					if (unit.Actor)
					{
						pos = unit.Actor.Position;
						Unit actorUnit = unit.Actor.Unit;
						if (actorUnit != null && actorUnit.Person != null && actorUnit.Person.BmapSize > 1)
						{
							float offset = (float)(actorUnit.Person.BmapSize - 1) * 2.5f;
							pos.x += offset;
							pos.z += offset;
							pos.y = Map.GetHeight(pos.x, pos.z);
						}
					}
					else
					{
						pos.x = Map.CellToWorld(unit.X);
						pos.z = Map.CellToWorld(unit.Z);
						pos.y = Map.GetHeight(pos.x, pos.z);
					}

					isFound = true;
				}
			}

			if (IsLockMoveType)
			{
				if (GetMapCursorMoveType() == GameConfig.MapCursorMoveTyep.Cell)
				{
					pos = m_Pos;
					pos.x = Map.CellToWorld(Map.WorldToCell(pos.x));
					pos.z = Map.CellToWorld(Map.WorldToCell(pos.z));
					pos.y = Map.GetHeight(pos.x, pos.z);
				}
				else if (!isFound)
				{
					pos = m_Pos;
					pos.x = Map.CellToWorld(Map.WorldToCell(pos.x));
					pos.z = Map.CellToWorld(Map.WorldToCell(pos.z));
					pos.y = Map.GetHeight(pos.x, pos.z);
				}
			}
			else if (!isFound)
			{
				pos = m_Pos;
				pos.x = Map.CellToWorld(Map.WorldToCell(pos.x));
				pos.z = Map.CellToWorld(Map.WorldToCell(pos.z));
				pos.y = Map.GetHeight(pos.x, pos.z);
			}

			return pos;
		}

		private float GetCursorSpeed()
		{
			float speed = (float)GameTime.VsyncFixedCount * 1.25f;
			if (Pad.IsButton(Pad.SpeedUp))
			{
				speed += speed;
			}

			return speed;
		}

		private float GetMovePos(float prev, float next, float speed)
		{
			float step = UnityEngine.Mathf.Abs(next - prev) > 5f ? speed + speed : speed;
			if (next > prev)
			{
				step = step + prev;
				if (!(step < next))
				{
					return next;
				}
			}
			else
			{
				step = prev - step;
				if (!(step > next))
				{
					return next;
				}
			}

			return step;
		}

		private static Unit GetCursorUnit()
		{
			int x = GetX();
			int z = GetZ();
			Unit unit = MapImage.Instance.GetTargetUnit(x, z);
			if (unit == null)
			{
				if (MapMind.Instance != null && GetX() == MapMind.Instance.UnitX && GetZ() == MapMind.Instance.UnitZ)
				{
					unit = MapMind.Instance.Unit;
					if (unit == null)
					{
						return null;
					}

					if (unit.Force != null && unit.Force.ForceType < Force.Type.Absent)
					{
						return MapMind.Instance.Unit;
					}
				}

				return null;
			}

			return unit;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetX()
		{
			if (SingletonClass<MapCursor>.Instance != null)
			{
				return Mathf.Clamp((int)((SingletonClass<MapCursor>.Instance.m_Pos.x + 1280f) * 0.2f) - 256, 0, 31);
			}

			return 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetZ()
		{
			MapCursor instance = Instance;
			if (instance != null)
			{
				float z = instance.m_Pos.z;
				float f = (z + 1280f) * 0.2f;
				return Mathf.Clamp((int)f - 256, 0, 0x1f);
			}

			return 0;
		}

		private void UpdateVisible()
		{
			bool isBind = SingletonClass<MapCursor>.IsBind();
			bool visible = !m_Flags.Test(1) && !isBind;
			if (m_CursorTopObj != null)
			{
				m_CursorTopObj.SetActive(visible);
			}

			if (m_CursorBottomObj != null)
			{
				m_CursorBottomObj.SetActive(visible);
			}
		}

		public static float GetDistanceRateForSound()
		{
			if (SingletonClass<MapCursor>.Instance != null)
			{
				float tilt = GameParam.GetFloat("マップカメラ傾き遊び");
				float near = GameParam.GetFloat("マップカメラ距離近");
				float far = GameParam.GetFloat("マップカメラ距離遠");
				float distance = SingletonClass<MapCursor>.Instance.GetCameraDistance();
				float rate = 5000.6606f;
				if (tilt * 0.01f != 0.5f)
				{
					rate = 0.5f / (0.5f - tilt * 0.01f);
				}

				return UnityEngine.Mathf.Clamp(rate * ((distance - near) / (far - near) - 0.5f) + 0.5f, 0f, 1f);
			}

			return 0f;
		}

		public static GameConfig.MapCursorMoveTyep GetMapCursorMoveType()
		{
			if (SingletonClass<MapCursor>.Instance != null)
			{
				return SingletonClass<MapCursor>.Instance.m_MapCursorMoveType;
			}

			return (GameConfig.MapCursorMoveTyep)1;
		}

		public static Vector3 GetPos()
		{
			if (SingletonClass<MapCursor>.Instance != null)
			{
				return SingletonClass<MapCursor>.Instance.m_Pos;
			}

			return Vector3.zero;
		}

		protected override void OnBind()
		{
			UpdateVisible();
		}

		static MapCursor()
		{
			m_CursorTop = CursorTopType.Pointer;
			m_CursorTopAnim = AnimType.None;
			m_CursorBottomAnim = AnimType.None;
			m_MapPointerLocatorRoot = null;
			m_MapCursorLocatorRoot = null;
		}
	}
}
