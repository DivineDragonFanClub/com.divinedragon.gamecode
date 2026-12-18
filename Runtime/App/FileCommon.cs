using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace App
{
	public class FileCommon
	{
		public enum State
		{
			None,
			Async,
			Done
		}

		protected static object s_LockObject = new object ();
		protected static Dictionary<string, FileData> s_Dictionary = new Dictionary<string, FileData>();
		protected static List<FileData> s_PreAsyncList = new List<FileData>();
		protected static List<FileData> s_PostAsyncList = new List<FileData>();
		protected static byte[] ReadAllBytes(string path)
		{
			byte[] buffer = null;
			if (File.Exists(path))
			{
				buffer = File.ReadAllBytes(path);
				if (buffer != null && Path.GetExtension(path) == ".gz")
				{
					using (MemoryStream memoryStream = new MemoryStream(buffer))
					{
						using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
						{
							byte[] array = new byte[1024];
							MemoryStream memoryStream2 = new MemoryStream();
							int count;
							while ((count = gZipStream.Read(array, 0, array.Length)) != 0)
							{
								memoryStream2.Write(array, 0, count);
							}

							buffer = memoryStream2.ToArray();
						}
					}
				}
			}

			return buffer;
		}

		protected static string GetFullPath(string path)
		{
			string text = path.Replace('\\', '/');
			if (text.IndexOf(Ut.GetStreamingAssetsPath()) == 0)
			{
				return text;
			}

			foreach (var content in DLCManager.GetAllContents())
			{
				if (text.StartsWith(DLCManager.GetStreamingAssetsDLCPath(content)))
				{
					return text;
				}
			}

			int num = text.IndexOf("StreamingAssets");
			if (num > -1)
			{
				text = text.Substring(num + "StreamingAssets".Length + 1);
			}

			return Ut.GetStreamingAssetsPath() + "/" + text;
		}

		public FileCommon()
		{
		}
	}
}
