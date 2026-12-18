using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace App
{
	[Serializable]
	[DataContract]
	public class StructHeader
	{
		[Serializable]
		[DataContract]
		public class Param
		{
			[DataMember]
			private string _name;
			[DataMember]
			private string _type;
			[DataMember]
			private string _ident;
			[DataMember]
			private string _min;
			[DataMember]
			private string _max;
			[DataMember]
			private string _chg;
			public string name
			{
				get
				{
					return _name;
				}

				set
				{
					_name = value;
				}
			}

			public string type
			{
				get
				{
					return _type;
				}

				set
				{
					_type = value;
				}
			}

			public string ident
			{
				get
				{
					return _ident;
				}

				set
				{
					_ident = value;
				}
			}

			public string min
			{
				get
				{
					return _min;
				}

				set
				{
					_min = value;
				}
			}

			public string max
			{
				get
				{
					return _max;
				}

				set
				{
					_max = value;
				}
			}

			public string chg
			{
				get
				{
					return _chg;
				}

				set
				{
					_chg = value;
				}
			}

			public Param()
			{
				_name = "default";
				_type = "default";
				_ident = "default";
				_min = "default";
				_max = "default";
				_chg = "default";
			}
		}

		[DataMember]
		public List<Param> param { get; set; }

		[DataMember]
		public string sheetName { get; set; }

		[DataMember]
		public string filePath { get; set; }

		public StructHeader()
		{
			param = new List<Param>();
		}

		public List<StructProperty> GetPropertys<T>()
			where T : class
		{
			Type type = typeof(T);
			List<StructProperty> list = new List<StructProperty>();
			foreach (Param item in param)
			{
				StructProperty property = new StructProperty();
				string[] names = item.ident.Split(new char[] { '.' });
				if (names.Length == 1)
				{
					property.SetProperty(type.GetProperty(item.ident));
				}
				else if (property.SetObjProperty(type.GetProperty(names[0])))
				{
					property.SetProperty(property.objProperty.PropertyType.GetProperty(names[1]));
				}

				property.SetKind<T>(StructProperty.GetKind(item.type));
				list.Add(property);
				if (property.kind != StructProperty.Kind.PUBLIC_ARRAY && property.kind != StructProperty.Kind.PUBLIC_FILE && property.property == null)
				{
					throw new Exception(string.Format(filePath + "_" + sheetName + "_" + item.ident + "が見つかりません"));
				}
			}

			return list;
		}

		public string GetArrayIdent()
		{
			foreach (Param item in param)
			{
				if ("PublicArray" == item.type)
				{
					return item.ident;
				}
			}

			return "";
		}
	}
}
