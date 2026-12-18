using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml;

namespace App
{
	public class StructData<T> : StructTemplate<T> where T : StructData<T>
	{
		public delegate void EachFuncVoid(T data);
		protected static StructList<T> s_list = new StructList<T>();
		private static bool s_loaded = false;

		private static void AddPublicLabel(T instance)
		{
			if (string.IsNullOrEmpty(instance.Key))
			{
				return;
			}

			if (!s_dictionary.IsExist(instance.Key))
			{
				s_dictionary.Add(instance.Key, instance.Index, instance.Hash);
			}
		}

		protected static void Import(byte[] data, string path, string sheetName)
		{
			StructList<T> structList = new StructList<T>();
			XmlReader reader = StructReader.CreateXmlReader(data);
			s_header = StructReader.ReadHeader(reader, path, sheetName);
			if (s_header == null)
			{
				return;
			}

			List<StructProperty> propertys = s_header.GetPropertys<T>();
			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Sheet")
				{
					return;
				}

				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "Data")
				{
					break;
				}
			}

			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Data")
				{
					break;
				}

				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "Param")
				{
					int count = s_list.Count;
					T item = CreateInstance(reader, propertys, count, new Action<T>(AddPublicLabel));
					s_list.Add(item);
					structList.Add(item);
				}
			}

			structList.Build();
		}

		protected static void Load(string path, string sheetName, [Optional] Action completed)
		{
			if (s_loaded)
			{
				return;
			}

			using (TextAssetBundle textAssetBundle = new TextAssetBundle("GameData/" + path + ".xml"))
			{
				if (textAssetBundle.Bytes != null)
				{
					Import(textAssetBundle.Bytes, path, sheetName);
				}

				if (completed != null)
				{
					completed();
				}
			}

			s_loaded = true;
		}

		public static void Completed()
		{
			s_list.Completed();
			s_list.CompletedEnd();
		}

		public static void Unload()
		{
			s_list.Release();
			s_dictionary.Clear();
			s_header = null;
			s_loaded = false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T Get(string name)
		{
			return TryGet(name);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T Get(int index)
		{
			return TryGet(index);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T TryGet(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}

			int index = s_dictionary.GetIndex(name);
			if (index < 0)
			{
				return null;
			}

			return s_list[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T TryGet(int index)
		{
			if (index < 0 || s_list.Count <= index)
			{
				return null;
			}

			return s_list[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T TryGetFromHash(int hash)
		{
			int index = s_dictionary.GetIndexFromHash(hash);
			if (index < 0)
			{
				return null;
			}

			return s_list[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool TryGet(string name, out T value)
		{
			value = TryGet(name);
			return value != null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T UnsafeGet(int index)
		{
			return s_list[index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetIndex(string name)
		{
			return TryGetIndex(name);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int TryGetIndex(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return -1;
			}

			return s_dictionary.GetIndex(name);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetCount()
		{
			return s_list.Count;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static List<T> GetList()
		{
			return s_list;
		}

		public static void ForEach(EachFuncVoid func)
		{
			for (int i = 0; i < s_list.Count; i++)
			{
				if (s_list[i] != null)
				{
					func(s_list[i]);
				}
			}
		}

		public StructData()
		{
		}
	}
}
