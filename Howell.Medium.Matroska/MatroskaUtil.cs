using Howell.Medium.Matroska.Ebmls;
using System;
using System.Collections.Generic;
using System.Core;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// MKV文件创建器
    /// </summary>
    public static class MatroskaUtil
    {
        /// <summary>
        /// 最小版本号
        /// </summary>
        internal const Int32 MinVersion = 1;
        /// <summary>
        /// 最大版本号
        /// </summary>
        internal const Int32 MaxVersion = 4;
        /// <summary>
        /// Segment元素头固定长度
        /// </summary>
        public const Int64 SegmentHeadSize = 8 + 4;
        /// <summary>
        /// 创建EBML数据
        /// </summary>
        /// <param name="version"></param>
        /// <param name="readVersion"></param>
        /// <param name="docType"></param>
        /// <param name="docTypeVersion"></param>
        /// <param name="docTypeReadVersion"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static EbmlMasterElement CreateEBML(Int32 version = 1, Int32 readVersion = 1, String docType = "matroska", Int32 docTypeVersion = 4, Int32 docTypeReadVersion = 2)
        {
            if (version < MinVersion || version > MaxVersion) throw new ArgumentOutOfRangeException(nameof(version));
            if (readVersion < MinVersion || readVersion > MaxVersion) throw new ArgumentOutOfRangeException(nameof(readVersion));
            if (docTypeVersion < MinVersion || docTypeVersion > MaxVersion) throw new ArgumentOutOfRangeException(nameof(docTypeVersion));
            if (docTypeReadVersion < MinVersion || docTypeReadVersion > MaxVersion) throw new ArgumentOutOfRangeException(nameof(docTypeReadVersion));

            EbmlMasterElement ebml = DTDBase.CreateEbmlType("EBML", null) as EbmlMasterElement;
            ebml.Children.Add(DTDBase.CreateEbmlType("EBMLVersion", version));
            ebml.Children.Add(DTDBase.CreateEbmlType("EBMLReadVersion", readVersion));
            ebml.Children.Add(DTDBase.CreateEbmlType("EBMLMaxIDLength", 4));
            ebml.Children.Add(DTDBase.CreateEbmlType("EBMLMaxSizeLength", 8));
            ebml.Children.Add(DTDBase.CreateEbmlType("DocType", docType));
            ebml.Children.Add(DTDBase.CreateEbmlType("DocTypeVersion", docTypeVersion));
            ebml.Children.Add(DTDBase.CreateEbmlType("DocTypeReadVersion", docTypeReadVersion));
            return ebml;
        }


        /// <summary>
        /// 创建Segement
        /// </summary>
        /// <param name="startPosition"></param>
        /// <returns></returns>
        public static EbmlMasterElement CreateSegment(Int64 startPosition)
        {
            var segment = DTDBase.CreateEbmlType("Segment", null) as EbmlMasterElement;
            segment.SetForceValueLength(0, 8);
            segment.StartPosition = startPosition;
            return segment;
        }
        /// <summary>
        /// 重写Segment的长度
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static EbmlMasterElement RewriteSegmentSize(this EbmlMasterElement segment, EbmlStream stream)
        {
            if (segment.ElementId != new EbmlId(0x18538067))
            {
                throw new InvalidOperationException("Element id is not 0x18538067");
            }

            Int64 size = stream.Stream.Length - segment.StartPosition - 4 - 8; //4,8对应EbmlId和长度
            stream.Stream.Seek(segment.StartPosition, System.IO.SeekOrigin.Begin);
            segment.SetForceValueLength(size, 8);
            segment.Write(stream);
            stream.Stream.Seek(0, System.IO.SeekOrigin.End);
            return segment;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="segmentInfo"></param>
        /// <param name="stream"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static EbmlMasterElement RewriteDuration(this EbmlMasterElement segmentInfo, EbmlStream stream, TimeSpan duration)
        {

            if (segmentInfo.ElementId != new EbmlId(0x1549A966))
            {
                throw new InvalidOperationException("Element id is not 0x1549A966");
            }
            var durationElement = segmentInfo.Children.Where(x => x.ElementId == new EbmlId(0x4489)).SingleOrDefault();
            if (durationElement != null)
            {
                stream.Stream.Seek(durationElement.StartPosition, System.IO.SeekOrigin.Begin);
                (durationElement as EbmlFloat).Value = duration.TotalMilliseconds;
                durationElement.Write(stream);
                stream.Stream.Seek(0, SeekOrigin.End);
            }
            return segmentInfo;
        }
        /// <summary>
        /// 重写SeekHead内容
        /// </summary>
        /// <param name="seekHead">seekHead元素</param>
        /// <param name="voidElement">占位空元素</param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static EbmlElement RewriteSeekHead(this EbmlElement voidElement, EbmlMasterElement seekHead, EbmlStream stream)
        {
            var length = seekHead.GetLength();
            var voidLength = voidElement.GetElementSize().Value - length;
            stream.Stream.Seek(voidElement.StartPosition, System.IO.SeekOrigin.Begin);

            seekHead.WriteAll(stream);
            (voidElement as EbmlBinary).Value = new byte[voidLength];
            voidElement.Write(stream);
            stream.Stream.Seek(0, System.IO.SeekOrigin.End);
            return voidElement;
        }
        /// <summary>
        /// 写入新的Cue
        /// </summary>
        /// <param name="voidElement"></param>
        /// <param name="cuePoint"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static EbmlElement WriteCuePoint(this EbmlElement voidElement, EbmlMasterElement cuePoint, EbmlStream stream)
        {
            var length = cuePoint.GetLength();
            var voidLength = voidElement.GetElementSize().Value - length;
            stream.Stream.Seek(voidElement.StartPosition, System.IO.SeekOrigin.Begin);

            cuePoint.WriteAll(stream);
            (voidElement as EbmlBinary).Value = new byte[voidLength];
            voidElement.StartPosition = stream.Stream.Position;
            stream.Write(voidElement.ElementId);
            stream.Write(voidElement.GetElementSize());
            stream.Stream.Seek(0, System.IO.SeekOrigin.End);
            return voidElement;
        }
        /// <summary>
        /// 创建SeekHead
        /// </summary>
        /// <param name="startPosition"></param>
        /// <param name="seekIds"></param>
        /// <returns></returns>
        public static EbmlMasterElement CreateSeekHead(Int64 startPosition, params EbmlId[] seekIds)
        {
            var seekHead = DTDBase.CreateEbmlType("SeekHead", null) as EbmlMasterElement;
            seekHead.StartPosition = startPosition;
            seekHead.SetForceValueLength(0, 8);
            if (seekIds.HasValue() == true)
            {
                foreach (var id in seekIds)
                {
                    var seek = DTDBase.CreateEbmlType("Seek", null) as EbmlMasterElement;

                    seek.Children.Add(DTDBase.CreateEbmlType("SeekID", id));
                    seek.Children.Add(DTDBase.CreateEbmlType("SeekPosition", 0));
                    seekHead.Children.Add(seek);
                }
            }
            return seekHead;
        }
        /// <summary>
        /// 创建Seek
        /// </summary>
        /// <param name="seekId">定位的元素ID</param>
        /// <param name="position">定位的位置</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateSeek(EbmlId seekId, Int64 position)
        {
            var seek = DTDBase.CreateEbmlType("Seek", null) as EbmlMasterElement;
            seek.Children.Add(DTDBase.CreateEbmlType("SeekID", seekId.ToArray()));
            seek.Children.Add(DTDBase.CreateEbmlType("SeekPosition", position));
            return seek;
        }
        /// <summary>
        /// 创建固定长度的Void对象
        /// </summary>
        /// <param name="size"></param>
        /// <param name="startPosition">其实位置</param>
        /// <returns></returns>
        public static EbmlElement CreateFixedVoid(Int32 size, Int64 startPosition)
        {
            var result = DTDBase.CreateEbmlType("Void", new Byte[size]);
            result.StartPosition = startPosition;
            (result as EbmlBinary).SetForceValueLength(0, 8);
            return result;
        }
        /// <summary>
        /// 创建SegmentInfo信息，注意duration可能需要文件结束时再做修改
        /// </summary>
        /// <param name="startPosition"></param>
        /// <param name="time"></param>
        /// <param name="title"></param>
        /// <param name="duration">总时长，单位：毫秒</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateSegmentInfo(Int64 startPosition, DateTime time, String title, Double duration = 0)
        {
            var info = DTDBase.CreateEbmlType("Info", null) as EbmlMasterElement;
            info.StartPosition = startPosition;
            info.SetForceValueLength(0, 8);
            info.Children.Add(DTDBase.CreateEbmlType("TimestampScale", 1000000));
            info.Children.Add(DTDBase.CreateEbmlType("Duration", (double)duration, 4));
            info.Children.Add(DTDBase.CreateEbmlType("DateUTC", time));
            info.Children.Add(DTDBase.CreateEbmlType("Title", title));
            info.Children.Add(DTDBase.CreateEbmlType("MuxingApp", "libebml v1.4.5 + libmatroska v1.7.1"));
            info.Children.Add(DTDBase.CreateEbmlType("WritingApp", "Howell Matroska"));
            info.Children.Add(DTDBase.CreateEbmlType("SegmentUUID", Guid.NewGuid().ToByteArray()));
            return info;
        }
        /// <summary>
        /// 创建Trasks元素
        /// </summary>
        /// <param name="startPosition"></param>
        /// <param name="trackEntries"></param>
        /// <returns></returns>
        public static EbmlMasterElement CreateTracks(Int64 startPosition, params EbmlMasterElement[] trackEntries)
        {
            var tracks = DTDBase.CreateEbmlType("Tracks", null) as EbmlMasterElement;
            tracks.StartPosition = startPosition;
            tracks.SetForceValueLength(0, 8);
            if (trackEntries.HasValue() == true)
            {
                foreach (var entry in trackEntries)
                {
                    tracks.Children.Add(entry);
                }
            }
            return tracks;
        }

        /// <summary>
        /// 创建H264轨信息
        /// </summary>
        /// <param name="codecPrivate">编码私有信息</param>
        /// <param name="frameRate">帧率</param>
        /// <param name="pixelWidth">视频像素宽度</param>
        /// <param name="pixedHeight">视频像素高度</param>
        /// <param name="trackID">轨ID，默认视频是1</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateH264TrackEntry(Byte[] codecPrivate, Int32 frameRate, Int32 pixelWidth, Int32 pixedHeight, Int32 trackID = 1)
        {
            var entry = DTDBase.CreateEbmlType("TrackEntry", null) as EbmlMasterElement;
            entry.Children.Add(DTDBase.CreateEbmlType("TrackNumber", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackUID", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackType", Convert.ToInt32(EbmlTrackType.Video)));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagDefault", 1));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagLacing", 0));
            entry.Children.Add(DTDBase.CreateEbmlType("Language", "und"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "V_MPEG4/ISO/AVC"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecPrivate", codecPrivate));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "AVC/H.264"));
            entry.Children.Add(DTDBase.CreateEbmlType("DefaultDuration", Convert.ToUInt64(1000000000 / frameRate)));
            var video = DTDBase.CreateEbmlType("Video", null) as EbmlMasterElement;
            video.Children.Add(DTDBase.CreateEbmlType("PixelWidth", pixelWidth));
            video.Children.Add(DTDBase.CreateEbmlType("PixelHeight", pixedHeight));
            video.Children.Add(DTDBase.CreateEbmlType("DisplayWidth", pixelWidth));
            video.Children.Add(DTDBase.CreateEbmlType("DisplayHeight", pixedHeight));
            entry.Children.Add(video);
            return entry;
        }

        /// <summary>
        /// 创建H265轨信息
        /// </summary>
        /// <param name="codecPrivate">编码私有信息</param>
        /// <param name="frameRate">帧率</param>
        /// <param name="pixelWidth">视频像素宽度</param>
        /// <param name="pixedHeight">视频像素高度</param>
        /// <param name="trackID">轨ID，默认视频是1</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateH265TrackEntry(Byte[] codecPrivate, Int32 frameRate, Int32 pixelWidth, Int32 pixedHeight, Int32 trackID = 1)
        {
            var entry = DTDBase.CreateEbmlType("TrackEntry", null) as EbmlMasterElement;
            entry.Children.Add(DTDBase.CreateEbmlType("TrackNumber", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackUID", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackType", Convert.ToInt32(EbmlTrackType.Video)));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagDefault", 1));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagLacing", 0));
            entry.Children.Add(DTDBase.CreateEbmlType("Language", "und"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "V_MPEGH/ISO/HEVC"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecPrivate", codecPrivate));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "HEVC/H.265"));
            entry.Children.Add(DTDBase.CreateEbmlType("DefaultDuration", Convert.ToUInt64(1000000000 / frameRate)));
            var video = DTDBase.CreateEbmlType("Video", null) as EbmlMasterElement;
            video.Children.Add(DTDBase.CreateEbmlType("PixelWidth", pixelWidth));
            video.Children.Add(DTDBase.CreateEbmlType("PixelHeight", pixedHeight));
            video.Children.Add(DTDBase.CreateEbmlType("DisplayWidth", pixelWidth));
            video.Children.Add(DTDBase.CreateEbmlType("DisplayHeight", pixedHeight));
            entry.Children.Add(video);
            return entry;
        }

        /// <summary>
        /// 创建PCM轨信息
        /// </summary>
        /// <param name="codecPrivate">编码私有信息 0x1190</param>
        /// <param name="samplingFrequency">每秒采样次数，一般是8000，16000，32000</param>
        /// <param name="channels">声道数量，1或2.</param>
        /// <param name="bitDepth">每个采样的位数量，8位，16位，32位</param>
        /// <param name="trackID">轨ID，默认音频是2</param>
        /// <returns></returns>
        public static EbmlMasterElement CreatePCMTrackEntry(Byte[] codecPrivate, Int32 samplingFrequency, Int32 channels, Int32 bitDepth, Int32 trackID = 2)
        {
            var entry = DTDBase.CreateEbmlType("TrackEntry", null) as EbmlMasterElement;
            entry.Children.Add(DTDBase.CreateEbmlType("TrackNumber", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackUID", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackType", Convert.ToInt32(EbmlTrackType.Audio)));
            //entry.Children.Add(DTDBase.CreateEbmlType("FlagDefault", 1));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagLacing", 0));
            entry.Children.Add(DTDBase.CreateEbmlType("Language", "und"));//默认中文
            entry.Children.Add(DTDBase.CreateEbmlType("CodecPrivate", codecPrivate));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "A_PCM/INT/LIT"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "PCM Integer Little Endian"));
            //entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "A_PCM/INT/BIG"));
            //entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "PCM Integer Big Endian"));
            entry.Children.Add(DTDBase.CreateEbmlType("DefaultDuration", Convert.ToUInt64(1000000000 / (samplingFrequency / 1000))));
            var audio = DTDBase.CreateEbmlType("Audio", null) as EbmlMasterElement;
            audio.Children.Add(DTDBase.CreateEbmlType("SamplingFrequency", Convert.ToDouble(samplingFrequency)));
            audio.Children.Add(DTDBase.CreateEbmlType("Channels", channels));
            audio.Children.Add(DTDBase.CreateEbmlType("BitDepth", bitDepth));
            entry.Children.Add(audio);
            return entry;
        }

        /// <summary>
        /// 创建AAC轨信息
        /// </summary>
        /// <param name="codecPrivate">编码私有信息 0x1190</param>
        /// <param name="samplingFrequency">每秒采样次数，一般是8000，16000，32000</param>
        /// <param name="channels">声道数量，1或2.</param>
        /// <param name="bitDepth">每个采样的位数量，8位，16位，32位</param>
        /// <param name="trackID">轨ID，默认音频是2</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateAACTrackEntry(Byte[] codecPrivate, Int32 samplingFrequency, Int32 channels, Int32 bitDepth, Int32 trackID = 2)
        {
            var entry = DTDBase.CreateEbmlType("TrackEntry", null) as EbmlMasterElement;
            entry.Children.Add(DTDBase.CreateEbmlType("TrackNumber", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackUID", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackType", Convert.ToInt32(EbmlTrackType.Audio)));
            //entry.Children.Add(DTDBase.CreateEbmlType("FlagDefault", 1));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagLacing", 0));
            entry.Children.Add(DTDBase.CreateEbmlType("Language", "zho"));//默认中文
            entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "A_AAC"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecPrivate", codecPrivate));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "AAC"));
            entry.Children.Add(DTDBase.CreateEbmlType("DefaultDuration", Convert.ToUInt64(1000000000 / (samplingFrequency / 1000))));
            var audio = DTDBase.CreateEbmlType("Audio", null) as EbmlMasterElement;
            audio.Children.Add(DTDBase.CreateEbmlType("SamplingFrequency", Convert.ToDouble(samplingFrequency)));
            audio.Children.Add(DTDBase.CreateEbmlType("Channels", channels));
            audio.Children.Add(DTDBase.CreateEbmlType("BitDepth", bitDepth));
            entry.Children.Add(audio);
            return entry;
        }
        /// <summary>
        /// 创建Srt字幕轨
        /// </summary>
        /// <param name="name">轨道名称</param>
        /// <param name="enabled"></param>
        /// <param name="trackID">轨ID，默认字幕是3</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateSrtTrackEntry(String name, Int32 trackID = 3, Boolean enabled = false)
        {
            var entry = DTDBase.CreateEbmlType("TrackEntry", null) as EbmlMasterElement;
            entry.Children.Add(DTDBase.CreateEbmlType("TrackNumber", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackUID", trackID));
            entry.Children.Add(DTDBase.CreateEbmlType("TrackType", Convert.ToInt32(EbmlTrackType.Subtitle)));
            //entry.Children.Add(DTDBase.CreateEbmlType("FlagDefault", 1));
            entry.Children.Add(DTDBase.CreateEbmlType("FlagEnabled", enabled ? 1 : 0));
            //entry.Children.Add(DTDBase.CreateEbmlType("FlagLacing", 0));
            entry.Children.Add(DTDBase.CreateEbmlType("Language", "zho"));//默认中文
            entry.Children.Add(DTDBase.CreateEbmlType("CodecID", "S_TEXT/UTF8"));
            entry.Children.Add(DTDBase.CreateEbmlType("CodecName", "UTF-8 Plain Text"));
            entry.Children.Add(DTDBase.CreateEbmlType("Name", name));
            return entry;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startPosition"></param>
        /// <param name="tags"></param>
        /// <returns></returns>
        public static EbmlMasterElement CreateTags(Int64 startPosition, params EbmlMasterElement[] tags)
        {
            var newTags = DTDBase.CreateEbmlType("Tags", null) as EbmlMasterElement;
            newTags.StartPosition = startPosition;
            newTags.SetForceValueLength(0, 8);
            if (tags.HasValue() == true)
            {
                foreach (var tag in tags)
                {
                    newTags.Children.Add(tag);
                }
            }
            return newTags;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="trackID"></param>
        /// <param name="duration"></param>
        /// <param name="cameraIP"></param>
        /// <param name="firstSimpleTime"></param>
        /// <param name="cameraId"></param>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        public static EbmlMasterElement CreateTag(Int32 trackID, TimeSpan duration, String cameraIP = null, DateTime? firstSimpleTime = null, Int32? cameraId = null, String deviceId = null)
        {
            var tag = DTDBase.CreateEbmlType("Tag", null) as EbmlMasterElement;
            var targets = DTDBase.CreateEbmlType("Targets", null) as EbmlMasterElement;
            targets.Children.Add(DTDBase.CreateEbmlType("TagTrackUID", trackID));
            tag.Children.Add(targets);
            var durationSimpleTag = DTDBase.CreateEbmlType("SimpleTag", null) as EbmlMasterElement;
            durationSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagName", "DURATION"));
            durationSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagString", duration.ToDurationString()));
            tag.Children.Add(durationSimpleTag);
            if (cameraIP.HasValue() == true)
            {
                var cameraSimpleTag = DTDBase.CreateEbmlType("SimpleTag", null) as EbmlMasterElement;
                cameraSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagName", "CAMERA"));
                cameraSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagString", cameraIP));
                tag.Children.Add(cameraSimpleTag);
            }
            if (firstSimpleTime.HasValue == true)
            {
                var firstSimpleTimeSimpleTag = DTDBase.CreateEbmlType("SimpleTag", null) as EbmlMasterElement;
                firstSimpleTimeSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagName", "FIRST_SIMPLE_TIME"));
                firstSimpleTimeSimpleTag.Children.Add(DTDBase.CreateEbmlType("TagString", firstSimpleTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffzzzzzz")));
                tag.Children.Add(firstSimpleTimeSimpleTag);
            }
            if (cameraId.HasValue == true)
            {
                var cameraIdTag = DTDBase.CreateEbmlType("SimpleTag", null) as EbmlMasterElement;
                cameraIdTag.Children.Add(DTDBase.CreateEbmlType("TagName", "CAMERA_ID"));
                cameraIdTag.Children.Add(DTDBase.CreateEbmlType("TagString", cameraId.Value.ToString()));
                tag.Children.Add(cameraIdTag);
            }
            if (deviceId.HasValue() == true)
            {
                var deviceIdTag = DTDBase.CreateEbmlType("SimpleTag", null) as EbmlMasterElement;
                deviceIdTag.Children.Add(DTDBase.CreateEbmlType("TagName", "DEVICE_ID"));
                deviceIdTag.Children.Add(DTDBase.CreateEbmlType("TagString", deviceId));
                tag.Children.Add(deviceIdTag);
            }
            return tag;
        }
        /// <summary>
        /// 转换成时间段字符串
        /// </summary>
        /// <param name="duration"></param>
        /// <returns></returns>
        public static String ToDurationString(this TimeSpan duration)
        {
            return $"{duration.ToString("hh\\:mm\\:ss")}.{duration.Milliseconds.ToString("000")}000000";
        }
        /// <summary>
        /// 创建一个占位用的CUES元素
        /// </summary>
        /// <param name="startPosition">开始位置</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateCues(Int64 startPosition)
        {
            var cues = DTDBase.CreateEbmlType("Cues", null) as EbmlMasterElement;
            cues.StartPosition = startPosition;
            cues.SetForceValueLength(0, 8);
            return cues;
        }
        /// <summary>
        /// 创建一个占位用的CUES元素
        /// </summary>
        /// <param name="startPosition">开始位置</param>
        /// <param name="totalLength">占位的VOID长度</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateCuesByVoid(Int64 startPosition, Int32 totalLength = 1024 * 32)
        {
            var cues = DTDBase.CreateEbmlType("Cues", null) as EbmlMasterElement;
            cues.StartPosition = startPosition;
            cues.SetForceValueLength(0, 8);
            var voidElement = DTDBase.CreateEbmlType("Void", new Byte[totalLength]) as EbmlBinary;
            voidElement.SetForceValueLength(0, 8);
            cues.Children.Add(voidElement);
            return cues;
        }
        /// <summary>
        /// 创建Void对象
        /// </summary>
        /// <param name="totalLength"></param>
        /// <returns></returns>
        public static EbmlElement CreateVoid(Int32 totalLength)
        {
            return DTDBase.CreateEbmlType("Void", new Byte[totalLength]);
        }
        /// <summary>
        /// 创建一个CuePoint元素
        /// </summary>
        /// <param name="cueTimeMilliseconds">相对第一帧的时间，单位：毫秒</param>
        /// <param name="trackID">轨道ID</param>
        /// <param name="clusterPosition">定位的Cluster元素在Segment中的位置，一般需要使用当前文件位置减去SeekHead的开始位置数值</param>
        /// <param name="relativePosition">Cluster中的第一个SimpleBlock，在Cluster中的相对位置</param>
        /// <param name="durationMilliseconds">Simple的时长，单位：毫秒</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateCuePoint(UInt64 cueTimeMilliseconds, Int32 trackID, Int64 clusterPosition, Int64? relativePosition = null, Int64? durationMilliseconds = null)
        {
            var cuePoint = DTDBase.CreateEbmlType("CuePoint", null) as EbmlMasterElement;
            cuePoint.Children.Add(DTDBase.CreateEbmlType("CueTime", cueTimeMilliseconds));
            var cueTrackPositions = DTDBase.CreateEbmlType("CueTrackPositions", null) as EbmlMasterElement;
            cueTrackPositions.Children.Add(DTDBase.CreateEbmlType("CueTrack", trackID));
            cueTrackPositions.Children.Add(DTDBase.CreateEbmlType("CueClusterPosition", clusterPosition));
            if (relativePosition.HasValue)
            {
                cueTrackPositions.Children.Add(DTDBase.CreateEbmlType("CueRelativePosition", relativePosition.Value));
            }
            if (durationMilliseconds.HasValue)
            {
                cueTrackPositions.Children.Add(DTDBase.CreateEbmlType("CueDuration", durationMilliseconds.Value));
            }
            cuePoint.Children.Add(cueTrackPositions);
            return cuePoint;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startPosition">开始位置</param>
        /// <param name="cueTimeMilliseconds">相对第一帧的时间，单位：毫秒</param>
        /// <returns></returns>
        public static EbmlMasterElement CreateCluster(Int64 startPosition, UInt64 cueTimeMilliseconds)
        {
            var cluster = DTDBase.CreateEbmlType("Cluster", null) as EbmlMasterElement;
            cluster.StartPosition = startPosition;
            cluster.SetForceValueLength(0, 8);
            cluster.Children.Add(DTDBase.CreateEbmlType("Timestamp", cueTimeMilliseconds));
            return cluster;
        }
        /// <summary>
        /// 将OSD时间转会为采样数据
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static Byte[] GetOSDTimeSimple(DateTime time)
        {
            return Encoding.UTF8.GetBytes(time.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        /// <summary>
        /// 将经纬度数据转换为采样数据
        /// </summary>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <returns></returns>
        public static Byte[] GetGpsSimple(Double longitude, Double latitude)
        {
            return Encoding.UTF8.GetBytes($"{Math.Round(longitude, 8)},{Math.Round(latitude, 8)}");
        }

        /// <summary>
        /// 将经纬度数据转换为采样数据
        /// </summary>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <param name="speed">航行速度，单位km/h</param>
        /// <param name="course">地面航向，真北方向顺时针0-359.999，目前不支持</param>
        /// <returns></returns>
        public static Byte[] GetGpsSimple(Double longitude, Double latitude, Double? speed, Double? course)
        {
            return Encoding.UTF8.GetBytes($"{Math.Round(longitude, 8)},{Math.Round(latitude, 8)},{speed},{course}");
        }

        /// <summary>
        /// 将经纬度数据转换为采样数据
        /// </summary>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <param name="speed">航行速度，单位km/h</param>
        /// <param name="course">地面航向，真北方向顺时针0-359.999，目前不支持</param>
        /// <param name="accX">加速度计X轴加速度，单位为m/s2</param>
        /// <param name="accY">加速度计Y轴加速度，单位为m/s2</param>
        /// <returns></returns>
        public static Byte[] GetGpsSimple(Double longitude, Double latitude, Double? speed, Double? course, Double? accX, Double? accY)
        {
            return Encoding.UTF8.GetBytes($"{Math.Round(longitude, 8)},{Math.Round(latitude, 8)},{speed},{course},{accX},{accY}");
        }
        /// <summary>
        /// 将采样数据转换为经纬度
        /// </summary>
        /// <param name="value">采样数据</param>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <returns></returns>
        public static Boolean GetGpsSimple(Byte[] value, out Double longitude, out Double latitude)
        {
            latitude = 0; longitude = 0;
            var values = Encoding.UTF8.GetString(value).Split(new String[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            if (values.Length < 2) return false;
            if (double.TryParse(values[0], out longitude) == false) return false;
            if (double.TryParse(values[1], out latitude) == false) return false;
            return true;
        }
        /// <summary>
        /// 将采样数据转换为经纬度
        /// </summary>
        /// <param name="value">采样数据</param>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <param name="speed">航行速度，单位km/h</param>
        /// <param name="course">地面航向，真北方向顺时针0-359.999，目前不支持</param>
        /// <returns></returns>
        public static Boolean GetGpsSimple(Byte[] value, out Double longitude, out Double latitude, out Double? speed, out Double? course)
        {
            latitude = 0; longitude = 0;
            course = null; speed = null;
            var values = Encoding.UTF8.GetString(value).Split(new String[] { "," }, StringSplitOptions.None);
            if (values.Length < 2) return false;
            if (double.TryParse(values[0], out longitude) == false) return false;
            if (double.TryParse(values[1], out latitude) == false) return false;
            if (values.Length >= 3)
            {
                if (String.IsNullOrEmpty(values[2]) == false)
                {
                    double sp = 0;
                    if (double.TryParse(values[2], out sp) == false) return false;
                    speed = sp;
                }
            }
            if (value.Length >= 4)
            {
                if (String.IsNullOrEmpty(values[3]) == false)
                {
                    double cs = 0;
                    if (double.TryParse(values[3], out cs) == false) return false;
                    course = cs;
                }
            }
            return true;
        }
        /// <summary>
        /// 将采样数据转换为经纬度
        /// </summary>
        /// <param name="value">采样数据</param>
        /// <param name="longitude">经度，小数点后8位</param>
        /// <param name="latitude">维度，小数点后8位</param>
        /// <param name="speed">航行速度，单位km/h</param>
        /// <param name="course">地面航向，真北方向顺时针0-359.999，目前不支持</param>
        /// <param name="accX">加速度计X轴加速度，单位为m/s2</param>
        /// <param name="accY">加速度计Y轴加速度，单位为m/s2</param>
        /// <returns></returns>
        public static Boolean GetGpsSimple(Byte[] value, out Double longitude, out Double latitude, out Double? speed, out Double? course, out Double? accX, out Double? accY)
        {
            latitude = 0; longitude = 0;
            course = null; speed = null;
            accX = null; accY = null;
            var values = Encoding.UTF8.GetString(value).Split(new String[] { "," }, StringSplitOptions.None);
            if (values.Length < 2) return false;
            if (double.TryParse(values[0], out longitude) == false) return false;
            if (double.TryParse(values[1], out latitude) == false) return false;
            if (values.Length >= 3)
            {
                if (String.IsNullOrEmpty(values[2]) == false)
                {
                    double sp = 0;
                    if (double.TryParse(values[2], out sp) == false) return false;
                    speed = sp;
                }
            }
            if (value.Length >= 4)
            {
                if (String.IsNullOrEmpty(values[3]) == false)
                {
                    double cs = 0;
                    if (double.TryParse(values[3], out cs) == false) return false;
                    course = cs;
                }
            }
            if(value.Length >= 5)
            {
                if (String.IsNullOrEmpty(values[4]) == false)
                {
                    double acc = 0;
                    if (double.TryParse(values[4], out acc) == true)
                    {
                        accX = acc;
                    }
                }
            }
            if (value.Length >= 6)
            {
                if (String.IsNullOrEmpty(values[5]) == false)
                {
                    double acc = 0;
                    if (double.TryParse(values[5], out acc) == true)
                    {
                        accY = acc;
                    }
                }
            }
            return true;
        }
    }
}
