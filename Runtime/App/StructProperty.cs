using System.Reflection;
using System.Runtime.CompilerServices;

namespace App
{
	public class StructProperty
	{
		public enum Kind
		{
			PUBLIC_STRING,
			STRING,
			STRING_ARRAY,
			PUBLIC_LABEL,
			PUBLIC_ARRAY,
			PUBLIC_FILE,
			U8,
			U8_ARRAY,
			S8,
			S8_ARRAY,
			U16,
			S16,
			U32,
			S32,
			S32_ARRAY,
			U64,
			S64,
			F32,
			F32_ARRAY,
			BOOL,
			B8,
			B16,
			B32,
			B64,
			FLAG32,
			FLAG64,
			NONE
		}

		public Kind kind { get; private set; }
		public PropertyInfo property { get; private set; }
		public PropertyInfo objProperty { get; private set; }
		public bool isStruct { get; private set; }
		public bool isSetter { get; private set; }
		public object setter { get; private set; }

		public bool SetObjProperty(PropertyInfo info)
		{
			objProperty = info;
			if (info != null)
			{
				isStruct = true;
				return true;
			}

			return false;
		}

		public bool SetProperty(PropertyInfo info)
		{
			property = info;
			return info != null;
		}

		public bool SetKind<T>(Kind kind)
			where T : class
		{
			this.kind = kind;
			return kind != Kind.NONE;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetValue<T, TProp>(object obj, TProp value)
			where T : class
		{
			if (!isSetter)
			{
				if (obj.GetType() == typeof(T) && property.PropertyType == typeof(TProp))
				{
					setter = (System.Action<T, TProp>)System.Delegate.CreateDelegate(typeof(System.Action<T, TProp>), property.GetSetMethod(true));
				}

				isSetter = true;
			}

			if (setter == null)
			{
				property.SetValue(obj, value, null);
				return;
			}

			((System.Action<T, TProp>)setter)((T)obj, value);
		}

		public static Kind GetKind(string name)
		{
			if (name == null)
			{
				return Kind.NONE;
			}

			switch (name)
			{
				case "PublicString":
					return Kind.PUBLIC_STRING;
				case "string":
					return Kind.STRING;
				case "string[]":
					return Kind.STRING_ARRAY;
				case "PublicLabel":
					return Kind.PUBLIC_LABEL;
				case "PublicArray":
					return Kind.PUBLIC_ARRAY;
				case "PublicFile":
					return Kind.PUBLIC_FILE;
				case "u8":
					return Kind.U8;
				case "u8[]":
					return Kind.U8_ARRAY;
				case "s8":
				case "r8":
					return Kind.S8;
				case "s8[]":
					return Kind.S8_ARRAY;
				case "u16":
					return Kind.U16;
				case "s16":
				case "r16":
					return Kind.S16;
				case "u32":
				case "uint":
					return Kind.U32;
				case "s32":
				case "r32":
				case "int":
					return Kind.S32;
				case "s32[]":
				case "int[]":
					return Kind.S32_ARRAY;
				case "u64":
					return Kind.U64;
				case "s64":
					return Kind.S64;
				case "f32":
				case "float":
					return Kind.F32;
				case "f32[]":
				case "float[]":
					return Kind.F32_ARRAY;
				case "bool":
					return Kind.BOOL;
				case "b8":
					return Kind.B8;
				case "b16":
					return Kind.B16;
				case "b32":
					return Kind.B32;
				case "b64":
					return Kind.B64;
				case "flag":
				case "flag32":
					return Kind.FLAG32;
				case "flag64":
					return Kind.FLAG64;
				default:
					return Kind.NONE;
			}
		}

		public StructProperty()
		{
			kind = Kind.NONE;
		}
	}
}
