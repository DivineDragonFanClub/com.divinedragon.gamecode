using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public class CameraPositionData : MonoBehaviour
	{
		public enum TargetJoint
		{
			Center,
			LookAtLoc,
			NeckJnt,
			HeadLoc,
			LookAtLocHuman
		}

		[Serializable]
		public class CameraShakeSettings
		{
			[Header("画面揺れが継続するフレーム数")]
			[Range(0f, 10f)]
			public int ShakeDuration = 4;
			[Header("画面揺れの半径")]
			[Range(0f, 1f)]
			public float ShakeRadius = 0.3f;
			[Header("アーマー振動が継続するフレーム数")]
			[Range(0f, 4f)]
			public int ArmorStepDuraton = 2;
			[Header("アーマー振動信号、威力1.0の時沈む大きさ")]
			[Range(0f, 1f)]
			public float ArmorStepMagnitude = 0.1f;
			[Tooltip("横軸が距離、縦軸がスケール")]
			[Header("振動の距離減衰")]
			public AnimationCurve ScaleCurveDistance;
			public CameraShakeSettings()
			{
			}
		}

		public CameraShakeSettings ShakeSetting;
		public bool IsReverse { get; private set; }
		public Vector3 BattleCenter { get; private set; }
		public Vector3 BattleVector { get; private set; }
		public Vector3 BattleNormalVector { get; private set; }
		public float BattleDistance { get; private set; }
		public Vector3[] BasePosition { get; private set; }
		public Character[] CharaArray { get; private set; }
		private float[] m_DeadHeight { get; set; }
		private float[] UnitTall { get; set; }
		public CharacterJoint[] JointList { get; private set; }
		public bool[] IsBeforeDragonChange { get; set; }

		private GameParam.Holder m_DrawCount;
		private List<Vector3>[] LookAtStacks { get; }
		private LineRenderer[] Lines { get; }

		public bool IsInitialized
		{
			get
			{
				return BasePosition != null;
			}
		}

		public bool IsCharacterLoadFinished
		{
			get
			{
				if (CombatWorld.Instance == null)
				{
					return true;
				}

				Character first = CombatWorld.Instance?.Characters[0];
				if (first != null && !first.IsSetupDone)
				{
					return false;
				}

				Character second = CombatWorld.Instance?.Characters[1];
				if (second != null)
				{
					return second.IsSetupDone;
				}

				return true;
			}
		}

		public void LateUpdate()
		{
			if (BasePosition != null)
			{
				UpdateImpl();
			}
		}

		public void UpdateImpl()
		{
			if (CharaArray == null)
			{
				if (CombatWorld.Instance.Record?.Location?.IsLocated != true)
				{
					return;
				}

				CharaArray = CombatWorld.Instance.Characters;
				LoadJoint();
			}

			if (CharaArray != null)
			{
				for (int i = 0; i < 14; i++)
				{
					Character chara = CharaArray[i];
					if (chara == null)
					{
						continue;
					}

					float oldY = BasePosition[i].y;
					BasePosition[i] = CharaArray[i].transform.position;
					if (Side.IsMaster(i))
					{
						if (m_DeadHeight[i] == 0f)
						{
							if (CharaArray[i].GameStatus != null)
							{
								if (CharaArray[i].GameStatus.HP < 1)
								{
									m_DeadHeight[i] = oldY;
								}
							}
						}

						if (m_DeadHeight[i] > 0f)
						{
							BasePosition[i].y = UnityEngine.Mathf.Max(BasePosition[i].y, m_DeadHeight[i]);
						}
					}

					if (Side.IsChain(i))
					{
						UnitTall[i] = CharaArray[i].GetTall();
						JointList[i] = CharaArray[i].Joint;
					}
				}
			}

			for (int i = 0; i < 2; i++)
			{
				if (IsBeforeDragonChange[i])
				{
					Character dragonic = CombatWorld.Instance.CharaDragonic[i];
					Character normal = CombatWorld.Instance.Characters[i];
					if (dragonic == null || (!dragonic.IsVisible && normal != null && normal.IsVisible))
					{
						IsBeforeDragonChange[i] = false;
						UnitTall[i] = CharaArray[i].GetTall();
						JointList[i] = CharaArray[i].Joint;
					}
				}
			}

			CulculateInfo(false, null);
		}

		public void Initialize(CombatRecord record)
		{
			BasePosition = new UnityEngine.Vector3[14];
			BasePosition[0] = record.Location[0];
			BasePosition[1] = record.Location[1];
			if (record.CombatStyle.Any(CombatStyle.DragonChange))
			{
				IsBeforeDragonChange[0] = record.GameStatusDragonize[0].IsValid();
				IsBeforeDragonChange[1] = record.GameStatusDragonize[1].IsValid();
			}

			LoadTall(record);
			CulculateInfo(true, record);
		}

		public void Initialize(Character[] chara)
		{
			BasePosition = new UnityEngine.Vector3[14];
			CharaArray = chara;
			for (int i = 0; i < 14; i++)
			{
				if (!(CharaArray[i] == null))
				{
					BasePosition[i] = CharaArray[i].transform.position;
				}
			}

			LoadTall(chara);
			LoadJoint();
			CulculateInfo(true, null);
		}

		public Vector3 GetCenter(int side)
		{
			return BasePosition[side] + Vector3.up * UnitTall[side];
		}

		public float GeTall(int side)
		{
			return UnitTall[side];
		}

		private void LoadTall(CombatRecord record)
		{
			UnitTall = new float[14];
			for (int i = 0; i < 14; i++)
			{
				if (record.GameStatus[i].IsValid())
				{
					CharacterGameStatus[] statuses;
					if (i < 2 && IsBeforeDragonChange[i])
					{
						statuses = record.GameStatusDragonize;
					}
					else
					{
						statuses = record.GameStatus;
					}

					UnitTall[i] = statuses[i].Appearance.GetTall();
				}
			}
		}

		private void LoadTall(Character[] charaArray)
		{
			UnitTall = new float[14];
			for (int i = 0; i < 14; i++)
			{
				Character chara = charaArray[i];
				if (!(chara == null))
				{
					UnitTall[i] = charaArray[i].GetTall();
				}
			}
		}

		private void LoadJoint()
		{
			JointList = new CharacterJoint[14];
			for (int i = 0; i < 14; i++)
			{
				if (i < 2 && CombatWorld.Instance?.CharaDragonic[i] != null && IsBeforeDragonChange[i])
				{
					JointList[i] = CombatWorld.Instance.CharaDragonic[i].Joint;
				}
				else
				{
					JointList[i] = CharaArray[i]?.Joint;
				}
			}
		}

		private void CulculateInfo(bool isInitialize, [Optional] CombatRecord record)
		{
			UnityEngine.Vector3 first = BasePosition[0];
			UnityEngine.Vector3 second = BasePosition[1];
			if (500f <= first.y && !ClassChangeSequence.IsExist())
			{
				UnityEngine.Vector3 center = first;
				if (!(second == UnityEngine.Vector3.zero))
				{
					center = new UnityEngine.Vector3((first.x + second.x) * 0.5f, (first.y + second.y) * 0.5f, (first.z + second.z) * 0.5f);
				}

				BattleCenter = center;
				BattleVector = UnityEngine.Vector3.right;
				BattleNormalVector = UnityEngine.Vector3.back;
				IsReverse = false;
				return;
			}

			if (!(first == UnityEngine.Vector3.zero) && !(second == UnityEngine.Vector3.zero))
			{
				UnityEngine.Vector3 middle = new UnityEngine.Vector3((first.x + second.x) * 0.5f, (first.y + second.y) * 0.5f, (first.z + second.z) * 0.5f);
				float height = UnityEngine.Mathf.Abs(first.y - second.y);
				BattleCenter = middle + UnityEngine.Vector3.up * height * 0.5f;
				UnityEngine.Vector3 diff = new UnityEngine.Vector3(second.x - first.x, 0f, second.z - first.z);
				BattleDistance = diff.magnitude;
				if (!(BattleDistance >= 1f))
				{
					return;
				}

				if (!isInitialize)
				{
					UnityEngine.Vector3 current = BattleVector;
					float dot = diff.x * current.x + diff.y * current.y + diff.z * current.z;
					if (dot < 0f)
					{
						IsReverse = !IsReverse;
					}
				}

				UnityEngine.Vector3 direction = diff.normalized;
				BattleVector = direction;
				BattleNormalVector = new UnityEngine.Vector3(direction.z, 0f, -direction.x);
				if (IsReverse)
				{
					BattleNormalVector = new UnityEngine.Vector3(-direction.z, -0f, direction.x);
				}

				return;
			}

			if (!isInitialize)
			{
				return;
			}

			bool secondIsZero = second == UnityEngine.Vector3.zero;
			int index = secondIsZero ? 0 : 1;
			BattleCenter = new UnityEngine.Vector3(first.x + second.x, first.y + second.y, first.z + second.z);
			if (CharaArray == null)
			{
				if (record != null)
				{
					FXZ outDir = record.Location.OutDir[index].normalized;
					BattleVector = outDir;
				}
			}
			else
			{
				BattleVector = CharaArray[index].transform.forward;
			}

			if (!secondIsZero)
			{
				UnityEngine.Vector3 vector = BattleVector;
				BattleVector = new UnityEngine.Vector3(-vector.x, -vector.y, -vector.z);
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			BattleNormalVector = rotation * BattleVector;
		}

		public Vector3 GetJointPos(int side, TargetJoint target)
		{
			Transform joint = GetJoint(side, target);
			if (joint == null)
			{
				return GetCenter(side);
			}

			return joint.position;
		}

		public Transform GetJoint(int side, TargetJoint t)
		{
			if (JointList == null)
			{
				return null;
			}

			switch (t)
			{
				case TargetJoint.LookAtLoc:
				{
					if (CharaArray != null)
					{
						CharacterBuilder builder = CharaArray[side] is null ? null : CharaArray[side].Builder;
						if (builder != null && !(builder.Appearance is null) && builder.Appearance.IsRide)
						{
							if (JointList[side] is null)
							{
								return null;
							}

							return JointList[side].lookAt_ride_loc;
						}
					}

					goto case TargetJoint.LookAtLocHuman;
				}

				case TargetJoint.LookAtLocHuman:
					if (!(JointList[side] is null))
					{
						return JointList[side].lookAt_loc;
					}

					break;
				case TargetJoint.NeckJnt:
					if (!(JointList[side] is null))
					{
						return JointList[side].c_neck_jnt;
					}

					break;
				case TargetJoint.HeadLoc:
					if (!(JointList[side] is null))
					{
						return JointList[side].c_head_loc;
					}

					break;
			}

			return null;
		}

		public CameraPositionData()
		{
			m_DeadHeight = new float[2];
			IsBeforeDragonChange = new bool[2];
			m_DrawCount = new GameParam.Holder("LookAt軌跡描画");
			LookAtStacks = new List<Vector3>[14];
			Lines = new LineRenderer[14];
		}
	}
}
