using System.Text;
using System.Threading;

public class StrOpe
{
	private static StrOpe instance;
	private static Thread singletonThread;
	private StringBuilder sb;
	private char[] chars;

	public static StrOpe i
	{
		get
		{
			if (singletonThread == null)
			{
				singletonThread = Thread.CurrentThread;
			}

			if (singletonThread == Thread.CurrentThread)
			{
				instance.sb.Length = 0;
				return instance;
			}

			return new StrOpe(64);
		}
	}

	static StrOpe()
	{
		instance = new StrOpe(0x400);
	}

	private StrOpe(int capacity)
	{
		sb = new StringBuilder(capacity);
		chars = new char[capacity];
	}

	public override string ToString()
	{
		return sb.ToString();
	}

	public static implicit operator string (StrOpe t)
	{
		return t.ToString();
	}

	public static StrOpe operator +(StrOpe t, int v)
	{
		t.sb.Append(v);
		return t;
	}

	public static StrOpe operator +(StrOpe t, string str)
	{
		t.sb.Append(str);
		return t;
	}
}
