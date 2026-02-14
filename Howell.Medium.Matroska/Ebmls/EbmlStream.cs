using Howell.DotNet.Extensions.GB;
using Howell.DotNet.Extensions.IO;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Core;
using System.IO;
using System.Text;
using System.Xml;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// Embl流
    /// </summary>
    public class EbmlStream : IDisposable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static EbmlStream CreateFileStream(String filePath)
        {
            return new EbmlStream(System.IO.File.Open(filePath, FileMode.Create));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public EbmlStream(Stream stream)
        {
            Stream = stream;
        }
        /// <summary>
        /// 数据流
        /// </summary>
        public Stream Stream { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public Int32 Write(Byte[] buffer, Int32 offset, Int32 count)
        {
            Stream.Write(buffer, offset, count);
            return count;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public Int32 Read(Byte[] buffer, Int32 offset, Int32 count)
        {
            int bytesRead = 0;
            int totalBytesRead = 0;
            do
            {
                bytesRead = Stream.Read(buffer, offset + totalBytesRead, count - totalBytesRead);
                totalBytesRead += bytesRead;
            } while (bytesRead > 0 && totalBytesRead < count);
            return totalBytesRead;
        }
        /// <summary>
        /// 写入ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Int32 Write(EbmlId id)
        {
            Byte[] buffer = id.ToArray();
            return Write(buffer, 0, buffer.Length);
        }
        /// <summary>
        /// 读取ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="EndOfStreamException"></exception>
        public Int32 Read(out EbmlId id)
        {
            Int32 fb = Stream.ReadByte();
            if (fb < 0) throw new EndOfStreamException();
            int length = EbmlId.LengthFromFirstByte((Byte)fb);
            if (length <= 1)
            {
                id = new EbmlId((uint)fb);
                return 1;
            }
            else
            {
                Byte[] buffer = new byte[length];
                buffer[0] = (Byte)fb;
                int count = Read(buffer, 1, length - 1);
                if (count != length - 1) throw new EndOfStreamException();
                id = new EbmlId(buffer.ToUInt32());
                return length;
            }
        }
        /// <summary>
        /// 写入整数数据
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Write(Int64 value, Int32 length = 0)
        {
            if (length > 8) throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0)
            {
                length = value.GetElementSize().Length;
            }
            if (value == 0 && length == 0) return 0;
            var buffer = new byte[length];
            var p = (int)length;
            for (var data = value; --p >= 0; data >>= 8)
            {
                buffer[p] = (byte)(data & 0xff);
            }
            return Write(buffer, 0, (int)length);
        }
        /// <summary>
        /// 读取整数数据
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Read(out Int64 value, Int32 length)
        {
            if (length > 8) throw new ArgumentOutOfRangeException(nameof(length));
            value = 0;
            if (length == 0) return 0;
            Byte[] buffer = new byte[length];
            Int32 readCount = Read(buffer, 0, length);
            if (readCount != length) throw new EndOfStreamException();
            long result = (sbyte)buffer[0]; // with sign extension
            for (var i = 1; i < length; i++)
            {
                result = (result << 8) | buffer[i];
            }
            value = result;
            return readCount;
        }
        /// <summary>
        /// 写入整数数据
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Write(UInt64 value, Int32 length = 0)
        {
            if (length > 8) throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0)
            {
                length = value.GetElementSize().Length;
            }
            if (value == 0 && length == 0) return 0;
            var buffer = new byte[length];
            var p = (int)length;
            for (var data = value; --p >= 0; data >>= 8)
            {
                buffer[p] = (byte)(data & 0xff);
            }
            return Write(buffer, 0, (int)length);
        }
        /// <summary>
        /// 读取整数数据
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Read(out UInt64 value, Int32 length)
        {
            if (length > 8) throw new ArgumentOutOfRangeException(nameof(length));
            value = 0;
            if (length == 0) return 0;
            Byte[] buffer = new byte[length];
            Int32 readCount = Read(buffer, 0, length);
            if (readCount != length) throw new EndOfStreamException();
            ulong result = 0;
            for (var i = 0; i < length; i++)
            {
                result = (result << 8) | buffer[i];
            }
            value = result;
            return readCount;
        }


        /// <summary>
        /// 读取VInt
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 Read(out VInt value)
        {
            value = VInt.Read(this);
            return value.Length;
        }
        /// <summary>
        /// 写入VInt
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 Write(VInt value)
        {
            return VInt.Write(this, value);
        }
        /// <summary>
        /// 读取浮点数
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Int32 Read(out Double value, Int32 length)
        {
            if (length == 4)
            {
                UInt64 l;
                Int32 readCount =  Read(out l, length);
                value = new Union { uival = (UInt32)l  }.fval;
                if (readCount != length) throw new EndOfStreamException();
                return readCount;
            }
            else if (length == 8)
            {
                UInt64 l;
                Int32 readCount = Read(out l, length);
                if (readCount != length) throw new EndOfStreamException();
                value = new Union { ulval = l }.dval;
                return readCount;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }
        }
        /// <summary>
        /// 写入浮点数
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Write(Double value, Int32 length)
        {
            if (length == 4)
            {
                var u = new Union { fval = (float)value }.uival;
                return Write(u, length);
            }
            else if (length == 8)
            {
                var u = new Union { dval = value }.ulval;
                return Write(u, length);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }
        }
        /// <summary>
        /// 读取Ascii字符串
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 Read(out String value, Int32 length)
        {
            Byte[] buffer = new byte[length];
            Int32 readCount = Read(buffer,0, length);
            if (readCount != length) throw new EndOfStreamException();
            value = System.Text.Encoding.ASCII.GetString(buffer);
            return readCount;
        }
        /// <summary>
        /// 写入Ascii字符串
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 Write(String value)
        {
            var buffer = System.Text.Encoding.ASCII.GetBytes(value);
            return Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        /// 读取UTF8字符串
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public Int32 ReadU8(out String value, Int32 length)
        {
            Byte[] buffer = new byte[length];
            Int32 readCount = Read(buffer, 0, length);
            if (readCount != length) throw new EndOfStreamException();
            value = System.Text.Encoding.UTF8.GetString(buffer);
            return readCount;
        }
        /// <summary>
        /// 写入UTF8字符串
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 WriteU8(String value)
        {
            var buffer = System.Text.Encoding.UTF8.GetBytes(value);
            return Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        /// 读取DateTime
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 Read(out DateTime value)
        {
            Int64 intValue;
            int readCount = Read(out intValue, 8);
            var utcDate = EbmlDate.MilleniumStart.AddTicks(intValue / 100);
            value = new DateTime(utcDate.Year, utcDate.Month, utcDate.Day, utcDate.Hour, utcDate.Minute, utcDate.Second, utcDate.Millisecond, DateTimeKind.Local);
            return readCount;
        }
        /// <summary>
        /// 写入DateTime
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32 Write(DateTime value)
        {
            var intValue =  (value - EbmlDate.MilleniumStart).Ticks * 100;
            return Write(intValue, 8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public Int32 ReadElement(EbmlElement element)
        {
            return element.Read(this);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public Int32 WriteElement(EbmlElement element)
        {
            return element.Write(this);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void Dispose()
        {
            if (Stream != null)
            {
                Stream.Dispose();
                Stream = null;
            }
        }
    }
}
