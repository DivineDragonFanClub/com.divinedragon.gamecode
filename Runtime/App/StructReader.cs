using System.Xml;

namespace App
{
	internal class StructReader
	{
		public static XmlReader CreateXmlReader(byte[] data)
		{
			return System.Xml.XmlReader.Create(new System.IO.MemoryStream(data));
		}

		public static StructHeader ReadHeader(XmlReader reader, string filePath, string sheetName)
		{
			if (SearchSheet(reader, sheetName))
			{
				StructHeader structHeader = new StructHeader();
				while (reader.Read())
				{
					if (reader.NodeType == XmlNodeType.Element && !(reader.LocalName != "Header"))
					{
						while (reader.Read())
						{
							if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Header")
							{
								break;
							}

							if (reader.NodeType == XmlNodeType.Element && !(reader.LocalName != "Param"))
							{
								StructHeader.Param param = new StructHeader.Param();
								param.name = reader.GetAttribute("Name");
								param.ident = reader.GetAttribute("Ident");
								param.type = reader.GetAttribute("Type");
								param.min = reader.GetAttribute("Min");
								param.max = reader.GetAttribute("Max");
								param.chg = reader.GetAttribute("Chg");
								structHeader.param.Add(param);
							}
						}

						structHeader.sheetName = sheetName;
						structHeader.filePath = filePath;
						return structHeader;
					}
				}
			}

			return null;
		}

		private static bool SearchSheet(XmlReader reader, string sheetName)
		{
			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "Book")
				{
					return false;
				}

				if (reader.NodeType == XmlNodeType.Element && !(reader.LocalName != "Sheet") && !(reader.GetAttribute("Name") != sheetName))
				{
					return true;
				}
			}

			return false;
		}

		public StructReader()
		{
		}
	}
}
