using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 轨类型
    /// </summary>
    public enum EbmlTrackType
    {
        /// <summary>
        /// 视频
        /// </summary>
        Video = 1,
        /// <summary>
        /// 音频
        /// </summary>
        Audio = 2,
        /// <summary>
        /// 复合流
        /// </summary>
        Complex = 3,
        /// <summary>
        /// Logo
        /// </summary>
        Logo = 16,
        /// <summary>
        /// 字幕
        /// </summary>
        Subtitle = 17,
        /// <summary>
        /// 按钮
        /// </summary>
        Buttons = 18,
        /// <summary>
        /// 控制
        /// </summary>
        Control = 32,
        /// <summary>
        /// 元数据
        /// </summary>
        Metadata = 33,
    }
}
