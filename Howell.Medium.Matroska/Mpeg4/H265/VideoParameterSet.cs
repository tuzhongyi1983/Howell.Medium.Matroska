using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// H.265视频参数集合
    /// </summary>
    public class VideoParameterSet : IBitSerializable
    {
        /// <summary>
        /// 4:bits
        /// identifies the VPS for reference by other syntax elements.
        /// </summary>

        public Int32 vps_video_parameter_set_id { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 vps_base_layer_internal_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 vps_base_layer_available_flag { get; set; }
        /// <summary>
        /// 6:bits
        ///  plus 1 specifies the maximum allowed number of layers in each CVS referring to the VPS. It
        ///  is a requirement of bitstream conformance that, when vps_base_layer_internal_flag is equal to 0, vps_max_layers_minus1
        ///  shall be greater than 0. vps_max_layers_minus1 shall be less than 63 in bitstreams conforming to this version of this
        ///  Specification. The value of 63 for vps_max_layers_minus1 is reserved for future use by ITU-T | ISO/IEC. Although the
        ///  value of vps_max_layers_minus1 is required to be less than 63 in this version of this Specification, decoders shall allow
        ///  the value of vps_max_layers_minus1 equal to 63 to appear in the syntax
        /// </summary>
        public Int32 vps_max_layers_minus1 { get; set; }
        /// <summary>
        /// 3:bits
        /// plus 1 specifies the maximum number of temporal sub-layers that may be present in each
        /// CVS referring to the VPS. The value of vps_max_sub_layers_minus1 shall be in the range of 0 to 6, inclusive.
        /// </summary>
        public Int32 vps_max_sub_layers_minus1 { get; set; }
        /// <summary>
        /// 1:bit
        /// when vps_max_sub_layers_minus1 is greater than 0, specifies whether inter prediction
        /// is additionally restricted for CVSs referring to the VPS. When vps_max_sub_layers_minus1 is equal to 0,
        /// vps_temporal_id_nesting_flag shall be equal to 1.
        /// </summary>
        public Int32 vps_temporal_id_nesting_flag { get; set; }
        /// <summary>
        ///  16:bits
        /// shall be equal to 0xFFFF in bitstreams conforming to this version of this Specification. Other
        /// values for vps_reserved_0xffff_16bits are reserved for future use by ITU-T | ISO/IEC. Decoders shall ignore the value of
        /// vps_reserved_0xffff_16bits.
        /// </summary>
        public Int32 vps_reserved_0xffff_16bits { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ProfileTierLevel ProfileTierLevel { get; set; }
        /// <summary>
        /// 1:bit 
        /// </summary>
        public Int32 vps_sub_layer_ordering_info_present_flag { get; set; }
        /// <summary>
        /// GolombUE32 array size =  vps_max_sub_layers_minus1 + 1
        /// </summary>
        public UInt32 [] vps_max_dec_pic_buffering_minus1 { get; set; }
        /// <summary>
        /// GolombUE32 array size =  vps_max_sub_layers_minus1 + 1
        /// </summary>
        public UInt32 [] vps_max_num_reorder_pics { get; set; }
        /// <summary>
        /// GolombUE32 array size =  vps_max_sub_layers_minus1 + 1
        /// </summary>
        public UInt32 [] vps_max_latency_increase_plus1 { get; set; }
        /// <summary>
        /// 6:bits
        /// </summary>
        public Int32 vps_max_layer_id { get; set; }
        /// <summary>
        /// GolombUE32
        /// </summary>
        public UInt32 vps_num_layer_sets_minus1 { get; set; }
        /// <summary>
        /// 1:bit array size = vps_num_layer_sets_minus1,vps_max_layer_id
        /// </summary>
        public Int32[,] layer_id_included_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 vps_timing_info_present_flag { get; set; }
        /// <summary>
        /// 32:bits
        /// </summary>
        public UInt32 vps_num_units_in_tick { get; set; }
        /// <summary>
        /// 32:bits
        /// </summary>
        public UInt32 vps_time_scale { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 vps_poc_proportional_to_timing_flag { get; set; }
        /// <summary>
        /// GolombUE32
        /// </summary>
        public UInt32 vps_num_ticks_poc_diff_one_minus1 { get; set; }
        /// <summary>
        /// GolombUE32
        /// </summary>
        public UInt32 vps_num_hrd_parameters { get; set; }
        /// <summary>
        /// GolombUE32 array size = vps_num_hrd_parameters
        /// </summary>
        public UInt32[] hrd_layer_set_idx { get; set; }
        /// <summary>
        /// 1:bit array size = vps_num_hrd_parameters
        /// </summary>
        public Int32[] cprms_present_flag { get; set; }
        /// <summary>
        /// array size = vps_num_hrd_parameters
        /// </summary>
        public HrdParameter[] hrd_parameters { get; set; }
        /// <summary>
        /// 1:bit 
        /// </summary>
        public Int32 vps_extension_flag { get; set; }
        /// <summary>
        /// 1:bit 
        /// </summary>
        public Int32[] vps_extension_alignment_bit_equal_to_one { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public rbsp_trailing_bits rbsp_trailing_bits { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.vps_video_parameter_set_id = reader.ReadBits(4);
            this.vps_base_layer_internal_flag = reader.ReadBit();
            this.vps_base_layer_available_flag = reader.ReadBit();
            this.vps_max_layers_minus1 = reader.ReadBits(6);
            this.vps_max_sub_layers_minus1 = reader.ReadBits(3);
            this.vps_temporal_id_nesting_flag = reader.ReadBit();
            this.vps_reserved_0xffff_16bits = reader.ReadBits(16);
            this.ProfileTierLevel = new ProfileTierLevel(this.vps_max_sub_layers_minus1);
            this.ProfileTierLevel.ReadBitFormat(reader);
            this.vps_sub_layer_ordering_info_present_flag = reader.ReadBit();
            vps_max_dec_pic_buffering_minus1 = new uint[vps_max_sub_layers_minus1 +1];
            vps_max_num_reorder_pics = new uint[vps_max_sub_layers_minus1 +1];
            vps_max_latency_increase_plus1 = new uint[vps_max_sub_layers_minus1 +1];

            for(int i = ((vps_sub_layer_ordering_info_present_flag==1) ? 0 : vps_max_sub_layers_minus1);i <= vps_max_sub_layers_minus1; i++ ) 
            {
                vps_max_dec_pic_buffering_minus1[i] = reader.ReadGolombUE32();
                vps_max_num_reorder_pics[i] = reader.ReadGolombUE32();
                vps_max_latency_increase_plus1[i] = reader.ReadGolombUE32();
            }
            vps_max_layer_id = reader.ReadBits(6);
            vps_num_layer_sets_minus1 = reader.ReadGolombUE32();
            layer_id_included_flag = new int[vps_num_layer_sets_minus1, vps_max_layer_id +1];
            for(int i = 1; i <= vps_num_layer_sets_minus1; i++ )
            {
                for(int j = 0; j <= vps_max_layer_id; j++ )
                {
                    layer_id_included_flag[i -1, j] = reader.ReadBit();
                }
            }
            vps_timing_info_present_flag = reader.ReadBit();
            if (vps_timing_info_present_flag != 0)
            {
                vps_num_units_in_tick = (UInt32)reader.ReadBits(32);
                vps_time_scale = (UInt32)reader.ReadBits(32);
                vps_poc_proportional_to_timing_flag = reader.ReadBit();
                if (vps_poc_proportional_to_timing_flag != 0)
                {
                    vps_num_ticks_poc_diff_one_minus1 = reader.ReadGolombUE32();
                }
                vps_num_hrd_parameters = reader.ReadGolombUE32();
                hrd_layer_set_idx = new uint[vps_num_hrd_parameters];
                cprms_present_flag = new int[vps_num_hrd_parameters];
                hrd_parameters = new HrdParameter[vps_num_hrd_parameters];
                for(int  i = 0; i < vps_num_hrd_parameters; i++ ) 
                {
                    hrd_layer_set_idx[i] = (UInt32)reader.ReadGolombUE32();
                    if( i > 0 )  cprms_present_flag[i] = reader.ReadBit();
                    hrd_parameters[i] = new HrdParameter(cprms_present_flag[i], vps_max_sub_layers_minus1);
                    hrd_parameters[i].ReadBitFormat(reader);
                }
            }
            vps_extension_flag = reader.ReadBit();
            if (vps_extension_flag != 0)
            {
                vps_extension_alignment_bit_equal_to_one = reader.AlignedByte();
            }
            rbsp_trailing_bits = new rbsp_trailing_bits();
            rbsp_trailing_bits.ReadBitFormat(reader);
            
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
