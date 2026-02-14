using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// H.265 Nalu包头
    /// </summary>
    public class H265NaluHeader : IBitSerializable
    {
        //+---------------+---------------+
        //|0|1|2|3|4|5|6|7|0|1|2|3|4|5|6|7|
        //+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
        //|F|   Type    |  LayerId  | TID |
        //+-------------+-----------------+

        /// <summary>
        /// F: 1 bit 
        /// forbidden_zero_bit.  Required to be zero in [HEVC].  Note that the
        /// inclusion of this bit in the NAL unit header was to enable
        /// transport of HEVC video over MPEG-2 transport systems (avoidance
        /// of start code emulations)
        /// </summary>
        public Int32 F { get; private set; }
        /// <summary>
        /// Type: 6 bits
        /// nal_unit_type.  This field specifies the NAL unit type as defined
        /// in Table 7-1 of [HEVC].  If the most significant bit of this field
        /// of a NAL unit is equal to 0 (i.e., the value of this field is less
        /// than 32), the NAL unit is a VCL NAL unit.  Otherwise, the NAL unit
        /// is a non-VCL NAL unit.  For a reference of all currently defined
        /// NAL unit types and their semantics, please refer to Section 7.4.2in [HEVC].
        /// </summary>
        public H265NaluType Type { get; private set; }
        /// <summary>
        ///  6 bits
        ///  nuh_layer_id.  Required to be equal to zero in [HEVC].  It is
        ///  anticipated that in future scalable or 3D video coding extensions
        ///  of this specification, this syntax element will be used to
        ///  identify additional layers that may be present in the CVS, wherein
        ///  a layer may be, e.g., a spatial scalable layer, a quality scalable
        ///  layer, a texture view, or a depth view.
        /// </summary>
        public Int32 LayerId { get; private set; }
        /// <summary>
        /// 3 bits
        /// nuh_temporal_id_plus1.  This field specifies the temporal
        /// identifier of the NAL unit plus 1.  The value of TemporalId is
        /// equal to TID minus 1.  A TID value of 0 is illegal to ensure that
        /// there is at least one bit in the NAL unit header equal to 1, so to
        /// enable independent considerations of start code emulations in the
        /// NAL unit header and in the NAL unit payload data.
        /// </summary>
        public Int32 TID { get; private set; }   
        /// <summary>
        /// ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            //             StringBuilder builder = new StringBuilder();
            //             builder.AppendLine(string.Format("F: {0}", this.F));
            //             builder.AppendLine(string.Format("NRI: {0}", this.NRI));
            //             builder.AppendLine(string.Format("Type: {0}", this.Type));
            //             return builder.ToString();
            return String.Format("F: {0} LayerId: {1} Type:{2} TID:{3}", this.F, this.LayerId, this.Type, this.TID);
        }
        /// <summary>
        /// 获取字节数组长度
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return 2;
        }
        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.F = reader.ReadBit();
            this.Type = (H265NaluType)reader.ReadBits(6);
            this.LayerId = reader.ReadBits(6);
            this.TID = reader.ReadBits(3);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.F);
            writer.WriteBits((Int32)this.Type, 6);
            writer.WriteBits((Int32)this.LayerId, 6);
            writer.WriteBits((Int32)this.TID, 3);
            return;
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (BitWriter writer = new BitWriter(ms))
                {
                    this.WriteBitFormat(writer);
                }
                return ms.ToArray();
            }
        }
    }
}
