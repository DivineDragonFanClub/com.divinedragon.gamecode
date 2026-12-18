namespace App
{
	public class StructDataArrayList<T> : StructList<T> where T : StructDataArray<T>
	{
		public string ArrayName { get; private set; }
		public int ArrayHash { get; private set; }

		public StructDataArrayList(string name)
		{
			ArrayName = name;
			ArrayHash = string.IsNullOrEmpty(name) ? 0 : Ut.Hash_FNV_1(name);
		}
	}
}
