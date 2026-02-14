using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// 
    /// </summary>
    public class ProfileTierLevel : IBitSerializable
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxNumSubLayersMinus1"></param>
        public ProfileTierLevel(Int32 maxNumSubLayersMinus1)
        {
            this.maxNumSubLayersMinus1 = maxNumSubLayersMinus1;
        }
        /// <summary>
        /// 传入参数
        /// </summary>
        public Int32 profilePresentFlag { get; set; } = 1;
        /// <summary>
        /// 传入参数
        /// </summary>
        public Int32 maxNumSubLayersMinus1 { get; set; }

        /// <summary>
        /// 2:bits
        /// </summary>
        public Int32 general_profile_space { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 general_tier_flag { get; set; }
        /// <summary>
        /// 5:bits
        /// </summary>
        public Int32 general_profile_idc { get; set; }

        /// <summary>
        /// 1:bit,array size = 32
        /// </summary>
        public Int32[] general_profile_compatibility_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 general_progressive_source_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 general_interlaced_source_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 general_non_packed_constraint_flag { get; set; }
        /// <summary>
        /// 1:bit
        /// </summary>
        public Int32 general_frame_only_constraint_flag { get; set; }
        /// <summary>
        /// 44:bits
        /// </summary>
        public Int64 general_reserved_zero_44bits { get; set; }
        /// <summary>
        /// 8:bits
        /// </summary>
        public Int32 general_level_idc { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_profile_present_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_level_present_flag { get; set; }
        /// <summary>
        /// 2:bits array size = 8 - maxNumSubLayersMinus1
        /// </summary>
        public Int32[] reserved_zero_2bits { get; set; }

        #region SubLayer
        /// <summary>
        /// 2:bits array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_profile_space { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_tier_flag { get; set; }
        /// <summary>
        /// 5:bits array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_profile_idc { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1,32
        /// </summary>
        public Int32[,] sub_layer_profile_compatibility_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_progressive_source_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_interlaced_source_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_non_packed_constraint_flag { get; set; }
        /// <summary>
        /// 1:bit array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_frame_only_constraint_flag { get; set; }
        /// <summary>
        /// 44:bits array size = maxNumSubLayersMinus1
        /// </summary>
        public Int64[] sub_layer_reserved_zero_44bits { get; set; }
        /// <summary>
        /// 8:bits array size = maxNumSubLayersMinus1
        /// </summary>
        public Int32[] sub_layer_level_idc { get; set; }

        #endregion

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.general_profile_space = reader.ReadBits(2);
            this.general_tier_flag = reader.ReadBit();
            this.general_profile_idc = reader.ReadBits(5);
            this.general_profile_compatibility_flag = new int[32];
            for (int i = 0; i < general_profile_compatibility_flag.Length; ++i)
            {
                general_profile_compatibility_flag[i] = reader.ReadBit();
            }
            general_progressive_source_flag = reader.ReadBit();
            general_interlaced_source_flag = reader.ReadBit();
            general_non_packed_constraint_flag = reader.ReadBit();
            general_frame_only_constraint_flag = reader.ReadBit();
            general_reserved_zero_44bits = reader.ReadBits64(44);

            general_level_idc = reader.ReadBits(8);

            sub_layer_profile_present_flag = new int[maxNumSubLayersMinus1];
            sub_layer_level_present_flag = new int[maxNumSubLayersMinus1];
            for (int i = 0; i < maxNumSubLayersMinus1; i++)
            {
                sub_layer_profile_present_flag[i] = reader.ReadBit();
                sub_layer_level_present_flag[i] = reader.ReadBit();
            }
            if (maxNumSubLayersMinus1 > 0)
            {
                reserved_zero_2bits = new int[8 - maxNumSubLayersMinus1];
                for (int i = maxNumSubLayersMinus1; i < 8; i++)
                    reserved_zero_2bits[i- maxNumSubLayersMinus1] = reader.ReadBits(2);
            }
            sub_layer_profile_space = new int[maxNumSubLayersMinus1];
            sub_layer_tier_flag = new int[maxNumSubLayersMinus1];
            sub_layer_profile_idc = new int[maxNumSubLayersMinus1];
            sub_layer_profile_compatibility_flag = new int[maxNumSubLayersMinus1, 32];
            sub_layer_progressive_source_flag = new int[maxNumSubLayersMinus1];
            sub_layer_interlaced_source_flag = new int[maxNumSubLayersMinus1];
            sub_layer_non_packed_constraint_flag = new int[maxNumSubLayersMinus1];
            sub_layer_frame_only_constraint_flag = new int[maxNumSubLayersMinus1];
            sub_layer_reserved_zero_44bits = new long[maxNumSubLayersMinus1];
            sub_layer_level_idc = new int[maxNumSubLayersMinus1];
            for (int i = 0; i < maxNumSubLayersMinus1; i++)
            {
                if (sub_layer_profile_present_flag[i] != 0)
                {

                    sub_layer_profile_space[i] = reader.ReadBits(2);
                    sub_layer_tier_flag[i] = reader.ReadBit();
                    sub_layer_profile_idc[i] = reader.ReadBits(5);
                    for (int j = 0; j < 32; ++j)
                    {
                        sub_layer_profile_compatibility_flag[i, j] = reader.ReadBit();
                    }
                    sub_layer_progressive_source_flag[i] = reader.ReadBit();
                    sub_layer_interlaced_source_flag[i] = reader.ReadBit();
                    sub_layer_non_packed_constraint_flag[i] = reader.ReadBit();
                    sub_layer_frame_only_constraint_flag[i] = reader.ReadBit();
                    sub_layer_reserved_zero_44bits[i] = reader.ReadBits(44);
                }
                if (sub_layer_level_present_flag[i] != 0)
                {
                    sub_layer_level_idc[i] = reader.ReadBits(8);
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
