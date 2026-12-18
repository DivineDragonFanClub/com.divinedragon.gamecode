using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public static class CharacterFactoryAsync
	{
		public static Character Create(CharacterAppearance appearance, [Optional] Transform parent, bool invisible = false)
		{
			return CreateImpl("Character", appearance, parent, invisible);
		}

		private static Character CreateImpl(string assetPath, CharacterAppearance appearance, Transform parent, bool invisible)
		{
			if (appearance == null)
			{
				appearance = new CharacterAppearance();
				appearance.SetDefaultName();
			}

			GameObject gameObject = PublicObject.Instantiate(assetPath, parent);
			Character character = gameObject is null ? null : gameObject.GetComponent<Character>();
			character.Builder.Build(appearance, invisible);
			return character;
		}
	}
}
