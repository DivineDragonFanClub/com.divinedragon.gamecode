using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class Stream : IDisposable
	{
		private struct Info
		{
		}

		protected byte[] m_Buffer {[MethodImpl((MethodImplOptions)256)]
			get; [MethodImpl((MethodImplOptions)256)]
			set; }
		protected int m_Position {[MethodImpl((MethodImplOptions)256)]
			get; [MethodImpl((MethodImplOptions)256)]
			set; }

		private Stack<Info> m_Stack;
		private const uint MAGIC_CODE = 3452816845u;
		private const ulong Magic_Number_Compress = 855396746751181331uL;
		private const ushort HashCode = 61389;
		private const ushort NullCode = 52443;
		public int Position
		{
			get
			{
				return m_Position;
			}

			set
			{
				m_Position = value;
			}
		}

		public Stream()
		{
			m_Stack = new System.Collections.Generic.Stack<Info>();
			m_Buffer = null;
			m_Position = 0;
		}

		public Stream(int size)
		{
			m_Buffer = new byte[size];
			m_Position = 0;
		}

		public Stream(byte[] buffer)
		{
			m_Buffer = buffer;
			m_Position = 0;
		}

		public void Dispose()
		{
			m_Buffer = null;
			m_Position = 0;
		}

		public void Clear()
		{
			for (int i = 0; i < m_Buffer.Length; i++)
			{
				m_Buffer[i] = 0;
			}

			m_Position = 0;
		}

		public void WriteByte(byte data)
		{
			m_Buffer[m_Position++] = data;
		}

		public void WriteInt(int data)
		{
			byte[] src = BitConverter.GetBytes(data);
			Buffer.BlockCopy(src, 0, m_Buffer, m_Position, src.Length);
			m_Position += src.Length;
		}

		public void WriteBlock(byte[] data, int size)
		{
			byte[] src = BitConverter.GetBytes(size);
			Buffer.BlockCopy(src, 0, m_Buffer, m_Position, src.Length);
			int dstOffset = m_Position + src.Length;
			m_Position = dstOffset;
			Buffer.BlockCopy(data, 0, m_Buffer, dstOffset, size);
			m_Position += size;
		}

		public void WriteStream(Stream stream)
		{
			WriteBlock(stream.m_Buffer, stream.m_Position);
		}

		public void WriteString(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				data = "";
			}

			char[] chars = data.ToCharArray();
			byte[] bytes = BitConverter.GetBytes(chars.Length << 1);
			Buffer.BlockCopy(bytes, 0, m_Buffer, m_Position, bytes.Length);
			m_Position += bytes.Length;
			for (int i = 0; i < chars.Length; i++)
			{
				byte[] charBytes = BitConverter.GetBytes(chars[i]);
				Buffer.BlockCopy(charBytes, 0, m_Buffer, m_Position, charBytes.Length);
				m_Position += charBytes.Length;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool ReadBool()
		{
			if (m_Buffer.Length < m_Position + 1)
			{
				return false;
			}

			int num = m_Position;
			m_Position = num + 1;
			return System.BitConverter.ToBoolean(m_Buffer, num);
		}

		[MethodImpl((MethodImplOptions)256)]
		public byte ReadByte()
		{
			if (m_Buffer.Length < m_Position + 1)
			{
				return 0;
			}

			return m_Buffer[m_Position++];
		}

		[MethodImpl((MethodImplOptions)256)]
		public ushort ReadUshort()
		{
			byte[] buffer = m_Buffer;
			int position = m_Position;
			if (buffer.Length < position + 2)
			{
				return 0;
			}

			ushort value = (ushort)System.BitConverter.ToInt16(buffer, position);
			m_Position += 2;
			return value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int ReadInt()
		{
			if (m_Buffer.Length < m_Position + 4)
			{
				return 0;
			}

			int num = System.BitConverter.ToInt32(m_Buffer, m_Position);
			m_Position += 4;
			return num;
		}

		[MethodImpl((MethodImplOptions)256)]
		public byte[] ReadBlock()
		{
			byte[] array;
			if (m_Buffer.Length < m_Position + 4)
			{
				if (m_Position > m_Buffer.Length)
				{
					return new byte[0];
				}

				array = new byte[m_Buffer.Length - m_Position];
			}
			else
			{
				int count = BitConverter.ToInt32(m_Buffer, m_Position);
				m_Position += 4;
				if (count < 0 || m_Position + count > m_Buffer.Length)
				{
					return new byte[0];
				}

				array = new byte[count];
			}

			Buffer.BlockCopy(m_Buffer, m_Position, array, 0, array.Length);
			m_Position += array.Length;
			return array;
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ReadString()
		{
			byte[] bytes = ReadBlock();
			char[] chars = new char[bytes.Length / 2];
			if (chars.Length == 0)
			{
				return "";
			}

			for (int i = 0; i < chars.Length; i++)
			{
				chars[i] = System.BitConverter.ToChar(bytes, i * 2);
			}

			return new string (chars);
		}

		public override int GetHashCode()
		{
			return Ut.Hash_FNV_1(m_Buffer, m_Position);
		}

		[MethodImpl((MethodImplOptions)256)]
		public T ReadData<T>()
			where T : StructData<T>
		{
			int position = Position;
			ushort code = ReadUshort();
			if (code == NullCode)
			{
				return null;
			}

			if (code == HashCode)
			{
				return StructData<T>.TryGetFromHash(ReadInt());
			}

			Position = position;
			return StructData<T>.TryGet(ReadString());
		}
	}
}
