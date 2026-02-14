using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// Ebml的Id类型
    /// </summary>
    public class EbmlId
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public EbmlId(UInt32 value)
        {
            Length = LengthFromValue(value);
            Value = value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length">强制长度1-4</param>
        public EbmlId(UInt32 value,Int32 length)
        {
            if (length <= 0 || length > 4) throw new ArgumentOutOfRangeException("length is outof range[1,4]");
            Value = value;
            Length = length;
        }
        /// <summary>
        /// Id的数值
        /// </summary>
        public UInt32 Value { get; private set; }
        /// <summary>
        /// Id的字节长度
        /// </summary>
        public Int32 Length { get; private set; }
        /// <summary>
        /// 转换成字节数组对象
        /// </summary>
        /// <returns></returns>
        public virtual Byte[] ToArray()
        {
            Byte[] buffer = new byte[this.Length];
            var p = (int)this.Length;
            for (var data = this.Value; --p >= 0; data >>= 8)
            {
                buffer[p] = (byte)(data & 0xff);
            }
            return buffer;
        }
        /// <summary>
        /// 根据EbmlId的首个字节判断Id的字节长度
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Int32 LengthFromFirstByte(Byte value)
        {
            //0x80以上的是1个字节的ID
            if (value >= 0x80) return 1;
            else if (value >= 0x40) return 2;
            else if (value >= 0x20) return 3;
            else return 4;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Int32 LengthFromValue(UInt32 value)
        {
            if (value < 0x100)
                return 1;
            if (value < 0x10000)
                return 2;
            if (value < 0x1000000)
                return 3;
            return 4;
        }
        /// <summary>
        /// 是否有效的ID数值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsValid(UInt32 value)
        {
            if (value < 0x100)
                return value >= 0x80;
            if (value < 0x10000)
                return value >= 0x4000;
            if (value < 0x1000000)
                return value >= 0x200000;
            return value >= 0x10000000;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (!(obj is EbmlId)) return false;
            return (obj as EbmlId)?.Value == this.Value;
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
            return $"EbmlId: {this.Value.ToString("X")}, Length:{this.Length}";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(EbmlId left, EbmlId right)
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
        public static bool operator !=(EbmlId left, EbmlId right)
        {
            return !(left == right);
        }
    }
}
