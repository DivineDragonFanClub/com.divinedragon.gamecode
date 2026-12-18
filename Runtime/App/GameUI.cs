using UnityEngine;

namespace App
{
	public class GameUI : SingletonMonoBehaviour<GameUI>
	{
		public enum Priority
		{
			MapUnit = -200,
			MapUI = -100,
			UnitInfo = -50,
			Default = 0,
			LevelUp = 10,
			TerrainInfo = 50,
			BasicMenu = 500,
			TitleBar = 600,
			Tutorial = 700,
			Help = 800,
			Telop = 1000,
			Movie = 1050,
			Achieve = 1100,
			TalkUI = 1100,
			Fade = 1200,
			Dialog = 1500,
			Debug = 2000
		}

		public const string UnknownName = "Unknown";

		public static GameObject GetCanvas(string name, Priority priority = Priority.Default)
		{
			Transform child = SingletonMonoBehaviour<GameUI>.Instance.transform.Find(name);
			if (child != null)
			{
				return child.gameObject;
			}

			return TryCreateCanvas(SingletonMonoBehaviour<GameUI>.Instance.gameObject, name, priority);
		}

		private static GameObject TryCreateCanvas(GameObject parent, string name, Priority priority)
		{
			GameObject gameObject = PublicObject.Instantiate("RootCanvas", parent);
			if (!gameObject)
			{
				return null;
			}

			gameObject.name = name;
			if (priority != Priority.Default && gameObject.TryGetComponent<Canvas>(out Canvas canvas))
			{
				canvas.sortingOrder = (int)priority;
			}

			return gameObject;
		}

		public GameUI()
		{
		}
	}
}
