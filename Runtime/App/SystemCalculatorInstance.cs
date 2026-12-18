namespace App
{
	public class SystemCalculatorInstance<T> : SystemCalculator where T : SystemCalculatorInstance<T>, new()
	{
		private static T s_Instance = new T();
		public static T Instance
		{
			get
			{
				return s_Instance;
			}
		}

		public SystemCalculatorInstance()
		{
		}
	}
}
