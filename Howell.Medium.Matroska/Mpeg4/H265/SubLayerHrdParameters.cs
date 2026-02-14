using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Howell.DotNet.Extensions.IO;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// sub_layer_hrd_parameters
    /// </summary>
    public class SubLayerHrdParameters : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cpb_cnt_minus1"></param>
        /// <param name="sub_pic_hrd_params_present_flag"></param>
        public SubLayerHrdParameters(UInt32 cpb_cnt_minus1, Int32 sub_pic_hrd_params_present_flag)
        {
            this.cpb_cnt_minus1 = cpb_cnt_minus1;
            this.sub_pic_hrd_params_present_flag = sub_pic_hrd_params_present_flag;
        }
        /// <summary>
        /// 
        /// </summary>
        public UInt32 cpb_cnt_minus1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Int32 sub_pic_hrd_params_present_flag { get; set; }

        /// <summary>
        /// GolombUE32 array size = cpb_cnt_minus1
        /// </summary>
        public UInt32 []  bit_rate_value_minus1 { get; set; }
        /// <summary>
        /// GolombUE32 array size = cpb_cnt_minus1
        /// </summary>
        public UInt32 [] cpb_size_value_minus1 { get; set; }
        /// <summary>
        /// GolombUE32 array size = cpb_cnt_minus1
        /// </summary>
        public UInt32 [] cpb_size_du_value_minus1 { get; set; }
        /// <summary>
        /// GolombUE32 array size = cpb_cnt_minus1
        /// </summary>
        public UInt32 [] bit_rate_du_value_minus1 { get; set; }
        /// <summary>
        /// 1:bit array size = cpb_cnt_minus1
        /// </summary>
        public Int32 [] cbr_flag { get;set;}

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            for (int i = 0; i <= cpb_cnt_minus1; i++)
            {

                bit_rate_value_minus1[i] = reader.ReadGolombUE32();
                cpb_size_value_minus1[i] = reader.ReadGolombUE32();
                if (sub_pic_hrd_params_present_flag != 0)
                {
                    cpb_size_du_value_minus1[i] = reader.ReadGolombUE32();
                    bit_rate_du_value_minus1[i] = reader.ReadGolombUE32();
                }
                cbr_flag[i] = reader.ReadBit();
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
