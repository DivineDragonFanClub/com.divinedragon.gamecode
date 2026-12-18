using System;
using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	public sealed class CombatViewerSettings : ScriptableObject
	{
		[Serializable]
		public class ViewerPhase
		{
			public string[] s;
			public bool IsEnd
			{
				get
				{
					if (!Kaneko.IsNull(s[0]) && !(s[0] == "--"))
					{
						return false;
					}

					if (Kaneko.IsNull(s[1]))
					{
						return true;
					}

					return s[1] == "--";
				}
			}

			public string this[int i]
			{
				get
				{
					return s[i];
				}

				set
				{
					s[i] = value;
				}
			}

			public ViewerPhase()
			{
				s = new string[2];
				s[0] = s[1] = "--";
			}
		}

		public List<ViewerPhase> ViewerPhaseArray;
		public bool EternalCombat;
		public bool ForceCrosscut;
		public bool ForceBulletCamera;
		public bool EnemyIsBoss;
		public CameraPosition StartCamera;
		public CameraSituationConverter.CameraLocateStyle CameraStyle;
		public bool AttendanceEnemy;
		public bool AttendancePEmblem;
		public bool AttendanceEEmblem;
		public int AttendancePChain;
		public int AttendanceEChain;
		public int MapDistance;
		public bool RepeatDemo;
		public bool FakeDead;
		public bool SpeedUp;
		public void ClearPhaseArray()
		{
			ViewerPhaseArray = new List<ViewerPhase>();
		}

		public void Random(int maxside)
		{
			for (int i = 0; i < ViewerPhaseArray.Count - 1; i++)
			{
				ViewerPhase phase = ViewerPhaseArray[i];
				int side = UnityEngine.Random.Range(0, maxside);
				string own = phase[side];
				string opposite = phase[Side.ToEnemy(side)];
				string value = "Attack*";
				string enemyValue = Kaneko.SelectOne<string>("Damage*", "Damage*", "Damage*", "Damage*", "Damage*", "Damage*", "Damage*", "Damage*", "Evasion*", "Evasion*", "Evasion*", "Guard");
				phase[side] = value;
				phase[Side.ToEnemy(side)] = enemyValue;
			}

			ViewerPhase last = ViewerPhaseArray[ViewerPhaseArray.Count - 1];
			int lastSide = UnityEngine.Random.Range(0, maxside);
			last[lastSide] = "AttackT";
			last[Side.ToEnemy(lastSide)] = "DieB";
		}

		public void Swap()
		{
			foreach (ViewerPhase phase in ViewerPhaseArray)
			{
				string first = phase[0];
				string second = phase[1];
				phase[0] = second;
				phase[1] = first;
			}
		}

		public void Duplicate()
		{
			string first = "";
			string second = first;
			foreach (ViewerPhase phase in ViewerPhaseArray)
			{
				if (phase[0] == "--" && phase[1] == "--")
				{
					break;
				}

				first = phase[0];
				second = phase[1];
			}

			foreach (ViewerPhase phase in ViewerPhaseArray)
			{
				if (phase[0] == "--" && phase[1] == "--")
				{
					phase[0] = first;
					phase[1] = second;
					break;
				}
			}
		}

		public void ReplaceDamageSide(params string[] alter)
		{
			for (int i = 0; i < ViewerPhaseArray.Count; i++)
			{
				ViewerPhase phase = ViewerPhaseArray[i];
				if (CombatViewerExMethods.ActS2I.IsDamageGroup(phase[0]))
				{
					phase[0] = Kaneko.SelectOne<string>(alter);
				}

				if (CombatViewerExMethods.ActS2I.IsDamageGroup(phase[1]))
				{
					phase[1] = Kaneko.SelectOne<string>(alter);
				}
			}
		}

		public CombatViewerSettings()
		{
		}
	}
}
