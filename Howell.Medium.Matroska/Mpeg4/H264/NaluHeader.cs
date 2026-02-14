using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Howell.DotNet.Extensions.IO;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// NAL Unit Header
    /// </summary>
    public class NaluHeader : IBitSerializable
    {
        //RFC 6184 1.1.3
        //NAL : Network Abstraction Layer

        //First byte in NALUHeader
        //+---------------+
        //|0|1|2|3|4|5|6|7|
        //+-+-+-+-+-+-+-+-+
        //|F|NRI| Type    |
        //+---------------+

        /// <summary>
        /// 默认构造
        /// </summary>
        public NaluHeader()
        {
            DefaultInit();
        }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="F"></param>
        /// <param name="NRI"></param>
        /// <param name="Type"></param>
        public NaluHeader(Int32 F, Int32 NRI, NaluType Type)
        {
            DefaultInit();
            this.F = F;
            this.NRI = NRI;
            this.Type = Type;
        }
        private void DefaultInit()
        {
            this.F = 0;
            this.NRI = 0;
            this.Type = NaluType.UNSPECIFIED;
            this.HeaderExtension = null;
            this.HeaderExtension31 = null;
        }
        /// <summary>
        /// F: 1 bit 
        /// forbidden_zero_bit. H.264规范声明设置为1指示语法违例。
        /// </summary>
        public Int32 F { get; private set; }
        /// <summary>
        /// NRI: 2 bits
        /// nal_ref_idc. 00值指示NAL单元的不用于帧间图像预测的重构参考图像。这样的NAL单元
        /// 可以被丢弃而不用冒参考
        /// 图像完整性的风险。大于0的值指示NAL单元的解码要求维护参考图像的完整性。
        /// </summary>
        public Int32 NRI { get; private set; }
        /// <summary>
        /// nal_unit_type. 本部件指定NAL单元荷载类型定义在[1]的表 7-1中和本文后面。
        /// 为了参考所有当前定义的NAL单元类型
        /// </summary>
        public NaluType Type { get; private set; }
        /// <summary>
        /// 头扩展信息
        /// NAL unit types 14 and 20 indicate the presence of three additional octets in the NAL unit header。
        /// </summary>
        public NaluHeaderExtension HeaderExtension { get; private set; }
        /// <summary>
        /// 头扩展信息31
        /// The extension mechanism utilizes the NAL unit type value 31 and is
        /// specified as follows. When the NAL unit type value is equal to 31,
        /// the one-byte NAL unit header consisting of the F, NRI, and Type
        /// fields as specified in Section 1.1.3 is extended by one additional
        /// octet, which consists of a 5-bit field named Subtype and three 1-bit
        /// fields named J, K, and L, respectively. The additional octet is
        /// shown in the following figure.
        /// </summary>
        public NaluHeaderExtension31 HeaderExtension31 { get; private set; }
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
            return String.Format("F: {0} NRI: {1} Type:{2}", this.F, this.NRI, this.Type);
        }
        /// <summary>
        /// 获取字节数组长度
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            Int32 length = 0;
            length += 1;
            if (HeaderExtension != null)
                length += HeaderExtension.GetLength();
            if (HeaderExtension31 != null)
                length += HeaderExtension31.GetLength();
            return length;
        }
        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.F = reader.ReadBit();
            this.NRI = reader.ReadBits(2);
            this.Type = (NaluType)reader.ReadBits(5);
            if (this.Type == NaluType.PREFIX_NALU || this.Type == NaluType.SLICE_LAYER_EXT)
            {
                this.HeaderExtension = new NaluHeaderExtension();
                this.HeaderExtension.ReadBitFormat(reader);
            }
            else if(this.Type == NaluType.UNSPECIFIED_31)
            {
                this.HeaderExtension31 = new NaluHeaderExtension31();
                this.HeaderExtension31.ReadBitFormat(reader);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.F);
            writer.WriteBits(this.NRI,2);
            writer.WriteBits((Int32)this.Type, 5);

            if (this.HeaderExtension != null)
            {
                this.HeaderExtension.WriteBitFormat(writer);
            }
            else if (this.HeaderExtension31 != null)
            {
                this.HeaderExtension31.WriteBitFormat(writer);
            }
            return;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte ToByte()
        {
            Byte result = 0;
            result += Convert.ToByte((this.F << 7) & 0x80);
            result += Convert.ToByte((this.NRI << 5) & 0x60);
            result += Convert.ToByte(this.Type);
            return result;
        }
    }
    /// <summary>
    /// NAL Unit Header additional
    /// </summary>
    public class NaluHeaderExtension : IBitSerializable
    {
        //RFC 6184 1.1.3
        //NAL unit types 14 and 20 indicate
        //the presence of three additional octets in the NAL unit header,
        //as shown below.

        //+---------------+---------------+---------------+
        //|0|1|2|3|4|5|6|7|0|1|2|3|4|5|6|7|0|1|2|3|4|5|6|7|
        //+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
        //|R|I|    PRID   |N| DID |  QID  | TID |U|D|O| RR|
        //+---------------+---------------+---------------+
        /// <summary>
        /// 默认构造
        /// </summary>
        public NaluHeaderExtension()
        {
            DefaultInit();
        }

        private void DefaultInit()
        {
            this.R = 0;
            this.I = 0;
            this.PRID = 0;
            this.N = 0;
            this.DID = 0;
            this.QID = 0;
            this.TID = 0;
            this.U = 0;
            this.D = 0;
            this.O = 0;
            this.RR = 0;
        }

        /// <summary>
        /// 1 bit
        /// reserved_one_bit. Reserved bit for future extension. R must
        /// be equal to 1. The value of R must be ignored by decoders.
        /// </summary>
        public Int32 R { get; private set; }
        /// <summary>
        /// 1 bit
        /// idr_flag. This component specifies whether the layer
        /// representation is an instantaneous decoding refresh (IDR) layer
        /// representation (when equal to 1) or not (when equal to 0).
        /// </summary>
        public Int32 I { get; private set; }
        /// <summary>
        /// 6 bits
        /// priority_id. This flag specifies a priority identifier for the
        /// NAL unit. A lower value of PRID indicates a higher priority.
        /// </summary>
        public Int32 PRID { get; private set; }
        /// <summary>
        /// 1 bit 
        /// no_inter_layer_pred_flag. This flag specifies, when present in
        /// a coded slice NAL unit, whether inter-layer prediction may be
        /// used for decoding the coded slice (when equal to 1) or not
        /// (when equal to 0).
        /// </summary>
        public Int32 N { get; private set; }
        /// <summary>
        /// 3 bits
        /// dependency_id. This component indicates the inter-layer coding
        /// dependency level of a layer representation. At any access
        /// unit, a layer representation with a given dependency_id may be
        /// used for inter-layer prediction for coding of a layer
        /// representation with a higher dependency_id, while a layer
        /// representation with a given dependency_id shall not be used for
        /// inter-layer prediction for coding of a layer representation
        /// with a lower dependency_id.
        /// </summary>
        public Int32 DID { get; private set; }
        /// <summary>
        /// 4 bits
        /// quality_id. This component indicates the quality level of an
        /// MGS layer representation. At any access unit and for identical
        /// dependency_id values, a layer representation with quality_id
        /// equal to ql uses a layer representation with quality_id equal
        /// to ql-1 for inter-layer prediction.
        /// </summary>
        public Int32 QID { get; private set; }
        /// <summary>
        /// 3 bits
        /// temporal_id. This component indicates the temporal level of a
        /// layer representation. The temporal_id is associated with the
        /// frame rate, with lower values of _temporal_id corresponding to
        /// lower frame rates. A layer representation at a given
        /// temporal_id typically depends on layer representations with
        /// lower temporal_id values, but it never depends on layer
        /// representations with higher temporal_id values.
        /// </summary>
        public Int32 TID { get; private set; }
        /// <summary>
        /// 1 bit
        /// use_ref_base_pic_flag. A value of 1 indicates that only
        /// reference base pictures are used during the inter prediction
        /// process. A value of 0 indicates that the reference base
        /// pictures are not used during the inter prediction process.
        /// </summary>
        public Int32 U { get; private set; }
        /// <summary>
        /// 1 bit
        /// discardable_flag. A value of 1 indicates that the current NAL
        /// unit is not used for decoding NAL units with values of
        /// dependency_id higher than the one of the current NAL unit, in
        /// the current and all subsequent access units. Such NAL units
        /// can be discarded without risking the integrity of layers with
        /// higher dependency_id values. discardable_flag equal to 0
        /// indicates that the decoding of the NAL unit is required to
        /// maintain the integrity of layers with higher dependency_id.
        /// </summary>
        public Int32 D { get; private set; }
        /// <summary>
        /// 1 bit
        /// output_flag: Affects the decoded picture output process as
        /// defined in Annex C of [H.264].
        /// </summary>
        public Int32 O { get; private set; }
        /// <summary>
        /// 2 bits
        /// reserved_three_2bits. Reserved bits for future extension. RR
        /// MUST be equal to "11" (in binary form). The value of RR must
        /// be ignored by decoders.
        /// </summary>
        public Int32 RR { get; private set; }

        /// <summary>
        /// 获取字节数组长度
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return 3;
        }
        /// <summary>
        /// ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Format("reserved_one_bit: {0}", this.R));
            builder.AppendLine(string.Format("idr_flag: {0}", this.I));
            builder.AppendLine(string.Format("priority_id: {0}", this.PRID));
            builder.AppendLine(string.Format("no_inter_layer_pred_flag: {0}", this.N));
            builder.AppendLine(string.Format("dependency_id: {0}", this.DID));
            builder.AppendLine(string.Format("quality_id: {0}", this.QID));
            builder.AppendLine(string.Format("temporal_id: {0}", this.TID));
            builder.AppendLine(string.Format("use_ref_base_pic_flag: {0}", this.U));
            builder.AppendLine(string.Format("discardable_flag: {0}", this.D));
            builder.AppendLine(string.Format("output_flag: {0}", this.O));
            builder.AppendLine(string.Format("reserved_three_2bits: {0}", this.RR));
            return builder.ToString();
        }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.R = reader.ReadBit();//Convert.ToBoolean((int)((buffer[offset] >> 7) & 0x1));//1 bit
            this.I = reader.ReadBit();//Convert.ToBoolean((int)((buffer[offset] >> 6) & 0x1));//1 bit
            this.PRID = reader.ReadBits(6);// (int)(buffer[offset] & 0x3F);//6bits           offset++;
            this.N = reader.ReadBit(); // Convert.ToBoolean((int)((buffer[offset] >> 7) & 0x1));//1 bit
            this.DID = reader.ReadBits(3);//(int)((buffer[offset] >> 4) & 0x8);//3bits
            this.QID = reader.ReadBits(4);// (int)(buffer[offset] & 0xF);//4bits            offset++;
            this.TID = reader.ReadBits(3); // (int)((buffer[offset] >> 5) & 0x8);//3bits
            this.U = reader.ReadBit();// Convert.ToBoolean((int)((buffer[offset] >> 4) & 0x1));
            this.D = reader.ReadBit();//Convert.ToBoolean((int)((buffer[offset] >> 3) & 0x1));
            this.O = reader.ReadBit();//Convert.ToBoolean((int)((buffer[offset] >> 2) & 0x1));
            this.RR = reader.ReadBits(2);//(int)(buffer[offset] & 0x3);//2bits       offset++;            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.R);
            writer.WriteBit(this.I);
            writer.WriteBits(this.PRID,6);
            writer.WriteBit(this.N);
            writer.WriteBits(this.DID, 3);
            writer.WriteBits(this.QID, 4);
            writer.WriteBits(this.TID, 3);
            writer.WriteBit(this.U);
            writer.WriteBit(this.D);
            writer.WriteBit(this.O);
            writer.WriteBits(this.RR,2);
        }

        #endregion
    }
    /// <summary>
    /// NAL Unit Extension For NALUType = 31
    /// </summary>
    public class NaluHeaderExtension31 : IBitSerializable
    {
        //RFC 6184 4.2.1. NAL Unit Extension
        //This memo specifies a NAL unit extension mechanism to allow for
        //introduction of new types of NAL units, beyond the three NAL unit
        //types left undefined in [RFC6184] (i.e., 0, 30, and 31). The
        //extension mechanism utilizes the NAL unit type value 31 and is
        //specified as follows. When the NAL unit type value is equal to 31,
        //the one-byte NAL unit header consisting of the F, NRI, and Type
        //fields as specified in Section 1.1.3 is extended by one additional
        //octet, which consists of a 5-bit field named Subtype and three 1-bit
        //fields named J, K, and L, respectively. The additional octet is
        //shown in the following figure.
        //+---------------+
        //|0|1|2|3|4|5|6|7|
        //+-+-+-+-+-+-+-+-+
        //| Subtype |J|K|L|
        //+---------------+
        //The Subtype value determines the (extended) NAL unit type of this NAL
        //unit. The interpretation of the fields J, K, and L depends on the
        //Subtype. The semantics of the fields are as follows.
        //When Subtype is equal to 1, the NAL unit is an empty NAL unit as
        //specified in Section 4.10. When Subtype is equal to 2, the NAL unit
        //is an NI-MTAP NAL unit as specified in Section 4.7.1. All other
        //values of Subtype (0, 3-31) are reserved for future extensions, and
        //receivers MUST ignore the entire NAL unit when Subtype is equal to
        //any of these reserved values.
        /// <summary>
        /// 默认构造
        /// </summary>
        public NaluHeaderExtension31()
        {
            DefaultInit();
        }
        private void DefaultInit()
        {
            this.Subtype = 0;
            this.J = 0;
            this.K = 0;
            this.L = 0;
        }
        /// <summary>
        /// 5 bits
        /// The Subtype value determines the (extended) NAL unit type of this NAL unit.
        /// </summary>
        public Int32 Subtype { get; set; }
        /// <summary>
        /// 1 bit
        /// J
        /// </summary>
        public Int32 J { get; set; }
        /// <summary>
        /// 1 bit
        /// K
        /// </summary>
        public Int32 K { get; set; }
        /// <summary>
        /// 1 bit
        /// L
        /// </summary>
        public Int32 L { get; set; }


        /// <summary>
        /// ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Format("Subtype: {0}", this.Subtype));
            builder.AppendLine(string.Format("J: {0}", this.J));
            builder.AppendLine(string.Format("K: {0}", this.K));
            builder.AppendLine(string.Format("L: {0}", this.L));
            return builder.ToString();
        }

        /// <summary>
        /// 获取字节数组长度
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return 1;
        }
        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.Subtype = reader.ReadBits(5);// (int)((buffer[offset] >> 3) & 0x1F);//5 bits
            this.J = reader.ReadBit(); //Convert.ToBoolean((int)((buffer[offset] >> 2) & 0x1));//1 bit
            this.K = reader.ReadBit(); //Convert.ToBoolean((int)((buffer[offset] >> 1) & 0x1));//1 bit
            this.L = reader.ReadBit(); //Convert.ToBoolean((int)(buffer[offset] & 0x1));//1 bit       offset++;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBits(this.Subtype, 5);
            writer.WriteBit(this.J);
            writer.WriteBit(this.K);
            writer.WriteBit(this.L);
        }

        #endregion
    }
}
