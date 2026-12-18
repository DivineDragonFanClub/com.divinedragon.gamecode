using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Xml;

namespace App
{
	public class StructTemplate<T> : StructBase where T : StructTemplate<T>
	{
		protected static StructHeader s_header = null;
		protected static StructDictionary<T> s_dictionary = new StructDictionary<T>();

		public static bool IsExist()
		{
			return s_dictionary.IsExist();
		}

		public static bool IsExist(string name)
		{
			return s_dictionary.IsExist(name);
		}

		protected static T CreateInstance(XmlReader reader, List<StructProperty> propertys, int index, [Optional] Action<T> publicFunc)
		{
			T instance = (T)Activator.CreateInstance(typeof(T));
			instance.Index = index;
			for (int i = 0; i < propertys.Count; i++)
			{
				if (propertys[i].property == null)
				{
					continue;
				}

				StructProperty property = propertys[i];
				object target = instance;
				if (property.isStruct)
				{
					target = property.objProperty.GetValue(instance, null);
				}

				string value = reader.GetAttribute(i);
				if (propertys[i].kind == StructProperty.Kind.PUBLIC_STRING)
				{
					instance.Key = value;
					instance.Hash = Ut.Hash_FNV_1(value);
					if (publicFunc != null)
					{
						publicFunc(instance);
					}
				}

				property = propertys[i];
				switch (property.kind)
				{
					case StructProperty.Kind.PUBLIC_STRING:
					case StructProperty.Kind.STRING:
					case StructProperty.Kind.PUBLIC_LABEL:
					case StructProperty.Kind.PUBLIC_ARRAY:
						if (!string.IsNullOrEmpty(value))
						{
							property.SetValue<T, string>(target, value);
						}

						break;
					case StructProperty.Kind.STRING_ARRAY:
					{
						string[] parts = value.Split(new char[1] { ';' });
						if (parts.Length > 1)
						{
							string[] values = new string[parts.Length - 1];
							for (int j = 0; j < parts.Length - 1; j++)
							{
								values[j] = parts[j];
							}

							propertys[i].SetValue<T, string[]>(target, values);
						}
					}

						break;
					case StructProperty.Kind.U8:
						property.SetValue<T, byte>(target, Byte.Parse(value));
						break;
					case StructProperty.Kind.U8_ARRAY:
					{
						string[] parts = value.Split(new char[1] { ';' });
						if (parts.Length > 1)
						{
							byte[] values = new byte[parts.Length - 1];
							for (int j = 0; j < parts.Length - 1; j++)
							{
								values[j] = Byte.Parse(parts[j]);
							}

							propertys[i].SetValue<T, byte[]>(target, values);
						}
					}

						break;
					case StructProperty.Kind.S8:
						property.SetValue<T, sbyte>(target, SByte.Parse(value));
						break;
					case StructProperty.Kind.S8_ARRAY:
					{
						string[] parts = value.Split(new char[1] { ';' });
						if (parts.Length > 1)
						{
							sbyte[] values = new sbyte[parts.Length - 1];
							for (int j = 0; j < parts.Length - 1; j++)
							{
								values[j] = SByte.Parse(parts[j]);
							}

							propertys[i].SetValue<T, sbyte[]>(target, values);
						}
					}

						break;
					case StructProperty.Kind.U16:
						property.SetValue<T, ushort>(target, UInt16.Parse(value));
						break;
					case StructProperty.Kind.S16:
						property.SetValue<T, short>(target, Int16.Parse(value));
						break;
					case StructProperty.Kind.U32:
						property.SetValue<T, uint>(target, UInt32.Parse(value));
						break;
					case StructProperty.Kind.S32:
						property.SetValue<T, int>(target, Int32.Parse(value));
						break;
					case StructProperty.Kind.S32_ARRAY:
					{
						string[] parts = value.Split(new char[1] { ';' });
						if (parts.Length > 1)
						{
							int[] values = new int[parts.Length - 1];
							for (int j = 0; j < parts.Length - 1; j++)
							{
								values[j] = Int32.Parse(parts[j]);
							}

							propertys[i].SetValue<T, int[]>(target, values);
						}
					}

						break;
					case StructProperty.Kind.U64:
						property.SetValue<T, ulong>(target, UInt64.Parse(value));
						break;
					case StructProperty.Kind.S64:
						property.SetValue<T, long>(target, Int64.Parse(value));
						break;
					case StructProperty.Kind.F32:
						property.SetValue<T, float>(target, Single.Parse(value));
						break;
					case StructProperty.Kind.F32_ARRAY:
					{
						string[] parts = value.Split(new char[1] { ';' });
						if (parts.Length > 1)
						{
							float[] values = new float[parts.Length - 1];
							for (int j = 0; j < parts.Length - 1; j++)
							{
								values[j] = Single.Parse(parts[j]);
							}

							propertys[i].SetValue<T, float[]>(target, values);
						}
					}

						break;
					case StructProperty.Kind.BOOL:
						property.SetValue<T, bool>(target, value == "true");
						break;
					case StructProperty.Kind.B8:
					case StructProperty.Kind.B16:
					case StructProperty.Kind.B32:
					case StructProperty.Kind.B64:
					case StructProperty.Kind.FLAG32:
					case StructProperty.Kind.FLAG64:
						if (property.property.PropertyType.IsClass)
						{
							StructProperty current = propertys[i];
							object created = Activator.CreateInstance(propertys[i].property.PropertyType, new object[1] { Int32.Parse(value) });
							current.property.SetValue(target, created, null);
						}
						else
						{
							switch (propertys[i].kind)
							{
								case StructProperty.Kind.B8:
									propertys[i].SetValue<T, byte>(target, Byte.Parse(value));
									break;
								case StructProperty.Kind.B16:
									propertys[i].SetValue<T, ushort>(target, UInt16.Parse(value));
									break;
								case StructProperty.Kind.B32:
									propertys[i].SetValue<T, uint>(target, UInt32.Parse(value));
									break;
								case StructProperty.Kind.B64:
									propertys[i].SetValue<T, ulong>(target, UInt64.Parse(value));
									break;
								case StructProperty.Kind.FLAG32:
									propertys[i].SetValue<T, int>(target, Int32.Parse(value));
									break;
								case StructProperty.Kind.FLAG64:
									propertys[i].SetValue<T, long>(target, Int64.Parse(value));
									break;
							}
						}

						break;
					case StructProperty.Kind.NONE:
						property.property.SetValue(target, value, null);
						break;
				}
			}

			return instance;
		}

		public StructTemplate()
		{
		}
	}
}
