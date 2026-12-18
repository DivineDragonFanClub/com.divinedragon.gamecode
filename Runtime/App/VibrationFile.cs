using nn.hid;

namespace App
{
	public class VibrationFile
	{
		private RawFileHandle m_file;
		private VibrationFileInfo m_info;
		private VibrationFileParserContext m_context;
		public VibrationFileParserContext Context
		{
			get
			{
				return m_context;
			}
		}

		public int Length
		{
			get
			{
				return m_info.sampleLength;
			}
		}

		public VibrationFile()
		{
			m_file = new RawFileHandle();
		}

		public bool Load(string filePath)
		{
			if (!m_file.Load(filePath))
			{
				return false;
			}

			byte[] data = m_file.GetData();
			int size = m_file.GetSize();
			return nn.hid.VibrationFile.Parse(ref m_info, ref m_context, data, size).IsSuccess();
		}
	}
}
