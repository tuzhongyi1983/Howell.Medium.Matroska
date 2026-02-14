using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// NAL Unit Type
    /// </summary>
    public enum NaluType
    {
        //ITU-T H.264  03/2005
        /*1-23 Single NAL unit packet per H.264*/

        /// <summary>
        /// 未指定
        /// </summary>
        UNSPECIFIED = 0,
        /// <summary>
        /// 一个非IDR图像的编码条带
        /// </summary>
        NON_IDR_SLICE = 1,
        /// <summary>
        /// 编码条带数据分割块A
        /// </summary>
        SLICE_PARTA = 2,
        /// <summary>
        /// 编码条带数据分割块B
        /// </summary>
        SLICE_PARTB = 3,
        /// <summary>
        /// 编码条带数据分割块C
        /// </summary>
        SLICE_PARTC = 4,
        /// <summary>
        /// IDR图像的编码条带
        /// </summary>
        IDR_SLICE = 5,
        /// <summary>
        /// 辅助增强信息 (SEI)
        /// </summary>
        SEI = 6,
        /// <summary>
        /// 序列参数集
        /// </summary>
        SPS = 7,
        /// <summary>
        /// 图像参数集
        /// </summary>
        PPS = 8,
        /// <summary>
        /// 访问单元分隔符
        /// </summary>
        AU_DELIMITER = 9,
        /// <summary>
        /// 序列结尾
        /// </summary>
        END_OF_SEQ = 10,
        /// <summary>
        /// 流结尾
        /// </summary>
        END_OF_STREAM = 11,
        /// <summary>
        /// 填充数据
        /// </summary>
        FILLER_DATA = 12,
        /// <summary>
        /// 序列参数集扩展
        /// </summary>
        SPS_EXTENTION = 13,
        /// <summary>
        /// 
        /// </summary>
        PREFIX_NALU = 14,
        /// <summary>
        /// 
        /// </summary>
        SUBSET_SPS = 15,
        /// <summary>
        /// 未分割的辅助编码图像的编码条带
        /// </summary>
        NON_PART_SLICE = 19,
        /// <summary>
        /// 
        /// </summary>
        SLICE_LAYER_EXT = 20,

        /// <summary>
        /// Single-time aggregation packet 5.7.1
        /// </summary>
        STAP_A = 24,
        /// <summary>
        /// Single-time aggregation packet 5.7.1
        /// </summary>
        STAP_B = 25,
        /// <summary>
        /// Multi-time aggregation packet 5.7.2
        /// </summary>
        MTAP16 = 26,
        /// <summary>
        /// Multi-time aggregation packet 5.7.2
        /// </summary>
        MTAP24 = 27,
        /// <summary>
        /// FU-A Fragmentation unit 5.8
        /// </summary>
        FU_A = 28,
        /// <summary>
        /// FU-B Fragmentation unit 5.8
        /// </summary>
        FU_B = 29,
        /// <summary>
        /// UNSPECIFIED
        /// </summary>
        UNSPECIFIED_30 = 30,
        /// <summary>
        /// UNSPECIFIED
        /// </summary>
        UNSPECIFIED_31 = 31,
    }
}
