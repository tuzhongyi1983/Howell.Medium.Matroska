using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Howell.DotNet.Extensions.IO;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// 
    /// </summary>
    public class rbsp_trailing_bits : IBitSerializable
    {



        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 rbsp_stop_one_bit { get; set; }
        /// <summary>
        /// 1:bit 
        /// </summary>
        public Int32[] rbsp_alignment_zero_bit { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            rbsp_stop_one_bit = reader.ReadBit();
            rbsp_alignment_zero_bit = reader.AlignedByte();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
