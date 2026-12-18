using System;
using System.Collections.Generic;

namespace App
{
	public class MapInspectors : SingletonClass<MapInspectors>
	{
		public static List<MapInspector> Inspectors
		{
			get
{return default;}		}

		public static bool IsEnable(MapInspector.Kind kind, Unit from, Unit to)
{return default;}	}
}
