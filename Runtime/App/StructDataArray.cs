using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml;

namespace App
{
	public class StructDataArray<T> : StructTemplate<T> where T : StructDataArray<T>
	{
		private static StructArrayList<T> s_arrayList = new StructArrayList<T>();
		public string ArrayName { get; set; }

		private static bool s_loaded;
		public static StructArrayList<T> ArrayList
		{
			get
			{
				return s_arrayList;
			}
		}

		protected static void Load(string path, string sheetName, [Optional] Action completed)
		{
			if (!s_loaded)
			{
				using (TextAssetBundle bundle = new TextAssetBundle(string.Concat("GameData/", path, ".xml")))
				{
					if (bundle.Bytes != null)
					{
						Import(bundle.Bytes, path, sheetName);
					}

					if (completed != null)
					{
						completed();
					}
				}

				s_loaded = true;
			}
		}

		protected static void Import(byte[] data, string path, string sheetName)
		{
			XmlReader reader = StructReader.CreateXmlReader(data);
			s_header = StructReader.ReadHeader(reader, path, sheetName);
			if (s_header == null)
			{
				return;
			}

			List<StructProperty> propertys = s_header.GetPropertys<T>();
			string arrayIdent = s_header.GetArrayIdent();
			while (true)
			{
				if (!reader.Read())
				{
					break;
				}

				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Sheet")
				{
					return;
				}

				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "Data")
				{
					break;
				}
			}

			Intermediate(reader, propertys, arrayIdent);
			s_arrayList.Build();
		}

		protected static void Intermediate(XmlReader reader, List<StructProperty> propertys, string arrayIdent)
		{
			string name = "";
			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Data")
				{
					return;
				}

				if (reader.NodeType != XmlNodeType.Element || reader.LocalName != "Param")
				{
					continue;
				}

				name = reader.GetAttribute(arrayIdent);
				if (name != "")
				{
					break;
				}
			}

			StructDataArrayList<T> list = new StructDataArrayList<T>(name);
			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Data")
				{
					break;
				}

				if (reader.NodeType != XmlNodeType.Element || reader.LocalName != "Param")
				{
					continue;
				}

				name = reader.GetAttribute(arrayIdent);
				if (name != "")
				{
					AddArrayList(list);
					list = new StructDataArrayList<T>(name);
					continue;
				}

				T data = CreateInstance(reader, propertys, list.Count, null);
				data.ArrayName = list.ArrayName;
				data.Index = list.Count;
				data.Hash = list.ArrayHash;
				list.Add(data);
			}

			AddArrayList(list);
		}

		private static void AddArrayList(StructDataArrayList<T> list)
		{
			s_dictionary.Add(list.ArrayName, s_arrayList.Count, list.ArrayHash);
			s_arrayList.Add(list);
		}

		public static void Completed()
		{
			s_arrayList.Completed();
			s_arrayList.CompletedEnd();
		}

		public static void Unload()
		{
			if (!s_loaded)
			{
				return;
			}

			s_arrayList.Release();
			s_dictionary.Clear();
			s_header = null;
			s_loaded = false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static StructDataArrayList<T> Get(int index)
		{
			return TryGet(index);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static StructDataArrayList<T> TryGet(string name)
		{
			int index = s_dictionary.GetIndex(name);
			if (index < 0)
			{
				return null;
			}

			return s_arrayList[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static StructDataArrayList<T> TryGet(int index)
		{
			if (index < 0 || index >= s_arrayList.Count)
			{
				return null;
			}

			return s_arrayList[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetCount()
		{
			return s_arrayList.Count;
		}

		public StructDataArray()
		{
		}

		static StructDataArray()
		{
			s_arrayList = new StructArrayList<T>();
			s_loaded = false;
		}
	}
}
