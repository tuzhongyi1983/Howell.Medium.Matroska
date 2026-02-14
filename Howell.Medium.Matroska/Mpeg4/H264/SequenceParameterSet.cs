using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{

    /// <summary>
    /// 序列参数集Sequence Parameter Set
    /// </summary>
    public class SequenceParameterSet : IBitSerializable
    {
        /// <summary>
        /// 构造
        /// </summary>
        public SequenceParameterSet()
        {
            this.IOffsetForRefFrame = new List<int>();
            this.FrameCrop = null;
            this.VuiParameters = null;
        }
        /// <summary>
        /// 获取图片宽度
        /// </summary>
        /// <returns></returns>
        public UInt32 GetPictureWidth()
        {
            return (this.PicWidthInMbsMinus1 + 1) * 16;
        }
        /// <summary>
        /// 获取图片高度
        /// </summary>
        /// <returns></returns>
        public UInt32 GetPictureHeight()
        {
            return (this.PicHeightInMapUnitsMinus1 + 1) * 16;
        }
        /// <summary>
        /// 指明所用的profile
        /// </summary>
        public Byte ProfileIdc { get; set; }
        /// <summary>
        /// 其值等于时，表示必须遵从附录A.2.X所指明的所有约束条件
        /// </summary>
        public Int32 ConstraintSetFlag { get; set; }
        /// <summary>
        /// 保留4位
        /// </summary>
        public Byte ReservedZero4bits { get; set; }
        /// <summary>
        /// 指明所用的level
        /// </summary>
        public Byte LevelIdc { get; set; }
        /// <summary>
        /// 本序列参数集的id号
        /// </summary>
        public UInt32 SequenceParameterSetId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public UInt32 ChromaFormatIdc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32 ResidualColourTransformFlag { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public UInt32 BitDepthLuma { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public UInt32 BitDepthChroma { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32 QpprimeYZeroTransformBypassFlag { get; set; }
        /// <summary>
        /// 这个句法元素只要是为读取frame_num服务的
        /// </summary>
        public UInt32 Log2MaxFrameNumMinus4 { get; set; }
        /// <summary>
        /// pic_order_cnt_type
        /// </summary>
        public UInt32 PicOrderCntType { get; set; }
        /// <summary>
        /// log2_max_pic_order_cnt_lsb_minus4
        /// </summary>
        public UInt32 Log2MaxPicOrderCntLsbMinus4 { get; set; }
        /// <summary>
        /// 其值为时，i_delta_poc[0]和i_delta_poc[1]不在片头出现,并且
        /// 它们的默认值为；当本句法元素为时，上述两个句法元素将在片头出现
        /// </summary>
        public Int32 DeltaPicOrderAlwaysZeroFlag { get; set; }
        /// <summary>
        /// 用于计算非参考帧或场的poc
        /// </summary>
        public Int32 OffsetForNonRefPic { get; set; }
        /// <summary>
        /// 用于计算帧的底场的poc
        /// </summary>
        public Int32 OffsetForTopToBottomField { get; set; }
        /// <summary>
        /// 被用来解码poc
        /// </summary>
        public UInt32 NumRefFramesInPicOrderCntCycle { get; set; }
        /// <summary>
        /// 当i_poc_type＝时用于解码poc，本句法元素对循环i_num_ref_frames_in_poc_cycle中的每一个元素指定一个偏移
        /// </summary>
        public List<Int32> IOffsetForRefFrame { get; set; }
        /// <summary>
        /// 指定参考帧队列可能达到的最大长度，解码器根据这个句法元素的值开辟存储区，这个存储区用于存放已解码的参考帧
        /// </summary>
        public UInt32 NumRefFrames { get; set; }
        /// <summary>
        /// 这个句法元素等于时，表示允许句法元素frame_num可以不连续；当传输信道堵塞时，允许丢弃若干帧
        /// </summary>
        public Int32 GapsInFrameNumValueAllowedFlag { get; set; }
        /// <summary>
        /// 图像的宽度，以宏块为单位
        /// </summary>
        public UInt32 PicWidthInMbsMinus1 { get; set; }
        /// <summary>
        /// 图像的高度，以宏块为单位
        /// </summary>
        public UInt32 PicHeightInMapUnitsMinus1 { get; set; }
        /// <summary>
        /// 本句法元素等于时，表示本序列中所有的图像编码模式都是帧，没有其他编码模式
        /// 存在；当为时，表示本序列中图像的编码模式可能是帧，也可能是场或帧场自适应
        /// </summary>
        public Int32 FrameMbsOnlyFlag { get; set; }
        /// <summary>
        /// 指明本序列是否属于帧场自适应模式
        /// </summary>
        public Int32 MbAdaptiveFrameFieldFlag { get; set; }
        /// <summary>
        /// 指明b片的直接和skip模式下运动矢量的预测方法
        /// </summary>
        public Int32 Direct8x8InferenceFlag { get; set; }
        /// <summary>
        /// 指明解码器是否要将图像裁剪后输出，如果是的话，后面紧跟的四个句法元素分别指出左、右、上、下裁剪的宽度
        /// </summary>
        public Int32 FrameCroppingFlag { get; set; }
        /// <summary>
        /// 指明解码器是否要将图像裁剪后输出
        /// </summary>
        public FrameCrop FrameCrop { get; set; }
        /// <summary>
        /// 指明vui子结构是否出现在码流中
        /// </summary>
        public Int32 VuiParametersPresentFlag { get; set; }
        /// <summary>
        /// vui子结构
        /// </summary>
        public VuiParameters VuiParameters { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32 [] TailingBits { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.ProfileIdc = reader.ReadByte();
            this.ConstraintSetFlag |= reader.ReadBit() << 0;//constraint_set0_flag
            this.ConstraintSetFlag |= reader.ReadBit() << 1;//constraint_set1_flag
            this.ConstraintSetFlag |= reader.ReadBit() << 2;//constraint_set2_flag
            this.ConstraintSetFlag |= reader.ReadBit() << 3;//constraint_set3_flag
            //this.ConstraintSetFlag |= Bits.ReadBit(data, ref offset) << 4;//constraint_set4_flag
            //this.ConstraintSetFlag |= Bits.ReadBit(data, ref offset) << 5;//constraint_set5_flag

            this.ReservedZero4bits = (Byte)reader.ReadBits(4);
            this.LevelIdc = reader.ReadByte();
            this.SequenceParameterSetId = reader.ReadGolombUE32();
            if (this.ProfileIdc == 100 || this.ProfileIdc == 110 ||
                this.ProfileIdc == 122 || this.ProfileIdc == 244 ||
                this.ProfileIdc == 44 || this.ProfileIdc == 83 ||
                this.ProfileIdc == 86 || this.ProfileIdc == 118 ||
                this.ProfileIdc == 128 || this.ProfileIdc == 144 ||
                this.ProfileIdc == 138 || this.ProfileIdc == 139 || this.ProfileIdc == 134 || this.ProfileIdc == 135)
            {
                this.ChromaFormatIdc = reader.ReadGolombUE32();
                if (this.ChromaFormatIdc == 3)
                {
                    ResidualColourTransformFlag = reader.ReadBit();
                }
                this.BitDepthLuma = reader.ReadGolombUE32() + 8;
                this.BitDepthChroma = reader.ReadGolombUE32() + 8;
                this.QpprimeYZeroTransformBypassFlag = reader.ReadBit();
            }
            else
            {
                this.ChromaFormatIdc = 1;
                this.BitDepthLuma = 8;
                this.BitDepthChroma = 8;
                this.QpprimeYZeroTransformBypassFlag = 0;
            }
            this.Log2MaxFrameNumMinus4 = reader.ReadGolombUE32();
            this.PicOrderCntType = reader.ReadGolombUE32();
            if (this.PicOrderCntType == 0)
            {
                this.Log2MaxPicOrderCntLsbMinus4 = reader.ReadGolombUE32();
            }
            else if (this.PicOrderCntType == 1)
            {
                this.DeltaPicOrderAlwaysZeroFlag = reader.ReadBit();
                this.OffsetForNonRefPic = reader.ReadGolombSE32();
                this.OffsetForTopToBottomField = reader.ReadGolombSE32();
                this.NumRefFramesInPicOrderCntCycle = reader.ReadGolombUE32();
                for (int i = 0; i < this.NumRefFramesInPicOrderCntCycle; i++)
                {
                    this.IOffsetForRefFrame.Add(reader.ReadGolombSE32());
                }
            }
            this.NumRefFrames = reader.ReadGolombUE32();
            this.GapsInFrameNumValueAllowedFlag = reader.ReadBit();
            this.PicWidthInMbsMinus1 = reader.ReadGolombUE32();
            this.PicHeightInMapUnitsMinus1 = reader.ReadGolombUE32();
            this.FrameMbsOnlyFlag = reader.ReadBit();
            if (this.FrameMbsOnlyFlag != 1)
                this.MbAdaptiveFrameFieldFlag = reader.ReadBit();
            this.Direct8x8InferenceFlag = reader.ReadBit();
            this.FrameCroppingFlag = reader.ReadBit();
            if (this.FrameCroppingFlag == 1)
            {
                this.FrameCrop = new FrameCrop();
                this.FrameCrop.ReadBitFormat(reader);
            }
            this.VuiParametersPresentFlag = reader.ReadBit();
            if (this.VuiParametersPresentFlag == 1)
            {
                this.VuiParameters = new VuiParameters();
                this.VuiParameters.ReadBitFormat(reader);
            }
            Int32 tailCount = Convert.ToInt32(System.Math.Ceiling(((double)reader.BaseStream.Position / 8)) * 8 - reader.BaseStream.Position);
            this.TailingBits = new Int32[tailCount];
            for(int i =0;i < tailCount;++i)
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
            writer.Write(this.ProfileIdc);
            writer.WriteBit(((this.ConstraintSetFlag >> 0) & 0x01));
            writer.WriteBit(((this.ConstraintSetFlag >> 1) & 0x01));
            writer.WriteBit(((this.ConstraintSetFlag >> 2) & 0x01));
            writer.WriteBit(((this.ConstraintSetFlag >> 3) & 0x01));
            writer.WriteBits(this.ReservedZero4bits, 4);
            writer.Write(this.LevelIdc);
            writer.WriteGolombUE32(this.SequenceParameterSetId);
            if (this.ProfileIdc == 100 || this.ProfileIdc == 110 ||
                this.ProfileIdc == 122 || this.ProfileIdc == 244 ||
                this.ProfileIdc == 44 || this.ProfileIdc == 83 ||
                this.ProfileIdc == 86 || this.ProfileIdc == 118 ||
                this.ProfileIdc == 128 || this.ProfileIdc == 144 ||
                this.ProfileIdc == 138 || this.ProfileIdc == 139 || this.ProfileIdc == 134 || this.ProfileIdc == 135)
            {
                writer.WriteGolombUE32(this.ChromaFormatIdc);
                if (this.ChromaFormatIdc == 3)
                {
                    writer.WriteBit(ResidualColourTransformFlag);
                }
                writer.WriteGolombUE32(this.BitDepthLuma - 8);
                writer.WriteGolombUE32(this.BitDepthChroma - 8);
                writer.WriteBit(this.QpprimeYZeroTransformBypassFlag);
            }
            else
            {
                //this.ChromaFormatIdc = 1;
                //this.BitDepthLuma = 8;
                //this.BitDepthChroma = 8;
                //this.QpprimeYZeroTransformBypassFlag = 0;
            }
            writer.WriteGolombUE32(this.Log2MaxFrameNumMinus4);
            writer.WriteGolombUE32(this.PicOrderCntType);
            if (this.PicOrderCntType == 0)
            {
                writer.WriteGolombUE32(this.Log2MaxPicOrderCntLsbMinus4);
            }
            else if (this.PicOrderCntType == 1)
            {
                writer.WriteBit(this.DeltaPicOrderAlwaysZeroFlag);
                writer.WriteGolombSE32(this.OffsetForNonRefPic);
                writer.WriteGolombSE32(this.OffsetForTopToBottomField);
                writer.WriteGolombUE32(this.NumRefFramesInPicOrderCntCycle);
                for (int i = 0; i < this.NumRefFramesInPicOrderCntCycle; i++)
                {
                    writer.WriteGolombSE32(this.IOffsetForRefFrame[i]);
                }
            }
            writer.WriteGolombUE32(this.NumRefFrames);
            writer.WriteBit(this.GapsInFrameNumValueAllowedFlag);
            writer.WriteGolombUE32(this.PicWidthInMbsMinus1);
            writer.WriteGolombUE32(this.PicHeightInMapUnitsMinus1);
            writer.WriteBit(this.FrameMbsOnlyFlag);
            if (this.FrameMbsOnlyFlag != 1)
                writer.WriteBit(this.MbAdaptiveFrameFieldFlag);
            writer.WriteBit(this.Direct8x8InferenceFlag);
            writer.WriteBit(this.FrameCroppingFlag);
            if (this.FrameCroppingFlag == 1)
            {
                this.FrameCrop.WriteBitFormat(writer);
            }
            writer.WriteBit(this.VuiParametersPresentFlag);
            if (this.VuiParametersPresentFlag == 1)
            {
                this.VuiParameters.WriteBitFormat(writer);
            }
            for(int i= 0;i < this.TailingBits.Length; ++i)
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
            using (MemoryStream ms = new MemoryStream())
            {
                using (BitWriter writer = new BitWriter(ms))
                {
                    WriteBitFormat(writer);
                }
                return ms.ToArray();
            }
        }
    }
    /// <summary>
    /// 指明解码器是否要将图像裁剪后输出
    /// </summary>
    public class FrameCrop : IBitSerializable
    {
        /// <summary>
        /// 构造
        /// </summary>
        public FrameCrop()
        {
            this.Left = 0;
            this.Right = 0;
            this.Top = 0;
            this.Bottom = 0;
        }
        /// <summary>
        /// frame_crop_left_offset
        /// </summary>
        public UInt32 Left { get; set; }
        /// <summary>
        /// frame_crop_right_offset
        /// </summary>
        public UInt32 Right { get; set; }
        /// <summary>
        /// frame_crop_top_offset
        /// </summary>
        public UInt32 Top { get; set; }
        /// <summary>
        /// frame_crop_bottom_offset
        /// </summary>
        public UInt32 Bottom { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.Left = reader.ReadGolombUE32();
            this.Right = reader.ReadGolombUE32();
            this.Top = reader.ReadGolombUE32();
            this.Bottom = reader.ReadGolombUE32();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteGolombUE32(this.Left);
            writer.WriteGolombUE32(this.Right);
            writer.WriteGolombUE32(this.Top);
            writer.WriteGolombUE32(this.Bottom);
        }

        #endregion
    }
    /// <summary>
    /// vui子结构
    /// </summary>
    public class VuiParameters : IBitSerializable
    {
        /// <summary>
        /// 构造
        /// </summary>
        public VuiParameters()
        {
            this.SarSize = null;
            this.NalHrdParameters = null;
            this.VclHrdParameters = null;
            this.BitstreamRestriction = null;
        }
        /// <summary>
        /// aspect_ratio_info_present_flag 等于1 表示aspect_ratio_idc 存在。aspect_ratio_info_present_flag 等于0 表示aspect_ratio_idc不存在。
        /// </summary>
        public Int32 AspectRatioInfoPresentFlag { get; set; }
        /// <summary>
        /// aspect_ratio_idc 表示亮度样值的样点高宽比的取值。表E-1 给出代码的含义。当aspect_ratio_idc 的取值表
        /// 示是Extended_SAR，样点高宽比由sar_width 和sar_height 描述。当aspect_ratio_idc 语法元素不存在，
        /// aspect_ratio_idc的值应被推定为0。
        /// </summary>
        public Byte AspectRatioIdc { get; set; }
        /// <summary>
        /// 样点高宽比
        /// </summary>
        public SarSize SarSize { get; set; }
        /// <summary>
        /// overscan_info_present_flag 等于1 表示overscan_appropriate_flag 存在。当overscan_info_present_flag 等于0
        /// 或不存在时，视频信号的优选显示方法未定义。
        /// </summary>
        public Int32 OverscanInfoPresentFlag { get; set; }
        /// <summary>
        /// 等于1 表示被剪切的解码图像输出适合以过扫描显示。overscan_appropriate_flag
        /// 等于0 表示被剪切的解码图像输出在向外到图像剪切矩形边缘的整个区域包含重要的可视信息，因此被剪切的解
        /// 码图像输出不应以过扫描显示。相反地，它应以显示区域和剪切矩形的完全匹配方式显示或以欠扫描显示。
        /// 注1 — 例如，overscan_appropriate_flag等于1可以用于娱乐电视节目，或视频会议中人物的现场图像，而
        /// overscan_appropriate_flag等于0可以用于计算机屏幕捕捉或保安摄像内容。
        /// </summary>
        public Int32 OverscanAppropriateFlag { get; set; }
        /// <summary>
        /// 等于1表示video_format，video_full_range_flag和 colour_description_present_flag 存在。
        /// video_signal_type_present_flag 等于0 表示video_format，video_full_range_flag 和 
        /// colour_description_present_flag不存在。
        /// </summary>
        public Int32 VideoSignalTypePresentFlag { get; set; }
        /// <summary>
        /// 表示图像在依本建议书 | 国际标准编码前的制式，见表E-2的规定。当video_format语法元素
        /// 不存在，video_format的值应被推定为5。
        /// </summary>
        public Int32 VideoFormat { get; set; }
        /// <summary>
        /// 表示黑电平和亮度与色度信号的范围由E’Y, E’PB, 和E’PR 或 E’R, E’G, 和 E’B模拟信号分
        /// 量得到。
        /// 当video_full_range_flag语法元素不存在时，video_full_range_flag的值应被推定为等于0
        /// </summary>
        public Int32 VideoFullRangeFlag { get; set; }
        /// <summary>
        /// 等于1表示colour_primaries，transfer_characteristics和 matrix_coefficients
        /// 存在。colour_description_present_flag等于0表示colour_primaries，transfer_characteristics和 matrix_coefficients
        /// 不存在。
        /// </summary>
        public Int32 ColourDescriptionPresentFlag { get; set; }
        /// <summary>
        /// 表示最初的原色的色度坐标，按照CIE 1931的规定（见表E-3），x和y的定义由SO/CIE
        /// 10527规定。当colour_primaries 语法元素不存在时，colour_primaries 的值应被推定为等于2（色度未定义或由应用决
        /// 定）。
        /// </summary>
        public Byte ColourPrimaries { get; set; }
        /// <summary>
        /// transfer_characteristics 表示源图像的光电转换特性，模拟量范围从0 到1的线性光强度输入Lc的函数，见表E-4。
        /// 当transfer_characteristics语法元素不存在时，transfer_characteristics的值应被推定为等于2（转换特性未定义
        /// 或由应用决定）。
        /// </summary>
        public Byte TransferCharacteristics { get; set; }
        /// <summary>
        /// matrix_coefficients 描述用于根据红、绿、蓝三原色得到亮度和色度信号的矩阵系数，见表E-5。
        /// matrix_coefficients不应等于0，除非下面两个条件都为真。
        /// </summary>
        public Byte MatrixCoefficients { get; set; }
        /// <summary>
        /// 等于1 表示hroma_sample_loc_type_top_field 和chroma_sample_loc_type_bottom_field 存在。
        /// chroma_loc_info_present_flag 等于0 表示hroma_sample_loc_type_top_field 和chroma_sample_loc_type_bottom_field不存在。
        /// </summary>
        public Int32 ChromaLocInfoPresentFlag { get; set; }
        /// <summary>
        /// chroma_sample_loc_type_top_field 和 chroma_sample_loc_type_bottom_field 表示色度样值在顶场和底场中
        /// 的位置，见图E-1。chroma_sample_loc_type_top_field和 chroma_sample_loc_type_bottom_field的值应在0到5的
        /// 范围内。当chroma_sample_loc_type_top_field 和 chroma_sample_loc_type_bottom_field 不存在时，其值应被推定
        /// 为等于0。
        /// </summary>
        public UInt32 ChromaSampleLocTypeTopField { get; set; }
        /// <summary>
        /// chroma_sample_loc_type_top_field 和 chroma_sample_loc_type_bottom_field 表示色度样值在顶场和底场中
        /// 的位置，见图E-1。chroma_sample_loc_type_top_field和 chroma_sample_loc_type_bottom_field的值应在0到5的
        /// 范围内。当chroma_sample_loc_type_top_field 和 chroma_sample_loc_type_bottom_field 不存在时，其值应被推定
        /// 为等于0。
        /// </summary>
        public UInt32 ChromaSampleLocTypeBottomField { get; set; }
        /// <summary>
        /// timing_info_present_flag
        /// </summary>
        public Int32 TimingInfoPresentFlag { get; set; }
        /// <summary>
        /// num_units_in_tick
        /// </summary>
        public UInt32 NumUnitsInTick { get; set; }
        /// <summary>
        /// time_scale
        /// </summary>
        public UInt32 TimeScale { get; set; }
        /// <summary>
        /// fixed_frame_rate_flag
        /// </summary>
        public Int32 FixedFrameRateFlag { get; set; }
        /// <summary>
        /// nal_hrd_parameters_present_flag
        /// </summary>
        public Int32 NalHrdParametersPresentFlag { get; set; }
        /// <summary>
        /// NalHrdParameters
        /// </summary>
        public HrdParameters NalHrdParameters { get; set; }
        /// <summary>
        /// VclHrdParametersPresentFlag 
        /// </summary>
        public Int32 VclHrdParametersPresentFlag { get; set; }
        /// <summary>
        /// VclHrdParameters
        /// </summary>
        public HrdParameters VclHrdParameters { get; set; }

        /// <summary>
        /// low_delay_hrd_flag
        /// </summary>
        public Int32 LowDelayHrdFlag { get; set; }
        /// <summary>
        /// pic_struct_present_flag
        /// </summary>
        public Int32 PicStructPresentFlag { get; set; }
        /// <summary>
        /// bitstream_restriction_flag
        /// </summary>
        public Int32 BitstreamRestrictionFlag { get; set; }
        /// <summary>
        /// BitstreamRestriction
        /// </summary>
        public BitstreamRestriction BitstreamRestriction { get; set; }


        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.AspectRatioInfoPresentFlag = reader.ReadBit();
            if (this.AspectRatioInfoPresentFlag == 1)
            {
                this.AspectRatioIdc = reader.ReadByte();
                if (this.AspectRatioIdc == 255)
                {
                    this.SarSize = new SarSize();
                    this.SarSize.ReadBitFormat(reader);
                }
            }
            this.OverscanInfoPresentFlag = reader.ReadBit();
            if (this.OverscanInfoPresentFlag == 1)
            {
                this.OverscanAppropriateFlag = reader.ReadBit();
            }
            this.VideoSignalTypePresentFlag = reader.ReadBit();
            if (this.VideoSignalTypePresentFlag == 1)
            {
                this.VideoFormat = reader.ReadBits(3);
                this.VideoFullRangeFlag = reader.ReadBit();
                this.ColourDescriptionPresentFlag = reader.ReadBit();
                if (this.ColourDescriptionPresentFlag == 1)
                {
                    this.ColourPrimaries = reader.ReadByte();
                    this.TransferCharacteristics = reader.ReadByte();
                    this.MatrixCoefficients = reader.ReadByte();
                }
            }
            this.ChromaLocInfoPresentFlag = reader.ReadBit();
            if (this.ChromaLocInfoPresentFlag == 1)
            {
                this.ChromaSampleLocTypeTopField = reader.ReadGolombUE32();
                this.ChromaSampleLocTypeBottomField = reader.ReadGolombUE32();
            }
            this.TimingInfoPresentFlag = reader.ReadBit();
            if (this.TimingInfoPresentFlag == 1)
            {
                this.NumUnitsInTick = reader.ReadUInt32();
                this.TimeScale = reader.ReadUInt32();
                this.FixedFrameRateFlag = reader.ReadBit();
            }
            this.NalHrdParametersPresentFlag = reader.ReadBit();
            if (this.NalHrdParametersPresentFlag == 1)
            {
                this.NalHrdParameters = new HrdParameters();
                this.NalHrdParameters.ReadBitFormat(reader);
            }
            this.VclHrdParametersPresentFlag = reader.ReadBit();
            if (this.VclHrdParametersPresentFlag == 1)
            {
                this.VclHrdParameters = new HrdParameters();
                this.VclHrdParameters.ReadBitFormat(reader);
            }
            if (this.NalHrdParametersPresentFlag == 1 || this.VclHrdParametersPresentFlag == 1)
                this.LowDelayHrdFlag = reader.ReadBit();
            this.PicStructPresentFlag = reader.ReadBit();
            this.BitstreamRestrictionFlag = reader.ReadBit();
            if (this.BitstreamRestrictionFlag == 1)
            {
                this.BitstreamRestriction = new BitstreamRestriction();
                this.BitstreamRestriction.ReadBitFormat(reader);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.AspectRatioInfoPresentFlag);
            if (this.AspectRatioInfoPresentFlag == 1)
            {
                writer.Write(this.AspectRatioIdc);
                if (this.AspectRatioIdc == 255 && this.SarSize != null)
                {
                    this.SarSize.WriteBitFormat(writer);
                }
            }
            writer.WriteBit(this.OverscanInfoPresentFlag);
            if (this.OverscanInfoPresentFlag == 1)
            {
                writer.WriteBit(this.OverscanAppropriateFlag);
            }
            writer.WriteBit(this.VideoSignalTypePresentFlag);
            if (this.VideoSignalTypePresentFlag == 1)
            {
                writer.WriteBits(this.VideoFormat, 3);
                writer.WriteBit(this.VideoFullRangeFlag);
                writer.WriteBit(this.ColourDescriptionPresentFlag);
                if (this.ColourDescriptionPresentFlag == 1)
                {
                    writer.Write(this.ColourPrimaries);
                    writer.Write(this.TransferCharacteristics);
                    writer.Write(this.MatrixCoefficients);
                }
            }
            writer.WriteBit(this.ChromaLocInfoPresentFlag);
            if (this.ChromaLocInfoPresentFlag == 1)
            {
                writer.WriteGolombUE32(this.ChromaSampleLocTypeTopField); 
                writer.WriteGolombUE32(this.ChromaSampleLocTypeBottomField);
            }
            writer.WriteBit(this.TimingInfoPresentFlag);
            if (this.TimingInfoPresentFlag == 1)
            {
                writer.Write(this.NumUnitsInTick);
                writer.Write(this.TimeScale);
                writer.WriteBit(this.FixedFrameRateFlag);
            }
            this.NalHrdParametersPresentFlag = (this.NalHrdParameters != null) ? 1 : 0;
            writer.WriteBit(this.NalHrdParametersPresentFlag);
            if (this.NalHrdParametersPresentFlag == 1 && this.NalHrdParameters != null)
            {
                this.NalHrdParameters.WriteBitFormat(writer);
            }
            this.VclHrdParametersPresentFlag = (this.VclHrdParameters != null)?1:0;
            writer.WriteBit(this.VclHrdParametersPresentFlag);
            if (this.VclHrdParametersPresentFlag == 1 && this.VclHrdParameters != null)
            {
                this.VclHrdParameters.WriteBitFormat(writer);
            }
            if (this.NalHrdParametersPresentFlag == 1 || this.VclHrdParametersPresentFlag == 1)
                writer.WriteBit(this.LowDelayHrdFlag);
            writer.WriteBit(this.PicStructPresentFlag);

            this.BitstreamRestrictionFlag = (this.BitstreamRestriction != null) ? 1 : 0;
            writer.WriteBit( this.BitstreamRestrictionFlag);
            if (this.BitstreamRestrictionFlag == 1 && this.BitstreamRestriction != null)
            {
                this.BitstreamRestriction.WriteBitFormat(writer);
            }
        }

        #endregion
    }
    /// <summary>
    /// 样点高宽比
    /// </summary>
    public class SarSize : IBitSerializable
    {
        //sar_width和sar_height应是互质的或等于0。当aspect_ratio_idc等于0或sar_width等于0或sar_height等于
        //0时，样点高宽比应被视为本建议书 | 国际标准未定义的。

        /// <summary>
        /// 构造
        /// </summary>
        public SarSize()
        {
            this.Width = 0;
            this.Height = 0;
        }
        /// <summary>
        /// 表示样点高宽比的水平尺寸（以任意单位）。
        /// </summary>
        public Int16 Width { get; set; }
        /// <summary>
        /// 表示样点高宽比的垂直尺寸（以与sar_width相同的任意单位）。
        /// </summary>
        public Int16 Height { get; set; }


        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.Width = reader.ReadInt16();
            this.Height = reader.ReadInt16();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.Write(this.Width);
            writer.Write(this.Height);
        }

        #endregion
    }
    /// <summary>
    /// HRD参数
    /// </summary>
    public class HrdParameters : IBitSerializable
    {
        /// <summary>
        /// 构造
        /// </summary>
        public HrdParameters()
        {
            this.HrdSchedSels = new List<HrdSchedSel>();
        }
        /// <summary>
        /// cpb_cnt_minus1
        /// </summary>
        public UInt32 CpbCntMinus1 { get; set; }
        /// <summary>
        /// bit_rate_scale
        /// </summary>
        public Int32 BitRateScale { get; set; }
        /// <summary>
        /// cpb_size_scale
        /// </summary>
        public Int32 CpbSizeScale { get; set; }
        /// <summary>
        /// HrdSchedSels
        /// </summary>
        public List<HrdSchedSel> HrdSchedSels { get; set; }
        /// <summary>
        /// initial_cpb_removal_delay_length_minus1
        /// </summary>
        public Int32 InitialCpbRemovalDelayLengthMinus1 { get; set; }
        /// <summary>
        /// cpb_removal_delay_length_minus1
        /// </summary>
        public Int32 CpbRemovalDelayLengthMinus1 { get; set; }
        /// <summary>
        /// dpb_output_delay_length_minus1
        /// </summary>
        public Int32 DpbOutputDelayLengthMinus1 { get; set; }
        /// <summary>
        /// time_offset_length
        /// </summary>
        public Int32 TimeOffsetLength { get; set; }
        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.CpbCntMinus1 = reader.ReadGolombUE32();
            this.BitRateScale = reader.ReadBits(4);
            this.CpbSizeScale = reader.ReadBits(4);
            for (int i = 0; i < this.CpbCntMinus1 + 1; ++i)
            {
                HrdSchedSel value = new HrdSchedSel();
                value.ReadBitFormat(reader);
                this.HrdSchedSels.Add(value);
            }
            this.InitialCpbRemovalDelayLengthMinus1 = reader.ReadBits(5);
            this.CpbRemovalDelayLengthMinus1 = reader.ReadBits(5);
            this.DpbOutputDelayLengthMinus1 = reader.ReadBits(5);
            this.TimeOffsetLength = reader.ReadBits(5);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            this.CpbCntMinus1 = (uint)(this.HrdSchedSels.Count - 1);
            writer.WriteGolombUE32(this.CpbCntMinus1);
            writer.WriteBits(this.BitRateScale, 4);
            writer.WriteBits(this.CpbSizeScale, 4);
            for (int i = 0; i < this.HrdSchedSels.Count; ++i)
            {
                this.HrdSchedSels[i].WriteBitFormat(writer);
            }
            writer.WriteBits(this.InitialCpbRemovalDelayLengthMinus1, 5);
            writer.WriteBits(this.CpbRemovalDelayLengthMinus1, 5);
            writer.WriteBits(this.DpbOutputDelayLengthMinus1, 5);
            writer.WriteBits(this.TimeOffsetLength, 5);
        }

        #endregion
    }
    /// <summary>
    /// HrdSchedSel
    /// </summary>
    public class HrdSchedSel : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public HrdSchedSel()
        {
        }
        /// <summary>
        /// bit_rate_value_minus1
        /// </summary>
        public UInt32 BitRateValueMinus1 { get; set; }
        /// <summary>
        /// cpb_size_value_minus1
        /// </summary>
        public UInt32 CpbSizeValueMinus1 { get; set; }
        /// <summary>
        /// cbr_flag
        /// </summary>
        public Int32 CbrFlag { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.BitRateValueMinus1 = reader.ReadGolombUE32();
            this.CpbSizeValueMinus1 = reader.ReadGolombUE32();
            this.CbrFlag = reader.ReadBit();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteGolombUE32(this.BitRateValueMinus1);
            writer.WriteGolombUE32(this.CpbSizeValueMinus1);
            writer.WriteBit(this.CbrFlag);
        }

        #endregion
    }
    /// <summary>
    /// BitstreamRestriction
    /// </summary>
    public class BitstreamRestriction : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public BitstreamRestriction()
        {
        }
        /// <summary>
        /// motion_vectors_over_pic_boundaries_flag
        /// </summary>
        public Int32 MotionVectorsOverPicBoundariesFlag { get; set; }
        /// <summary>
        /// max_bytes_per_pic_denom
        /// </summary>
        public UInt32 MaxBytesPerPicDenom { get; set; }
        /// <summary>
        /// max_bits_per_mb_denom
        /// </summary>
        public UInt32 MaxBitsPerMbDenom { get; set; }
        /// <summary>
        /// log2_max_mv_length_horizontal
        /// </summary>
        public UInt32 Log2MaxMvLengthHorizontal { get; set; }
        /// <summary>
        /// log2_max_mv_length_vertical
        /// </summary>
        public UInt32 Log2MaxMvLengthVertical { get; set; }
        /// <summary>
        /// num_reorder_frames
        /// </summary>
        public UInt32 NumReorderFrames { get; set; }
        /// <summary>
        /// max_dec_frame_buffering 
        /// </summary>
        public UInt32 MaxDecFrameBuffering { get; set; }


        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.MotionVectorsOverPicBoundariesFlag = reader.ReadBit();
            this.MaxBytesPerPicDenom = reader.ReadGolombUE32();
            this.MaxBitsPerMbDenom = reader.ReadGolombUE32();
            this.Log2MaxMvLengthHorizontal = reader.ReadGolombUE32();
            this.Log2MaxMvLengthVertical = reader.ReadGolombUE32();
            this.NumReorderFrames = reader.ReadGolombUE32();
            this.MaxDecFrameBuffering = reader.ReadGolombUE32();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.MotionVectorsOverPicBoundariesFlag);
            writer.WriteGolombUE32( this.MaxBytesPerPicDenom);
            writer.WriteGolombUE32( this.MaxBitsPerMbDenom);
            writer.WriteGolombUE32( this.Log2MaxMvLengthHorizontal);
            writer.WriteGolombUE32( this.Log2MaxMvLengthVertical);
            writer.WriteGolombUE32( this.NumReorderFrames);
            writer.WriteGolombUE32( this.MaxDecFrameBuffering);
        }

        #endregion
    }
}
