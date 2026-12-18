using UnityEngine;

namespace Combat
{
	internal static class Layer
	{
		public static class Mask
		{
			public static int Ground { get; private set; }
			public static int Objects { get; private set; }
			public static int Border { get; private set; }
			public static int Camera { get; private set; }
			public static int Hideable { get; private set; }

			public static void Initialize()
			{
				Objects = LayerMask.GetMask(new string[1] { "Camera_Occlusion" });
				Ground = LayerMask.GetMask(new string[2] { "Height_Detail", "Height_Slope" });
				Border = LayerMask.GetMask(new string[1] { "Combat_Border" });
				Camera = LayerMask.GetMask(new string[1] { "Camera_Occlusion" });
				Hideable = LayerMask.GetMask(new string[1] { "Camera_Transparent" });
			}
		}

		public static class Shift
		{
			public static int Renderer { get; private set; }
			public static int Character { get; private set; }
			public static int Invisible { get; private set; }
			public static int Ground { get; private set; }
			public static int Shadow { get; private set; }

			private static int contact;
			public static int Border { get; private set; }
			public static int RedBorder { get; private set; }

			public static int ArrowsBeforeHit
			{
				get
				{
					return Renderer;
				}
			}

			public static int ArrowsAfterHit
			{
				get
				{
					return contact;
				}
			}

			public static void Initialize()
			{
				Renderer = LayerMask.NameToLayer("Combat_Render");
				Character = LayerMask.NameToLayer("Combat_Character");
				Invisible = LayerMask.NameToLayer("Puppet");
				Ground = LayerMask.NameToLayer("Height_Detail");
				contact = LayerMask.NameToLayer("Map_Unit");
				Shadow = LayerMask.NameToLayer("Map_Detail");
				Border = LayerMask.NameToLayer("Combat_Border");
				RedBorder = LayerMask.NameToLayer("Combat_Border");
			}
		}

		[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.AfterSceneLoad)]
		public static void Initialize()
		{
			Layer.Mask.Initialize();
			Layer.Shift.Initialize();
		}
	}
}
