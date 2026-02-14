using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 可变的Int类型
    /// </summary>
    public struct VInt
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public VInt(UInt64 value)
        {
            this.Value = value;
            this.Length = LengthFromValue(value);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public VInt(UInt64 value, Int32 length)
        {
            if (length < 1 || length > 8)
                throw new ArgumentOutOfRangeException(nameof(length));
            //Value = encodedValue & DataBitsMask[length];
            this.Value = value;
            this.Length = length;
        }

        /// <summary>
        /// 数值
        /// </summary>
        public UInt64 Value { get;  set; }
        /// <summary>
        /// 数值的字节长度
        /// </summary>
        public Int32 Length { get; private set; }
        /// <summary>
        /// 获取编码后的数据
        /// </summary>
        /// <returns></returns>
        public UInt64 GetEncodedValue()
        {
            var sizeMarker = 1UL << (7 * this.Length);
            return this.Value | sizeMarker;
        }

        /// <summary>
        /// 根据第一个字节判断整数的长度
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Int32 LengthFromFirstByte(Byte value)
        {
            Int32 length = 0;
            while(((value << length) & 0x80) == 0) { length++; }
            return length;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Int32 LengthFromValue(UInt64 value)
        {
            int length = 0;
            while (DataBitsMask[++length] <= value) { }
            return length;
        }
        /// <summary>
        /// 强制长度
        /// </summary>
        /// <param name="length"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void ForceLength(Int32 length)
        {
            if (length <= 0 || length > 8) 
                throw new ArgumentOutOfRangeException("Length out of range [1,8].");
            this.Length = length; 
        }

        
        /// <summary>
        /// Maps length to data bits mask
        /// </summary>
        private static readonly ulong[] DataBitsMask =
        {
            (1L << 0) - 1,
            (1L << 7) - 1,
            (1L << 14) - 1,
            (1L << 21) - 1,
            (1L << 28) - 1,
            (1L << 35) - 1,
            (1L << 42) - 1,
            (1L << 49) - 1,
            (1L << 56) - 1
        };
        /// <summary>
        /// 
        /// </summary>
        private static readonly sbyte[] ExtraBytesSize =
        { 4, 3, 2, 2, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0 };


        /// <summary>
        /// Creates VInt for unknown size (all databits are 1's)
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static VInt UnknownSize(int length)
        {
            if (length < 0 || length > 8)
                throw new ArgumentOutOfRangeException(nameof(length));

            var sizeMarker = 1UL << (7 * length);
            var dataBits = (1UL << (7 * length)) - 1;
            return FromEncoded(sizeMarker | dataBits);
        }

        /// <summary>
        /// Constructs the VInt value from its encoded form
        /// </summary>
        /// <param name="encodedValue"></param>
        /// <returns></returns>
        public static VInt FromEncoded(ulong encodedValue)
        {
            if (encodedValue == 0)
                throw new ArgumentException("Zero is not a correct value", nameof(encodedValue));

            var mostSignificantOctetIndex = 7;
            while ((encodedValue >> mostSignificantOctetIndex * 8) == 0x0)
            {
                mostSignificantOctetIndex--;
            }

            var marker = (byte)((encodedValue >> mostSignificantOctetIndex * 8) & 0xff);
            var extraBytes = (marker >> 4 > 0) ? ExtraBytesSize[marker >> 4] : 4 + ExtraBytesSize[marker];

            if (extraBytes != mostSignificantOctetIndex)
                throw new ArgumentException("Width marker does not match its position", nameof(encodedValue));
           
            var result = new VInt(encodedValue & DataBitsMask[extraBytes + 1]);
            result.ForceLength(extraBytes + 1);
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (!(obj is VInt)) return false;
            return ((VInt)obj).Value == this.Value && ((VInt)obj).Length == this.Length;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return this.Value.GetHashCode();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"VInt: {this.Value.ToString("X")}, Length:{this.Length}";
        }
        /// <summary>
        /// 读取Vint
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="maxLength"></param>
        /// <returns></returns>
        public static VInt Read(EbmlStream stream, Int32 maxLength = 8)
        {
            var buffer = new Byte[maxLength];
            if (stream.Read(buffer, 0, 1) == 0)
            {
                throw new EndOfStreamException();
            }
            if (buffer[0] == 0)
                throw new FormatException("Length bigger than 8 is not supported");
            var extraBytes = (buffer[0] & 0xf0) != 0 ? ExtraBytesSize[buffer[0] >> 4] : 4 + ExtraBytesSize[buffer[0]];
            if (extraBytes + 1 > maxLength)
                throw new FormatException($"Expected VInt with a max length of {maxLength}. Got {extraBytes + 1}");

            if (stream.Read(buffer, 1, extraBytes) != extraBytes)
            {
                throw new EndOfStreamException();
            }
            ulong encodedValue = buffer[0];
            for (var i = 0; i < extraBytes; i++)
            {
                encodedValue = encodedValue << 8 | buffer[i + 1];
            }
            return FromEncoded(encodedValue);

        }

        /// <summary>
        /// 写入Vint
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Int32 Write(EbmlStream stream, VInt value)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            var buffer = new byte[value.Length];

            int p = value.Length;
            UInt64 encodedValue = value.GetEncodedValue(); 
            for (var data = encodedValue; --p >= 0; data >>= 8)
            {
                buffer[p] = (byte)(data & 0xff);
            }
            stream.Write(buffer, 0, buffer.Length);
            return buffer.Length;
        }

        #region Operators
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(VInt left, VInt right)
        {
            if (ReferenceEquals(left, null) == true && ReferenceEquals(right, null) == true) return true;
            if (ReferenceEquals(left, null) == true || ReferenceEquals(right, null) == true) return false;
            return ((left.Length == right.Length) && (left.Value == right.Value));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(VInt left, VInt right)
        {
            return !(left == right);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator Byte(VInt value)
        {
            return (Byte)value.Value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator UInt16(VInt value)
        {
            return (UInt16)value.Value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator UInt32(VInt value)
        {
            return (UInt32)value.Value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator UInt64(VInt value)
        {
            return (UInt64)value.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator Int16(VInt value)
        {
            return (Int16)value.Value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator Int32(VInt value)
        {
            return (Int32)value.Value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static explicit operator Int64(VInt value)
        {
            return (Int64)value.Value;
        }
        #endregion
    }
}
