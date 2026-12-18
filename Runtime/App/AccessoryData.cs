using System;

namespace App
{
	public class AccessoryData : StructData<AccessoryData>
	{
		public enum Kinds
		{
			Body,
			Head,
			Face,
			Back,
			Num
		}

		[Flags]
		public enum Masks
		{
			Body = 1,
			Head = 2,
			Face = 4,
			Back = 8
		}

		public string Aid { get; private set; }
		public string Name { get; private set; }
		public string Help { get; private set; }
		public string NameM { get; private set; }
		public string HelpM { get; private set; }
		public string NameF { get; private set; }
		public string HelpF { get; private set; }
		public bool First { get; private set; }
		public bool Amiibo { get; private set; }
		public string CondtionCid { get; private set; }
		public Gender CondtionGender { get; private set; }
		public string[] CondtionSkills { get; private set; }
		public string Gid { get; private set; }
		public string Asset { get; private set; }
		public int Price { get; private set; }
		public int Iron { get; private set; }
		public int Steel { get; private set; }
		public int Silver { get; private set; }
		public Masks Mask { get; private set; }
		public Kinds Kind { get; private set; }
		public GodData GodData { get; private set; }

		private string FlagName;
		public static void Load()
		{
			StructData<AccessoryData>.Load("Item", "アクセサリ", null);
		}

		public override void OnBuild()
		{
			Kind = Kinds.Num;
			if ((Mask & Masks.Body) != 0)
			{
				Kind = Kinds.Body;
			}
			else if ((Mask & Masks.Head) != 0)
			{
				Kind = Kinds.Head;
			}
			else if ((Mask & Masks.Face) != 0)
			{
				Kind = Kinds.Face;
			}
			else if ((Mask & Masks.Back) != 0)
			{
				Kind = Kinds.Back;
			}

			if (string.IsNullOrEmpty(Name))
			{
				FlagName = null;
				return;
			}

			FlagName = string.Concat("G_所持_", Aid);
		}

		public override void OnCompleted()
		{
			GodData = StructData<GodData>.TryGet(Gid);
		}

		public AccessoryData()
		{
			;
		}
	}
}
