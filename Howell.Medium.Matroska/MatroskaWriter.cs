using Howell.Medium.Matroska.Ebmls;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Core;
using System.IO;
using System.Linq;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// MKV文件写入器
    /// </summary>
    public class MatroskaWriter : IDisposable
    {
        //MKV文件一共3个轨，视频轨(TrackID= 1)，OSD时间字幕轨(TrackID= 3)，GPS坐标轨(TrackID= 4),2预留给音频
        //OSD时间字幕轨：（UTF8字符串）
        //内容格式：2024-09-20 13:40:15
        //GPS坐标轨：（UTF8字符串）
        //内容格式：121.309200,31.201013

        /// <summary>
        /// 视频轨道ID
        /// </summary>
        public const Int32 VideoTrackID = 1;
        /// <summary>
        /// 音频轨道ID
        /// </summary>
        public const Int32 AudioTrackID = 2;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileInfo"></param>
        public MatroskaWriter(MatroskaFileInfo fileInfo) 
        {
            this.HeadWritten = false;
            this.FileInfo = fileInfo;
            this.LastFrameTimestamp = fileInfo.FirstSimpleTimeStamp;
            this.OSDTime = new DateTime(1970, 1, 1, 0, 0, 0,DateTimeKind.Local);
            this.EbmlStream = EbmlStream.CreateFileStream(fileInfo.FileName);
        }    
        /// <summary>
        /// 文件路径
        /// </summary>
        public MatroskaFileInfo FileInfo { get; private set; }
        /// <summary>
        /// Ebml数据了
        /// </summary>
        public EbmlStream EbmlStream { get; private set; }

        private EbmlMasterElement _ebmlElement = null;
        private EbmlMasterElement _segmentElement = null;
        private EbmlMasterElement _seekHeadElement = null;
        private EbmlElement _seekVoidElement = null;
        private EbmlMasterElement _segmentInfoElement = null;
        private EbmlMasterElement _videoElement = null;
        private EbmlMasterElement _audioElement = null;
        private EbmlMasterElement _videoTagElement = null;
        private EbmlMasterElement _audioTagElement = null;

        private EbmlMasterElement _cuesElement = null;
        private EbmlElement _cuesVoidElement = null;

        private Dictionary<String, EbmlMasterElement> _subtitleElements = new Dictionary<String, EbmlMasterElement>();

        /// <summary>
        /// 是否已写入文件头
        /// </summary>
        public Boolean HeadWritten {  get; private set; }  = false;
        /// <summary>
        /// OSD时间
        /// </summary>
        public DateTime OSDTime { get; set; }
        /// <summary>
        /// 最后一帧的时标，单位：毫秒
        /// </summary>
        public UInt64 LastFrameTimestamp { get;  set; } = 0;
        /// <summary>
        /// 当前正在写入的Cluster
        /// </summary>
        public EbmlMasterElement CurrentCluster { get; private set; }
        /// <summary>
        /// 写入文件头
        /// </summary>
        /// <returns></returns>
        public Int64 WriteHead()
        {
            lock (this)
            {
                WriteEbml();
                WriteSegment();
                WriteSeekVoid();
                WriteSegmentInfo();
                WriteTracks();
                WriteTags();
                WriteCues();
                WriteSeekHead();
                this.HeadWritten = true;
                return this.EbmlStream.Stream.Length;
            }
        }

        /// <summary>
        /// 优先写Ebml数据包头
        /// </summary>
        /// <returns></returns>
        private Int64 WriteEbml()
        {
            _ebmlElement =  MatroskaUtil.CreateEBML();
            return _ebmlElement.WriteAll(this.EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteSegment()
        {
            //创建SEGEMENT
            _segmentElement = MatroskaUtil.CreateSegment(EbmlStream.Stream.Position);
            return _segmentElement.Write(EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteSeekVoid()
        {
            Dictionary<EbmlId, Int64> seeks = new Dictionary<EbmlId, Int64>();
            _seekHeadElement = MatroskaUtil.CreateSeekHead(EbmlStream.Stream.Position);
            _seekVoidElement = MatroskaUtil.CreateFixedVoid(256, EbmlStream.Stream.Position);
            return  _seekVoidElement.Write(EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteSegmentInfo()
        {
            _segmentInfoElement = MatroskaUtil.CreateSegmentInfo(EbmlStream.Stream.Position,this.FileInfo.FirstSimpleTime, this.FileInfo.Title);
            //添加Seek
            _seekHeadElement.Children.Add(MatroskaUtil.CreateSeek(_segmentInfoElement.ElementId, _segmentInfoElement.StartPosition - _seekVoidElement.StartPosition));
            return  _segmentInfoElement.WriteAll(EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        private Int64 WriteTracks()
        {
            List<EbmlMasterElement> trackList = new List<EbmlMasterElement>();
            if (this.FileInfo.Video != null)
            {
                if (this.FileInfo.Video.Codec == VideoCodec.H264)
                {
                    _videoElement = MatroskaUtil.CreateH264TrackEntry(this.FileInfo.Video.CodecPrivate, this.FileInfo.Video.FrameRate,
                        this.FileInfo.Video.PixedWidth, this.FileInfo.Video.PixedHeight);
                    trackList.Add(_videoElement);
                }
                else if(this.FileInfo.Video.Codec == VideoCodec.H265)
                {
                    _videoElement = MatroskaUtil.CreateH264TrackEntry(this.FileInfo.Video.CodecPrivate, this.FileInfo.Video.FrameRate,
                        this.FileInfo.Video.PixedWidth, this.FileInfo.Video.PixedHeight);
                    trackList.Add(_videoElement);
                }
                else
                {
                    throw new NotSupportedException($"Video Codecs:{this.FileInfo.Video.Codec} is not supported.");
                }
            }
            if(this.FileInfo.Audio != null)
            {
                if(this.FileInfo.Audio.Codec == AudioCodec.AAC)
                {
                   _audioElement = MatroskaUtil.CreateAACTrackEntry(this.FileInfo.Audio.CodecPrivate,
                        this.FileInfo.Audio.SamplingFrequency , this.FileInfo.Audio.Channels, this.FileInfo.Audio.BitDepth);
                    trackList.Add(_audioElement);
                }
                else if (this.FileInfo.Audio.Codec == AudioCodec.PCM)
                {
                    _audioElement = MatroskaUtil.CreatePCMTrackEntry(this.FileInfo.Audio.CodecPrivate,
                         this.FileInfo.Audio.SamplingFrequency, this.FileInfo.Audio.Channels, this.FileInfo.Audio.BitDepth);
                    trackList.Add(_audioElement);
                }
            }
            if(this.FileInfo.Subtitles != null)
            {
                foreach (var subtitle in this.FileInfo.Subtitles)
                {
                    var  subtitleElement = MatroskaUtil.CreateSrtTrackEntry(subtitle.Name, subtitle.TrackID);
                    this._subtitleElements.Add(subtitle.Name, subtitleElement);
                    trackList.Add(subtitleElement);
                }
            }
            var tracks = MatroskaUtil.CreateTracks(this.EbmlStream.Stream.Position, trackList.ToArray());
            //添加Seek
            _seekHeadElement.Children.Add(MatroskaUtil.CreateSeek(tracks.ElementId, tracks.StartPosition - _seekVoidElement.StartPosition));
            return tracks.WriteAll(this.EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteTags()
        {
            List<EbmlMasterElement> tagList = new List<EbmlMasterElement>();
            if (_videoElement != null)
            {
                _videoTagElement = MatroskaUtil.CreateTag(1, TimeSpan.Zero, this.FileInfo.CameraIp, this.FileInfo.FirstSimpleTime, this.FileInfo.CameraId,this.FileInfo.DeviceId);
                tagList.Add(_videoTagElement);
            }
            if (_audioElement != null)
            {
                _audioTagElement = MatroskaUtil.CreateTag(2, TimeSpan.Zero, this.FileInfo.CameraIp, this.FileInfo.FirstSimpleTime, this.FileInfo.CameraId, this.FileInfo.DeviceId);
                tagList.Add(_audioTagElement);
            }
            var tags = MatroskaUtil.CreateTags(this.EbmlStream.Stream.Position, tagList.ToArray());
            //添加Seek
            _seekHeadElement.Children.Add(MatroskaUtil.CreateSeek(tags.ElementId, tags.StartPosition - _seekVoidElement.StartPosition));
            return tags.WriteAll(this.EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteCues()
        {
            _cuesElement = MatroskaUtil.CreateCuesByVoid(this.EbmlStream.Stream.Position);
            _cuesVoidElement = _cuesElement.Children.First();
            //添加Seek
            _seekHeadElement.Children.Add(MatroskaUtil.CreateSeek(_cuesElement.ElementId, _cuesElement.StartPosition - _seekVoidElement.StartPosition));
            return _cuesElement.WriteAll(this.EbmlStream);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Int64 WriteSeekHead()
        {
            var clusterType = DTDBase.GetEbmlType("Cluster");
            _seekHeadElement.Children.Add(MatroskaUtil.CreateSeek(clusterType.Id, this.EbmlStream.Stream.Position - _seekVoidElement.StartPosition));
            _seekVoidElement =  _seekVoidElement.RewriteSeekHead(_seekHeadElement, this.EbmlStream);
            return (Int64)_seekHeadElement.GetLength();
        }
        /// <summary>
        /// 获取打包的轨道ID
        /// </summary>
        private Int32 GetClusterTrackID()
        {
            if (_videoElement != null) return 1;
            if (_audioElement != null) return 2;
            return 1;
        }
        /// <summary>
        /// 打包Cluster
        /// </summary>
        /// <param name="newClusterTimestamp">新簇中的第一个数据的时标，单位：毫秒</param>
        /// <returns>返回新的簇对象</returns>
        public EbmlMasterElement ChangeCluster(UInt64 newClusterTimestamp)
        {
            lock (this)
            {
                if (CurrentCluster != null)
                {
                    CurrentCluster.WriteAll(this.EbmlStream);
                    var timestampElement = (CurrentCluster.Children.First() as EbmlUInteger);
                    var timestamp = timestampElement.Value;
                    var cuePosition = CurrentCluster.StartPosition - _seekHeadElement.StartPosition;
                    var cuePointElement = MatroskaUtil.CreateCuePoint(timestamp, GetClusterTrackID(), cuePosition, (long)timestampElement.GetLength());
                    _cuesVoidElement = _cuesVoidElement.WriteCuePoint(cuePointElement, this.EbmlStream);
                }
                CurrentCluster = MatroskaUtil.CreateCluster(this.EbmlStream.Stream.Position, newClusterTimestamp - this.FileInfo.FirstSimpleTimeStamp);
                CurrentCluster.Timestamp = newClusterTimestamp;
                return CurrentCluster;
            }
        }
        /// <summary>
        /// 写入采样数据
        /// </summary>
        /// <param name="trackID">轨道ID</param>
        /// <param name="simpleTimestamp">采样时标，单位：ms</param>
        /// <param name="simpleData">采样数据</param>
        /// <param name="isKeyFrame">是否独立的关键帧</param>
        /// <returns></returns>
        public SimpleBlock WriteSimple(Int32 trackID,UInt64 simpleTimestamp, Byte[] simpleData, Boolean isKeyFrame = false)
        {
            lock (this)
            {
                if (CurrentCluster == null) throw new InvalidOperationException("Cluster is not created.");
                Int16 timestamp = 0;
                Boolean timestampError = false;
                //音频
                if (trackID == 2)
                {
                    if(CurrentCluster.AudoTimestamp.HasValue == false)
                    {
                        CurrentCluster.AudoTimestamp = simpleTimestamp;
                    }
                    try
                    {
                        timestamp = Convert.ToInt16(simpleTimestamp - CurrentCluster.AudoTimestamp.Value);
                    }
                    catch
                    {
                        throw new FormatException($"Audio Timestamp is invalid {this.FileInfo.FileName}.SimpleValue:{simpleTimestamp}, ClusterValue:{CurrentCluster.AudoTimestamp.Value}");
                    }
                }
                else
                {
                    try
                    {
                        timestamp =  Convert.ToInt16(simpleTimestamp - CurrentCluster.Timestamp);
                    }
                    catch 
                    {
                        //时间戳溢出，使用最后一个正确的时间戳+40ms
                        timestampError = true;
                        timestamp = Convert.ToInt16(this.LastFrameTimestamp - CurrentCluster.Timestamp + 40);
                    }
                }
                SimpleBlockHeader header = new SimpleBlockHeader(new VInt((ulong)trackID), timestamp, isKeyFrame ? SimpleBlockHeaderFlags.KeyframeOnly : SimpleBlockHeaderFlags.None);
                SimpleBlock block = new SimpleBlock(header, simpleData);
                CurrentCluster.Children.Add(block);
                if (trackID == 1 && timestampError == false)
                {
                    this.LastFrameTimestamp = simpleTimestamp;
                }
                return block;
            }
        }
        /// <summary>
        /// 写入采样数据，BlockGroup
        /// </summary>
        /// <param name="trackID">轨道ID</param>
        /// <param name="simpleTimestamp">采样时标，单位：ms</param>
        /// <param name="simpleData">采样数据</param>
        /// <param name="duration">时长，单位：ms</param>
        /// <returns></returns>
        public EbmlMasterElement WriteBlockGroup(Int32 trackID, UInt64 simpleTimestamp, Byte[] simpleData,Int32 duration)
        {
            lock (this)
            {
                var blockGroup = DTDBase.CreateEbmlType("BlockGroup", null) as EbmlMasterElement;
                
                Int16 timestamp = 0;
                if(Int16.TryParse((simpleTimestamp - CurrentCluster.Timestamp).ToString(), out timestamp) == false || timestamp < 0)
                {
                    timestamp = 0;
                }
                SimpleBlockHeader header = new SimpleBlockHeader(new VInt((ulong)trackID), timestamp, SimpleBlockHeaderFlags.None);
                Block block = new Block(header, simpleData);
                blockGroup.Children.Add(block);
                var blockDuration = DTDBase.CreateEbmlType("BlockDuration", duration);
                blockGroup.Children.Add(blockDuration);
                CurrentCluster.Children.Add(blockGroup);
                this.LastFrameTimestamp = simpleTimestamp;
                return blockGroup;
            }
        }
        /// <summary>
        /// 写入缓存并封包
        /// </summary>
        public void Flush()
        {
            lock (this)
            {
                try
                {
                    var duration = GetDuration();
                    _segmentInfoElement.RewriteDuration(this.EbmlStream, duration);
                    _segmentElement?.RewriteSegmentSize(this.EbmlStream);
                }
                catch { }
            }
        }
        /// <summary>
        /// 获取文件时长
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetDuration()
        {
            var ms = this.LastFrameTimestamp - this.FileInfo.FirstSimpleTimeStamp;
            var duration = TimeSpan.FromMilliseconds(ms);
            return duration;
        }
        /// <summary>
        /// 销毁对象
        /// </summary>
        public void Dispose()
        {
            if (EbmlStream != null)
            {
                EbmlStream.Dispose();
                EbmlStream = null;
            }
        }
    }
}
