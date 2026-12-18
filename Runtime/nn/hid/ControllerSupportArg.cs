// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using nn.util;

namespace nn.hid
{
	public struct ControllerSupportArg
	{
		public struct Color4u8Array8 : IList<Color4u8>, ICollection<Color4u8>, IEnumerable<Color4u8>, IEnumerable
		{

			public Color4u8 this[int index]
			{
				get
{return default;}				set
{}}

			public int Count
			{
				get
{return default;}}

			public bool IsReadOnly
			{
				get
{return default;}}

			public bool Contains(Color4u8 item)
{return default;}			public int IndexOf(Color4u8 item)
{return default;}			public void CopyTo(Color4u8[] array, int arrayIndex)
{}			public IEnumerator<Color4u8> GetEnumerator()
{yield break;}			IEnumerator IEnumerable.GetEnumerator()
{yield break;}			public void Add(Color4u8 item)
{}			public void Clear()
{}			public void Insert(int index, Color4u8 item)
{}			public bool Remove(Color4u8 item)
{return default;}			public void RemoveAt(int index)
{}}

		private const int ExplainTextSize = 1032;
		public byte playerCountMin;
		public byte playerCountMax;
		public bool enableTakeOverConnection;
		public bool enableLeftJustify;
		public bool enablePermitJoyDual;
		public bool enableSingleMode;
		public bool enableIdentificationColor;
		public Color4u8Array8 identificationColor;
		public bool enableExplainText;
		private byte[] explainText;
		public void SetDefault()
{}
		public override string ToString()
{return default(string);}	}
}
