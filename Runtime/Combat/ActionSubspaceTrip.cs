using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal class ActionSubspaceTrip : ActionBase
	{
		public override string Name
		{
			get
			{
				return "SubspaceTrip";
			}
		}

		public ActionSubspaceTrip(Character chr) : base(chr, null)
		{
		}

		public override void OnEnter()
		{
			Character c = CP;
			if (Side.IsChain(c.Side))
			{
				c = Side.ToMasterChr(c.Side);
			}

			string zone = "EmblemZone_Enm";
			if (c.GameStatus.Force.ForceType != Force.Type.Enemy)
			{
				if (c.GameStatus.EmblemIdentifier.IsNotNull())
				{
					string identifier = c.GameStatus.EmblemIdentifier;
					string name;
					if (identifier == null)
					{
						name = null;
					}
					else if (identifier == "Ede")
					{
						name = "Byl";
					}
					else if (identifier == "Tik")
					{
						name = "Mar";
					}
					else if (identifier == "Hec")
					{
						name = "Lyn";
					}
					else if (identifier == "Sen")
					{
						name = "Ike";
					}
					else if (identifier == "Cam")
					{
						name = "Cor";
					}
					else if (identifier == "Chr")
					{
						name = "Luc";
					}
					else
					{
						name = identifier;
					}

					zone = string.Concat("EmblemZone_", name);
				}
				else
				{
					zone = "EmblemZone_Mar";
					string assetName = c.Builder.Appearance[1].Name;
					if (assetName.IsNotNull() && assetName.Length >= 17)
					{
						zone = string.Concat("EmblemZone_", assetName.Substring(6, 3));
					}
				}
			}

			if (!ResourceManager.FileExists(zone))
			{
				zone = "EmblemZone_Mar";
			}

			CombatSubspaceGo subspace = new CombatSubspaceGo(zone);
			subspace.OnTripFinished.FirstOrDefault().Subscribe(delegate
			{
				bool lastBoss = CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.LastBoss);
				Character[] characters = CombatWorld.Instance.Characters;
				if (lastBoss)
				{
					for (int i = 0; i < characters.Length; i++)
					{
						Character character = characters[i];
						if (!(character == null))
						{
							character.IsVisible = true;
							character.DitherFade.SetFadeAlpha(1f);
							if (character.Side == 1 && CombatWorld.Instance.Record.GameStatus[character.Side].Person.Pid == "PID_M026_ソンブル_竜型")
							{
								float size = GameParam.GetFloat("ラスボスエンゲ技サイズ");
								Vector3 one = Vector3.one;
								character.transform.localScale = new Vector3(one.x * size, one.y * size, one.z * size);
							}
						}
					}
				}
				else
				{
					for (int j = 0; j < characters.Length; j++)
					{
						Character character2 = characters[j];
						if (!(character2 == null))
						{
							character2.IsVisible = true;
							character2.DitherFade.SetFadeAlpha(1f);
						}
					}
				}

				if (lastBoss)
				{
					GameObject gameObject = GameObject.Find(string.Concat("Effect/EngageZone_", c.GameStatus.EmblemIdentifier, "_00/Null_EF"));
					GameObject outside = GameObject.Find("MapSetting/EmblemZone_OutsideSphere");
					if (gameObject != null && outside != null)
					{
						gameObject.transform.localScale = Vector3.one + Vector3.one;
						outside.transform.localScale = Vector3.one + Vector3.one;
					}
				}

				Exit();
			});
		}
	}
}
