using System.Collections.Generic;

namespace App
{
	public class MapBackupList : List<MapBackup>
	{
		private const int Version = 1;
		public MapBackupList() : base(0x400)
		{
		}
	}
}
