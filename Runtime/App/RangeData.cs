using System;
using System.Collections.Generic;

namespace App
{
	public class RangeData : StructDataArray<RangeData>
	{
		public enum Targets
		{
			None,
			Self,
			Enemy,
			Friend,
			Both
		}

		public struct Offset
		{
			public sbyte X;
			public sbyte Z;
			public Targets Target;
			public Offset(int x, int z, Targets target)
			{
				X = (sbyte)x;
				Z = (sbyte)z;
				Target = target;
			}

			public override string ToString()
			{
				return string.Format("[{0},{1}]({2})", X, Z, Target);
			}
		}

		public class DirOffsets
		{
			private Dictionary<string, List<Offset>>[] m_Offsets;
			private Dictionary<string, Targets> m_Centers;
			public DirOffsets()
			{
				m_Centers = new Dictionary<string, Targets>();
				m_Offsets = new Dictionary<string, List<Offset>>[5];
				m_Offsets[0] = new Dictionary<string, List<Offset>>();
				m_Offsets[1] = new Dictionary<string, List<Offset>>();
				m_Offsets[2] = new Dictionary<string, List<Offset>>();
				m_Offsets[3] = new Dictionary<string, List<Offset>>();
				m_Offsets[4] = new Dictionary<string, List<Offset>>();
			}

			public void AddCenter(string name, Targets target)
			{
				m_Centers.Add(name, target);
			}

			public Dictionary<string, List<Offset>> GetOffest(Dir.Type dir)
			{
				if (((int)dir >> 3 & 1) != 0)
				{
					return m_Offsets[0];
				}

				if (((int)dir & 1) != 0)
				{
					return m_Offsets[1];
				}

				if (((int)dir >> 2 & 1) != 0)
				{
					return m_Offsets[2];
				}

				if (((int)dir >> 1 & 1) != 0)
				{
					return m_Offsets[3];
				}

				return m_Offsets[4];
			}

			public void Clear()
			{
				for (int index = 0; index < m_Offsets.Length; index++)
				{
					m_Offsets[index].Clear();
				}

				m_Centers.Clear();
			}
		}

		public sbyte Value1 { get; private set; }
		public sbyte Value2 { get; private set; }
		public sbyte Value3 { get; private set; }
		public sbyte Value4 { get; private set; }
		public sbyte Value5 { get; private set; }
		public sbyte Value6 { get; private set; }
		public sbyte Value7 { get; private set; }
		public sbyte Value8 { get; private set; }

		private sbyte[] m_Values;
		private static DirOffsets s_DirOffsets = new DirOffsets();
		public static void Load()
		{
			StructDataArray<RangeData>.Load("Range", "範囲", Commit);
		}

		public override void OnBuild()
		{
			m_Values[0] = Value1;
			m_Values[1] = Value2;
			m_Values[2] = Value3;
			m_Values[3] = Value4;
			m_Values[4] = Value5;
			m_Values[5] = Value6;
			m_Values[6] = Value7;
			m_Values[7] = Value8;
		}

		private static void Commit()
		{
			s_DirOffsets.Clear();
			for (int index = 0; index < StructDataArray<RangeData>.GetCount(); index++)
			{
				StructDataArrayList<RangeData> rows = StructDataArray<RangeData>.Get(index);
				if (rows == null || rows.Count <= 0)
				{
					continue;
				}

				string name = rows.ArrayName;
				int centerZ = -1;
				int centerX = -1;
				Targets center = Targets.None;
				for (int z = 0; z < rows.Count; z++)
				{
					for (int x = 0; x < rows[z].m_Values.Length; x++)
					{
						int value = rows[z].m_Values[x];
						if (value == 4 || value == 1)
						{
							centerZ = z;
							centerX = x;
							center = (Targets)value;
						}
					}
				}

				if (centerX < 0)
				{
					continue;
				}

				List<Offset> list = new List<Offset>();
				for (int z = 0; z < rows.Count; z++)
				{
					for (int x = 0; x < rows[z].m_Values.Length; x++)
					{
						int value = rows[z].m_Values[x];
						if (value >= 2 && value <= 4)
						{
							list.Add(new Offset(x - centerX, centerZ - z, (Targets)value));
						}
					}
				}

				list.Sort((a, b) => a.X * a.X + a.Z * a.Z - (b.X * b.X + b.Z * b.Z));
				s_DirOffsets.GetOffest(Dir.Type.Up).Add(name, RotationOffset(list, 0f));
				s_DirOffsets.GetOffest(Dir.Type.Right).Add(name, RotationOffset(list, 90f));
				s_DirOffsets.GetOffest(Dir.Type.Down).Add(name, RotationOffset(list, 180f));
				s_DirOffsets.GetOffest(Dir.Type.Left).Add(name, RotationOffset(list, 270f));
				s_DirOffsets.GetOffest(Dir.Type.Terminate).Add(name, list);
				s_DirOffsets.AddCenter(name, center);
			}
		}

		private static List<Offset> RotationOffset(List<Offset> list, float angle)
		{
			List<Offset> result = new List<Offset>();
			if (list.Count > 0)
			{
				if (angle == 0f)
				{
					for (int index = 0; index < list.Count; index++)
					{
						result.Add(list[index]);
					}
				}
				else
				{
					for (int index = 0; index < list.Count; index++)
					{
						Offset offset = list[index];
						float x = offset.X >= 0 ? 0.25f : -0.25f;
						float z = offset.Z >= 0 ? 0.25f : -0.25f;
						UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, angle, 0f);
						UnityEngine.Vector3 position;
						position.x = x + offset.X;
						position.y = 0f;
						position.z = z + offset.Z;
						UnityEngine.Vector3 rotated = rotation * position;
						offset.X = (sbyte)rotated.x;
						offset.Z = (sbyte)rotated.z;
						result.Add(offset);
					}
				}
			}

			return result;
		}

		public RangeData()
		{
			m_Values = new sbyte[8];
		}
	}
}
