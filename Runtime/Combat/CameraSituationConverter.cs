using System.Collections.Generic;
using System.Runtime.InteropServices;
using Combat.SituationConverter;

namespace Combat
{
	public class CameraSituationConverter
	{
		public enum CameraLocateStyle
		{
			Normal = 2,
			M000 = 4,
			LastBoss = 8,
			LookUp = 0x100,
			High = 0x200
		}

		private List<BaseConverter> Converters { get; }
		private CameraDataSet DataSet { get; }

		public static CameraSituationConverter SetupConverter(CombatRecord record, CameraSwitch swt, CameraPositionData posData)
		{
			CameraSituationConverter converter = new CameraSituationConverter(record, swt, posData);
			if (CombatViewer.Instance != null)
			{
				converter.Converters.Add(new ConvertViewer(converter.DataSet));
			}

			if (record == null)
			{
				converter.Converters.Add(new ConvertNoRecord(converter.DataSet));
			}
			else
			{
				if (record.CombatStyle.Any(CombatStyle.EngageAttack))
				{
					converter.Converters.Add(new ConvertEngageAttack(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Crosscut))
				{
					converter.Converters.Add(new ConvertCrossCut(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Cannon))
				{
					converter.Converters.Add(new ConvertCannon(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.LastBoss))
				{
					converter.Converters.Add(new ConvertInterrupt(converter.DataSet));
					converter.Converters.Add(new ConvertLastBoss(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Training))
				{
					converter.Converters.Add(new ConvertInterrupt(converter.DataSet));
					converter.Converters.Add(new ConvertTraining(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.JobIntro))
				{
					converter.Converters.Add(new ConvertJobIntro(converter.DataSet));
				}

				converter.Converters.Add(new ConvertRefresh(converter.DataSet));
				converter.Converters.Add(new ConvertInterrupt(converter.DataSet));
				if (record.CombatStyle.Any(CombatStyle.ChainAttack))
				{
					converter.Converters.Add(new ConvertChainAttack(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.ChainGuard))
				{
					converter.Converters.Add(new ConvertChainGuard(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.FullBullet | CombatStyle.Rod))
				{
					converter.Converters.Add(new ConvertRod(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Sky))
				{
					converter.Converters.Add(new ConvertSky(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Fortress))
				{
					converter.Converters.Add(new ConvertFortress(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.ChaseArrow))
				{
					converter.Converters.Add(new ConvertChaseArrow(converter.DataSet));
				}

				if (record.CombatStyle.Any(CombatStyle.Shoot))
				{
					converter.Converters.Add(new ConvertShoot(converter.DataSet));
				}
				else
				{
					converter.Converters.Add(new ConvertBrawl(converter.DataSet));
				}
			}

			return converter;
		}

		private CameraSituationConverter(CombatRecord record, CameraSwitch swt, CameraPositionData posData)
		{
			Converters = new List<BaseConverter>();
			DataSet = new CameraDataSet(record, swt, posData);
		}

		public CameraPosition GetCameraPosition(CameraSituation situation, [Optional] string arg)
		{
			foreach (BaseConverter converter in Converters)
			{
				CameraPosition position = converter.Convert(situation, arg);
				if (position != (CameraPosition)(-1))
				{
					return position;
				}
			}

			return (CameraPosition)(-1);
		}
	}
}
