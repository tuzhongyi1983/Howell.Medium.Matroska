using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// 图像参数集Picture Parameter Set
    /// </summary>
    public class PictureParameterSet : IBitSerializable
    {
        /// <summary>
        /// 构造
        /// </summary>
        public PictureParameterSet()
        {
            this.RunLengthMinus1 = new List<uint>();
            this.SliceGroupPositions = new List<SliceGroupPosition>();
            this.SliceGroupIds = new List<uint>();
        }
        /// <summary>
        /// pic_parameter_set_id
        /// </summary>
        public UInt32 PicParameterSetId { get; set; }
        /// <summary>
        /// seq_parameter_set_id 
        /// </summary>
        public UInt32 SeqParameterSetId { get; set; }
        /// <summary>
        /// entropy_coding_mode_flag
        /// </summary>
        public Int32 EntropyCodingModeFlag { get; set; }
        /// <summary>
        /// pic_order_present_flag
        /// </summary>
        public Int32 PicOrderPresentFlag { get; set; }
        /// <summary>
        /// num_slice_groups_minus1
        /// </summary>
        public UInt32 NumSliceGroupsMinus1 { get; set; }
        /// <summary>
        /// slice_group_map_type
        /// </summary>
        public UInt32 SliceGroupMapType { get; set; }
        /// <summary>
        /// run_length_minus1
        /// </summary>
        public List<UInt32> RunLengthMinus1 { get; set; }
        /// <summary>
        /// top_left,bottom_right
        /// </summary>
        public List<SliceGroupPosition> SliceGroupPositions { get; set; }
        /// <summary>
        /// slice_group_change_direction_flag
        /// </summary>
        public Int32 SliceGroupChangeDirectionFlag { get; set; }
        /// <summary>
        /// slice_group_change_rate_minus1
        /// </summary>
        public UInt32 SliceGroupChangeRateMinus1 { get; set; }
        /// <summary>
        /// pic_size_in_map_units_minus1
        /// </summary>
        public UInt32 PicSizeInMapUnitsMinus1 { get; set; }
        /// <summary>
        /// slice_group_id
        /// </summary>
        public List<UInt32> SliceGroupIds { get; set; }
        /// <summary>
        /// num_ref_idx_l0_active_minus1
        /// </summary>
        public UInt32 NumRefIdxL0ActiveMinus1 { get; set; }
        /// <summary>
        /// num_ref_idx_l1_active_minus1
        /// </summary>
        public UInt32 NumRefIdxL1ActiveMinus1 { get; set; }
        /// <summary>
        /// weighted_pred_flag
        /// </summary>
        public Int32 WeightedPredFlag { get; set; }
        /// <summary>
        /// weighted_bipred_idc
        /// </summary>
        public Int32 WeightedBipredIdc { get; set; }
        /// <summary>
        /// pic_init_qp_minus26
        /// </summary>
        public Int32 PicInitQpMinus26 { get; set; }
        /// <summary>
        /// pic_init_qs_minus26
        /// </summary>
        public Int32 PicInitQsMinus26 { get; set; }
        /// <summary>
        /// chroma_qp_index_offset
        /// </summary>
        public Int32 ChromaQpIndexOffset { get; set; }
        /// <summary>
        /// deblocking_filter_control_present_flag
        /// </summary>
        public Int32 DeblockingFilterControlPresentFlag { get; set; }
        /// <summary>
        /// constrained_intra_pred_flag
        /// </summary>
        public Int32 ConstrainedIntraPredFlag { get; set; }
        /// <summary>
        /// redundant_pic_cnt_present_flag
        /// </summary>
        public Int32 RedundantPicCntPresentFlag { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32[] TailingBits { get; set; }
        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.PicParameterSetId = reader.ReadGolombUE32();//32
            this.SeqParameterSetId = reader.ReadGolombUE32();//32
            this.EntropyCodingModeFlag = reader.ReadBit();//1
            this.PicOrderPresentFlag = reader.ReadBit();//1
            this.NumSliceGroupsMinus1 = reader.ReadGolombUE32();//32
            if (this.NumSliceGroupsMinus1 > 0)
            {
                this.SliceGroupMapType = reader.ReadGolombUE32();
                if (this.SliceGroupMapType == 0)
                {
                    for (int i = 0; i < this.NumSliceGroupsMinus1 + 1; ++i)
                    {
                        UInt32 value = reader.ReadGolombUE32();
                        this.RunLengthMinus1.Add(value);
                    }
                }
                else if (this.SliceGroupMapType == 2)
                {
                    for (int i = 0; i < this.NumSliceGroupsMinus1 + 1; ++i)
                    {
                        SliceGroupPosition value = new SliceGroupPosition();
                        value.ReadBitFormat(reader);
                        this.SliceGroupPositions.Add(value);
                    }
                }
                else if (this.SliceGroupMapType == 3 || this.SliceGroupMapType == 4 || this.SliceGroupMapType == 5)
                {
                    this.SliceGroupChangeDirectionFlag = reader.ReadBit();
                    this.SliceGroupChangeRateMinus1 = reader.ReadGolombUE32();
                }
                else if (this.SliceGroupMapType == 6)
                {
                    this.PicSizeInMapUnitsMinus1 = reader.ReadGolombUE32();
                    for (int i = 0; i < this.PicSizeInMapUnitsMinus1 + 1; ++i)
                    {
                        UInt32 value = reader.ReadUInt32();
                        this.SliceGroupIds.Add(value);
                    }
                }
            }
            this.NumRefIdxL0ActiveMinus1 = reader.ReadGolombUE32();
            this.NumRefIdxL1ActiveMinus1 = reader.ReadGolombUE32();
            this.WeightedPredFlag = reader.ReadBit();
            this.WeightedBipredIdc = reader.ReadBits(2);
            this.PicInitQpMinus26 = reader.ReadGolombSE32();
            this.PicInitQsMinus26 = reader.ReadGolombSE32();
            this.ChromaQpIndexOffset = reader.ReadGolombSE32();
            this.DeblockingFilterControlPresentFlag = reader.ReadBit();
            this.ConstrainedIntraPredFlag = reader.ReadBit();
            this.RedundantPicCntPresentFlag = reader.ReadBit();
            Int32 tailCount = Convert.ToInt32(System.Math.Ceiling(((double)reader.BaseStream.Position / 8)) * 8 - reader.BaseStream.Position);
            this.TailingBits = new Int32[tailCount];
            for (int i = 0; i < tailCount; ++i)
            {
                this.TailingBits[i] = reader.ReadBit();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteGolombUE32(this.PicParameterSetId);
            writer.WriteGolombUE32(this.SeqParameterSetId);
            writer.WriteBit(this.EntropyCodingModeFlag);
            writer.WriteBit(this.PicOrderPresentFlag);
            writer.WriteGolombUE32(this.NumSliceGroupsMinus1);
            if (this.NumSliceGroupsMinus1 > 0)
            {
                writer.WriteGolombUE32(this.SliceGroupMapType);
                if (this.SliceGroupMapType == 0)
                {
                    for (int i = 0; i < this.NumSliceGroupsMinus1 + 1; ++i)
                    {
                        writer.WriteGolombUE32(this.RunLengthMinus1[i]);
                    }
                }
                else if (this.SliceGroupMapType == 2)
                {
                    for (int i = 0; i < this.NumSliceGroupsMinus1 + 1; ++i)
                    {
                        this.SliceGroupPositions[i].WriteBitFormat(writer);
                    }
                }
                else if (this.SliceGroupMapType == 3 || this.SliceGroupMapType == 4 || this.SliceGroupMapType == 5)
                {
                    writer.WriteBit(this.SliceGroupChangeDirectionFlag);
                    writer.WriteGolombUE32(this.SliceGroupChangeRateMinus1);
                }
                else if (this.SliceGroupMapType == 6)
                {
                    writer.WriteGolombUE32(this.PicSizeInMapUnitsMinus1);
                    for (int i = 0; i < this.PicSizeInMapUnitsMinus1 + 1; ++i)
                    {
                        writer.Write(this.SliceGroupIds[i]);
                    }
                }
            }
            writer.WriteGolombUE32(this.NumRefIdxL0ActiveMinus1);
            writer.WriteGolombUE32(this.NumRefIdxL1ActiveMinus1);
            writer.WriteBit(this.WeightedPredFlag);
            writer.WriteBits(this.WeightedBipredIdc, 2);

            writer.WriteGolombSE32(this.PicInitQpMinus26);
            writer.WriteGolombSE32(this.PicInitQsMinus26);
            writer.WriteGolombSE32(this.ChromaQpIndexOffset);

            writer.WriteBit(this.DeblockingFilterControlPresentFlag);
            writer.WriteBit(this.ConstrainedIntraPredFlag);
            writer.WriteBit(this.RedundantPicCntPresentFlag);
            for (int i = 0; i < this.TailingBits.Length; ++i)
            {
                writer.WriteBit(this.TailingBits[i]);
            }
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            using(MemoryStream ms = new MemoryStream())
            {
                using(BitWriter writer = new BitWriter(ms))
                {
                    WriteBitFormat(writer);
                }
                return ms.ToArray();
            }
        }
    }
    /// <summary>
    /// 位置
    /// </summary>
    public class SliceGroupPosition : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public SliceGroupPosition()
        {
            this.TopLeft = 0;
            this.BottomRight = 0;
        }
        /// <summary>
        /// 左上
        /// </summary>
        public UInt32 TopLeft { get; set; }
        /// <summary>
        /// 右下
        /// </summary>
        public UInt32 BottomRight { get; set; }


        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.TopLeft = reader.ReadGolombUE32();
            this.BottomRight = reader.ReadGolombUE32();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteGolombUE32(this.TopLeft);
            writer.WriteGolombUE32(this.BottomRight);
        }

        #endregion
    }
}
