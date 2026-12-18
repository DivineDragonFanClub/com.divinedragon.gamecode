// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Runtime.InteropServices;

namespace nn.audio
{
	public static class AudioDevice
	{
		public enum AudioDeviceName
		{
			StereoJackOutput,
			BuiltInSpeakerOutput,
			TvOutput,
			UsbDeviceOutput
		}

		public const float OutputVolumeMax = 128f;
		public const float OutputVolumeMin = 0f;
		[PreserveSig]
		public static bool SetOutputVolume(AudioDeviceName deviceName, float volume){return default(bool);}		[PreserveSig]
		public static AudioDeviceName InitNotificationForOutput(){return default(AudioDeviceName);}		[PreserveSig]
		public static AudioDeviceName TickNotificationForOutput(){return default(AudioDeviceName);}	}
}
