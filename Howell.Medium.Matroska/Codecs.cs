using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// 支持的视频编码格式
    /// </summary>
    public enum VideoCodec
    {
        /// <summary>
        /// H.264编码
        /// </summary>
        H264 = 1,
        /// <summary>
        /// H.265编码
        /// </summary>
        H265 = 2,
    }
    /// <summary>
    /// 
    /// </summary>
    public enum AudioCodec
    {
        /// <summary>
        /// AAC编码
        /// </summary>
        AAC = 1,
        /// <summary>
        /// PCM格式
        /// </summary>
        PCM = 2,
    }
}
