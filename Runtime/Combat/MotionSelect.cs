using UnityEngine;

namespace Combat
{
	internal class MotionSelect
	{
		public static int SuggestDamage(Phase phase, AnimationEvent ev)
		{
			int hash = 0xd16b2c9;
			if (ev == null)
			{
				return hash;
			}

			if (ev.HitIsDummy())
			{
				return -0x622edd34;
			}

			Vector3 slashDir = ev.HitSlashDir();
			DirUt.VecToDir2(in slashDir, out Dir dir1, out Dir dir2);
			if (dir1 == Dir.Up || dir2 == Dir.Up)
			{
				return hash;
			}

			if (dir1 == Dir.Down || dir2 == Dir.Down)
			{
				return 0x347fb12b;
			}

			return -0x622edd34;
		}

		public static (int, PreloadAnims) SelectDie(CharacterAppearance ap, Phase phase)
		{
			CharacterAnimset animSet = ap.AnimSet;
			int hash = -0x24ecfa2b;
			PreloadAnims anims;
			if (animSet == null)
			{
				anims = PreloadAnims.Ready | PreloadAnims.DieB | PreloadAnims.DamageMidB;
			}
			else if (animSet.HasDie())
			{
				if (phase.detail.Any(Phase.Detail.StandingDie))
				{
					anims = PreloadAnims.Ready | PreloadAnims.DamageHigh | PreloadAnims.DamageMidB;
					hash = 0x5a9948eb;
				}
				else
				{
					if (phase.detail.Any(Phase.Detail.EngageAttack))
					{
						CombatWorld world = CombatWorld.Instance;
						if (world != null && world.Record != null)
						{
							bool? lastBoss = world.Record.CombatStyle.Any(CombatStyle.LastBoss);
							if (lastBoss.HasValue)
							{
								lastBoss = lastBoss.GetValueOrDefault();
							}
						}
					}

					if (AnimName.IsFlying(ap[10].Name))
					{
						anims = PreloadAnims.Ready | PreloadAnims.DieL | PreloadAnims.DieB | PreloadAnims.DamageMidB;
						hash = -0x24ecfa2b;
					}
					else
					{
						// Blob <PrivateImplementationDetails>.27D39628 from global-metadata.dat (decomp printed { DieB, DieR, DieL })
						hash = animSet.SelectRandom(0, new int[3] { Hash.DieB, Hash.DieL, Hash.DieR });
						anims = PreloadAnimsEx.HashToBit(hash) | PreloadAnims.Ready | PreloadAnims.DamageMidB;
					}
				}
			}
			else
			{
				hash = 0x2e14b7ef;
				if (animSet.Has(hash))
				{
					anims = PreloadAnims.Win | PreloadAnims.WinLoop | PreloadAnims.Ready | PreloadAnims.DamageMidB;
				}
				else
				{
					hash = 0x5a9948eb;
					if (animSet.Has(hash))
					{
						anims = PreloadAnims.Ready | PreloadAnims.DamageHigh | PreloadAnims.DamageMidB;
					}
					else
					{
						hash = 0;
						anims = PreloadAnims.Ready | PreloadAnims.DamageMidB;
					}
				}
			}

			return (hash, anims);
		}

		public MotionSelect()
		{
		}
	}
}
