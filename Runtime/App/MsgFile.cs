using Nintendo.MessageStudio.Lib;

namespace App
{
	public class MsgFile : BinMsgFile
	{
		protected int m_reference;
		public int GetReference()
		{
			return m_reference;
		}

		public void SetReference(int refernce)
		{
			m_reference = refernce;
		}

		public void IncReference()
		{
			m_reference++;
		}

		public void DecReference()
		{
			m_reference--;
		}

		public MsgFile()
		{
		}
	}
}
