using System;

namespace App
{
	internal class BitFieldHelper
	{

		public static string GetByNames(Type srcType, long srcValue)
		{
			System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
			System.Reflection.BindingFlags flags = srcType.IsEnum ? (System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public) : (System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			Type type = srcType;
			while (type != null)
			{
				System.Reflection.FieldInfo[] fields = type.GetFields(flags);
				for (int i = 0; i < fields.Length; i++)
				{
					System.Reflection.FieldInfo field = fields[i];
					object value;
					if (srcType.IsEnum)
					{
						value = field.GetValue(null);
					}
					else
					{
						if (!field.IsStatic || field.IsInitOnly)
						{
							continue;
						}

						value = field.GetValue(null);
						if (!(value is int) && !(value is long))
						{
							continue;
						}
					}

					long fieldValue = Convert.ToInt64(value);
					ulong bits = (ulong)fieldValue;
					bits -= (bits >> 1) & 0x5555555555555555UL;
					bits = (bits & 0x3333333333333333UL) + ((bits >> 2) & 0x3333333333333333UL);
					if ((((bits + (bits >> 4)) & 0xF0F0F0F0F0F0F0FUL) * 0x101010101010101UL) >> 56 == 1 && (fieldValue & srcValue) != 0)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(", ");
						}

						stringBuilder.Append(field.Name);
					}
				}

				type = srcType.IsEnum ? null : type.BaseType;
			}

			return stringBuilder.ToString();
		}

		public BitFieldHelper()
		{
		}
	}
}
