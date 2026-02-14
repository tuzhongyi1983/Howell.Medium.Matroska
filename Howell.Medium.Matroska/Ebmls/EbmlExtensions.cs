using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 
    /// </summary>
    internal static class EbmlExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static UInt32 ToUInt32(this Byte[] buffer)
        {
            if(buffer.Length > 4) throw new ArgumentOutOfRangeException(nameof(buffer));
            UInt32 result = 0;
            for(int i = 0; i < buffer.Length; i++)
            {
                result = (result << 8) | buffer[i];
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static VInt GetElementSize(this UInt64 value)
        {
            if (value == 0) return new VInt(1);
            var length = 0u;
            for (var mask = UInt64.MaxValue; (value & mask) != 0 && length < 8; mask <<= 8)
            {
                length++;
            }
            return new VInt(length);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static VInt GetElementSize(this Int64 value)
        {
            if (value == 0) return new VInt(1);
            var length = value == 0 ? 0u : 1u;
            unchecked
            {
                var mask = (long)0xffffffffffffff80L;
                for (var expected = value < 0L ? mask : 0L; length < 8 && (mask & value) != expected; mask <<= 8, expected <<= 8)
                {
                    length++;
                }
            }
            return new VInt(length);
        }
    }
}
