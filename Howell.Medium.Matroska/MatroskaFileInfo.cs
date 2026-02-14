using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// Matroska文件基础信息
    /// </summary>
    public class MatroskaFileInfo
    {
        /// <summary>
        /// 文件名称和路径
        /// </summary>
        public String FileName { get; set; }
        /// <summary>
        /// 文件标题
        /// </summary>
        public String Title { get; set; }
        /// <summary>
        /// 首个样本块的时间
        /// </summary>
        public DateTime FirstSimpleTime { get; set; }
        /// <summary>
        /// 首个样本块的时标，单位：毫秒
        /// </summary>
        public UInt64 FirstSimpleTimeStamp {  get; set; }
        /// <summary>
        /// 摄像头IP地址
        /// </summary>
        public String CameraIp { get; set; }
        /// <summary>
        /// 摄像头ID
        /// </summary>
        public Int32? CameraId { get; set; }
        /// <summary>
        /// 录像设备ID
        /// </summary>
        public String DeviceId { get; set; }
        /// <summary>
        /// 视频参数
        /// </summary>
        public MatroskaVideo Video { get; set; }
        /// <summary>
        /// 音频参数
        /// </summary>
        public MatroskaAudio Audio { get; set; }
        /// <summary>
        /// 字幕轨列表
        /// </summary>
        public SubtitleTrack[] Subtitles { get; set; } 
    }


    /// <summary>
    /// Matroska文件的视频信息
    /// </summary>
    public class MatroskaVideo
    {
        /// <summary>
        /// 视频编码格式
        /// </summary>
        public VideoCodec Codec { get; set; }
        /// <summary>
        /// 编码数据的私有参数，PPSandSPS
        /// </summary>
        public Byte[] CodecPrivate { get; set; }
        /// <summary>
        /// 每秒的帧率
        /// </summary>
        public Int32 FrameRate { get; set; }
        /// <summary>
        /// 视频宽度，单位：像素
        /// </summary>
        public Int32 PixedWidth { get; set; }
        /// <summary>
        /// 视频高度，单位：像素
        /// </summary>
        public Int32 PixedHeight { get; set; }
    }
    /// <summary>
    /// Matroska文件的音频信息
    /// </summary>
    public class MatroskaAudio
    {
        /// <summary>
        /// 音频编码格式
        /// </summary>
        public AudioCodec Codec { get; set; }
        /// <summary>
        /// 编码数据的私有参数
        /// </summary>
        public Byte[] CodecPrivate { get; set; }
        /// <summary>
        /// 每秒采样次数，一般是8000，16000，3200
        /// </summary>
        public Int32 SamplingFrequency {  get; set; }
        /// <summary>
        /// 声道数量，1或2
        /// </summary>
        public Int32 Channels { get; set; }
        /// <summary>
        /// 每个采样的位数量，8位，16位，32位
        /// </summary>
        public Int32 BitDepth { get; set; }
    }
    /// <summary>
    /// 字幕轨
    /// </summary>
    public class SubtitleTrack
    {
        /// <summary>
        /// 字幕轨ID，一般从3开始
        /// </summary>
        public Int32 TrackID { get; set; }
        /// <summary>
        /// 字幕轨名称
        /// </summary>
        public String Name { get; set; }
    }
}
