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
    public class HrdParameter : IBitSerializable
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cprms_present_flag"></param>
        /// <param name="vps_max_sub_layers_minus1"></param>
        public HrdParameter(Int32 cprms_present_flag, Int32 vps_max_sub_layers_minus1)
        {
            this.commonInfPresentFlag = cprms_present_flag;
            this.maxNumSubLayersMinus1 = vps_max_sub_layers_minus1;
        }
        /// <summary>
        /// 
        /// </summary>
        public Int32 commonInfPresentFlag { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32 maxNumSubLayersMinus1 { get; set; }

        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 nal_hrd_parameters_present_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 vcl_hrd_parameters_present_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 sub_pic_hrd_params_present_flag { get; set; }
        /// <summary>
        /// 8:bits
        /// </summary>
        public Int32 tick_divisor_minus2 { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 du_cpb_removal_delay_increment_length_minus1 { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 sub_pic_cpb_params_in_pic_timing_sei_flag { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 dpb_output_delay_du_length_minus1 { get; set; }
        /// <summary>
        /// 4:bits
        /// </summary>
        public Int32 bit_rate_scale { get; set; }
        /// <summary>
        /// 4:bits
        /// </summary>
        public Int32 cpb_size_scale { get; set; }
        /// <summary>
        /// 4:bits
        /// </summary>
        public Int32 cpb_size_du_scale { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 initial_cpb_removal_delay_length_minus1 { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 au_cpb_removal_delay_length_minus1 { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 dpb_output_delay_length_minus1 { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1+1
        /// </summary>
        public Int32[] fixed_pic_rate_general_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1+1
        /// </summary>
        public Int32[] fixed_pic_rate_within_cvs_flag { get; set; }
        /// <summary>
        /// GolombUE32 array size = maxNumSubLayersMinus1+1
        /// </summary>
        public UInt32[] elemental_duration_in_tc_minus1 { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1+1
        /// </summary>
        public Int32[] low_delay_hrd_flag { get; set; }
        /// <summary>
        /// GolombUE32 array size = maxNumSubLayersMinus1+1
        /// </summary>
        public UInt32[] cpb_cnt_minus1 { get; set; }
        /// <summary>
        /// array size = maxNumSubLayersMinus1+1
        /// </summary>
        public SubLayerHrdParameters[] nal_sub_layer_hrd_parameters { get; set; }
        /// <summary>
        /// array size = maxNumSubLayersMinus1+1
        /// </summary>
        public SubLayerHrdParameters[] vcl_sub_layer_hrd_parameters { get; set; }
        /// <summary>
        /// 1:bit array size = 字节对齐数量
        /// </summary>
        public Int32[] vps_extension_alignment_bit_equal_to_one { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            if (commonInfPresentFlag != 0)
            {
                this.nal_hrd_parameters_present_flag = reader.ReadBit();
                this.vcl_hrd_parameters_present_flag = reader.ReadBit();
                if (nal_hrd_parameters_present_flag != 0 || vcl_hrd_parameters_present_flag != 0)
                {
                    sub_pic_hrd_params_present_flag = reader.ReadBit();
                    if( sub_pic_hrd_params_present_flag != 0) 
                    {
                        this.tick_divisor_minus2 = reader.ReadBits(8);
                        this.du_cpb_removal_delay_increment_length_minus1 = reader.ReadBits(5);
                        this.sub_pic_cpb_params_in_pic_timing_sei_flag = reader.ReadBit();
                        this.dpb_output_delay_du_length_minus1 = reader.ReadBits(5);
                    }
                    this.bit_rate_scale = reader.ReadBits(4);
                    this.cpb_size_scale = reader.ReadBits(4);
                    if (sub_pic_hrd_params_present_flag != 0)
                    {
                        this.cpb_size_du_scale = reader.ReadBits(4);
                    }
                    this.initial_cpb_removal_delay_length_minus1 = reader.ReadBits(5);
                    this.au_cpb_removal_delay_length_minus1 = reader.ReadBits(5);
                    this.dpb_output_delay_length_minus1 = reader.ReadBits(5);
                    this.fixed_pic_rate_general_flag = new int[maxNumSubLayersMinus1 + 1];
                    this.fixed_pic_rate_within_cvs_flag = new int[maxNumSubLayersMinus1 + 1];
                    this.elemental_duration_in_tc_minus1 = new uint[maxNumSubLayersMinus1 + 1];
                    this.low_delay_hrd_flag = new int[maxNumSubLayersMinus1 + 1];
                    this.cpb_cnt_minus1 = new uint[maxNumSubLayersMinus1 + 1];
                    this.nal_sub_layer_hrd_parameters = new SubLayerHrdParameters[maxNumSubLayersMinus1 + 1];
                    this.vcl_sub_layer_hrd_parameters = new SubLayerHrdParameters[maxNumSubLayersMinus1 + 1];
                    for (int i = 0; i <= maxNumSubLayersMinus1; i++)
                    {
                        fixed_pic_rate_general_flag[i] = reader.ReadBit();
                        if (fixed_pic_rate_general_flag[i] == 0)  // !fixed_pic_rate_general_flag[ i ] 
                        {
                            fixed_pic_rate_within_cvs_flag[i] = reader.ReadBit();
                        }
                        if (fixed_pic_rate_within_cvs_flag[i] != 0)
                        {
                            elemental_duration_in_tc_minus1[i] = reader.ReadGolombUE32();
                        }
                        else
                        {
                            low_delay_hrd_flag[i] = reader.ReadBit();
                        }
                        //if( !low_delay_hrd_flag[ i ] )
                        if (low_delay_hrd_flag[i] == 0)
                        {
                            cpb_cnt_minus1[i] = reader.ReadGolombUE32();
                        }
                        if (nal_hrd_parameters_present_flag != 0)
                        {
                            nal_sub_layer_hrd_parameters[i] = new SubLayerHrdParameters(cpb_cnt_minus1[i], sub_pic_hrd_params_present_flag);
                            nal_sub_layer_hrd_parameters[i].ReadBitFormat(reader);
                        }
                        if(vcl_hrd_parameters_present_flag != 0)
                        {
                            vcl_sub_layer_hrd_parameters[i] = new SubLayerHrdParameters(cpb_cnt_minus1[i], sub_pic_hrd_params_present_flag);
                            vcl_sub_layer_hrd_parameters[i].ReadBitFormat(reader);
                        }                        
                    }
                }
            }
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
