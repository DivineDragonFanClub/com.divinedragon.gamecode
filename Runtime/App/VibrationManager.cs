using System;
using System.Collections.Generic;
using nn.hid;

namespace App
{
	public class VibrationManager
	{
		public class VibHandle
		{
			private const int DEVICE_COUNT_MAX = 2;
			private int m_deviceCount;
			private VibrationDeviceHandle[] m_deviceHandles;
			private VibrationDeviceInfo[] m_deviceInfos;
			private VibrationValue m_value;
			private float m_amplitudeMagnitude;
			private VibrationFile m_file;
			private int m_sample;
			private bool m_sampleLoop;
			public VibHandle()
			{
				m_deviceCount = 0;
				m_deviceHandles = new VibrationDeviceHandle[2];
				m_deviceInfos = new VibrationDeviceInfo[2];
				m_value = VibrationValue.Make();
				m_file = null;
				m_sample = 0;
				m_sampleLoop = false;
			}

			public void SetupPad(NpadId npadId, NpadStyle npadStyle)
			{
				m_deviceCount = Vibration.GetDeviceHandles(m_deviceHandles, 2, npadId, npadStyle);
				for (int i = 0; i < m_deviceCount; i++)
				{
					Vibration.InitializeDevice(m_deviceHandles[i]);
					Vibration.GetDeviceInfo(ref m_deviceInfos[i], m_deviceHandles[i]);
				}
			}

			public void Update()
			{
				if (m_file != null)
				{
					m_value.Clear();
					if (m_sample >= m_file.Length)
					{
						if (m_sampleLoop)
						{
							m_sample = 0;
						}
						else
						{
							m_file = null;
						}
					}

					if (m_file != null)
					{
						VibrationFileParserContext context = m_file.Context;
						nn.hid.VibrationFile.RetrieveValue(ref m_value, m_sample, ref context);
						m_value.amplitudeLow = m_amplitudeMagnitude * m_value.amplitudeLow;
						m_value.amplitudeHigh = m_value.amplitudeHigh * m_amplitudeMagnitude;
						if (m_sample % 10 == 0)
						{
							m_sample++;
						}

						m_sample += 3;
					}
				}

				for (int i = 0; i < m_deviceCount; i++)
				{
					Vibration.SendValue(m_deviceHandles[i], m_value);
				}
			}
		}

		// Field initializers lost by the decomp (the constructor clears the dictionary and SetupPad uses the handle).
		private Dictionary<string, VibrationFile> m_vibrationFileDictionary = new Dictionary<string, VibrationFile>();
		private VibHandle m_handle = new VibHandle();
		private IDisposable m_Stop;
		public VibrationManager()
		{
			m_vibrationFileDictionary.Clear();
#if UNITY_EDITOR || !UNITY_SWITCH
			// Viewer: the Switch rumble files (StreamingAssets/Vibration/*.bnvib) are not part of the project.
			string folder = Ut.GetStreamingAssetsPath() + "/Vibration";
			string[] files = System.IO.Directory.Exists(folder) ? System.IO.Directory.GetFiles(folder, "*.bnvib") : new string[0];
#else
			string[] files = System.IO.Directory.GetFiles(Ut.GetStreamingAssetsPath() + "/Vibration", "*.bnvib");
#endif
			foreach (string file in files)
			{
				string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(file);
				VibrationFile vibrationFile = new VibrationFile();
				if (vibrationFile.Load("Vibration/" + fileNameWithoutExtension + ".bnvib"))
				{
					m_vibrationFileDictionary.Add(fileNameWithoutExtension, vibrationFile);
				}
			}
		}

		public void Update()
		{
			m_handle.Update();
		}

		public void SetupPad(NpadId npadId, NpadStyle npadStyle)
		{
			m_handle.SetupPad(npadId, npadStyle);
		}
	}
}
