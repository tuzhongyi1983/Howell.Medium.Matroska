using Howell.Medium.Matroska.Ebmls;
using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// 样本块结构
    /// </summary>
    public class SimpleBlockHeader
    {
        /// <summary>
        /// 
        /// </summary>
        public SimpleBlockHeader()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="trackNumber"></param>
        /// <param name="timestamp"></param>
        /// <param name="headerFlags"></param>
        public SimpleBlockHeader(VInt trackNumber, short timestamp, SimpleBlockHeaderFlags headerFlags)
        {
            TrackNumber = trackNumber;
            Timestamp = timestamp;
            HeaderFlags = headerFlags;
        }



        /// <summary>
        /// 轨编号，从1开始
        /// </summary>
        public VInt TrackNumber { get; set; }
        /// <summary>
        /// 相对于Cluster的TimeStamp的时间，单位：毫秒
        /// </summary>
        public Int16 Timestamp { get; set; }
        /// <summary>
        /// 头标记
        /// </summary>
        public SimpleBlockHeaderFlags HeaderFlags { get; set; }


    }
    /// <summary>
    /// SimpleBlock头标记
    /// </summary>
    public enum SimpleBlockHeaderFlags : Byte
    {
        /// <summary>
        /// Keyframe, set when the Block contains only keyframes
        /// </summary>
        KeyframeOnly = 0x80,
        /// <summary>
        /// Invisible, the codec SHOULD decode this frame but not display it
        /// </summary>
        Invisible = 0x08,
        /// <summary>
        /// 
        /// </summary>
        XiphLacing = 0x02,
        /// <summary>
        /// 
        /// </summary>
        FixedSizeLacing = 0x04,
        /// <summary>
        /// 
        /// </summary>
        EBMLLacing = 0x06,
        /// <summary>
        /// Discardable, the frames of the Block can be discarded during playing if needed
        /// </summary>
        Discardable = 0x01,
        /// <summary>
        /// 
        /// </summary>
        None = 0x00,
    }
    /// <summary>
    /// SimpleBlock，目前只支持单帧模式，不支持Lacing 
    /// </summary>
    public class SimpleBlock : EbmlBinary
    {
        /// <summary>
        /// 
        /// </summary>
        public SimpleBlock()
            : base(new EbmlId(0xA3))
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="header"></param>
        /// <param name="simpleData"></param>
        public SimpleBlock(SimpleBlockHeader header, Byte[] simpleData)
            : base(new EbmlId(0xA3))
        {
            this.Header = header;
            this.Value = simpleData;
        }
        /// <summary>
        /// 头信息
        /// </summary>
        public SimpleBlockHeader Header { get; set; }

        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public override bool IsContainer => false;
        /// <summary>
        /// 判断长度是否有效
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public override bool LengthValidate(Int64 length)
        {
            if (length < 0)
                return false;
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override UInt64 GetLength()
        {
            var eleSize = GetElementSize();
            return (UInt64)eleSize.Length + eleSize.Value + (UInt64)ElementId.Length;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override VInt GetElementSize()
        {
            if (ForceValueLength.HasValue)
            {
                return new VInt((UInt64)ForceValueLength.Value);
            }
            return new VInt((UInt64)(this.Value?.Length ?? 0) + 4);
        }

        /// <summary>
        /// 写入元素
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Write(EbmlStream stream)
        {
            Int32 l1 = stream.Write(this.ElementId);
            var size = this.GetElementSize();
            Int32 l2 = stream.Write(size);
            stream.Write(this.Header.TrackNumber.GetEncodedValue(), this.Header.TrackNumber.Length);
            stream.Write(this.Header.Timestamp, 2);
            stream.Write((Byte)this.Header.HeaderFlags, 1);
            Int32 l3 = stream.Write(this.Value, 0, this.Value.Length);
            return l1 + l2 + l3 + 4;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Read(EbmlStream stream)
        {
            EbmlId id; VInt size;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            VInt track;
            Int32 l3 = stream.Read(out track);
            Int64 timestamp;
            Int32 l4 = stream.Read(out timestamp, 2);
            Int64 flags;
            Int32 l5 = stream.Read(out flags, 1);
            this.Header = new SimpleBlockHeader(track, Convert.ToInt16(timestamp), (SimpleBlockHeaderFlags)flags);
            Byte[] buffer = new byte[size.Value - 4];
            Int32 l6 = stream.Read(buffer, 0, buffer.Length);
            this.Value = buffer;
            return l1 + l2 + l3 + l4 + l5 + l6;
        }
    }

    /// <summary>
    /// Block，目前只支持单帧模式，不支持Lacing 
    /// </summary>
    public class Block : EbmlBinary
    {
        /// <summary>
        /// 
        /// </summary>
        public Block()
            : base(new EbmlId(0xA1))
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="header"></param>
        /// <param name="simpleData"></param>
        public Block(SimpleBlockHeader header, Byte[] simpleData)
            : base(new EbmlId(0xA1))
        {
            this.Header = header;
            this.Value = simpleData;
        }
        /// <summary>
        /// 头信息
        /// </summary>
        public SimpleBlockHeader Header { get; set; }

        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public override bool IsContainer => false;
        /// <summary>
        /// 判断长度是否有效
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public override bool LengthValidate(Int64 length)
        {
            if (length < 0)
                return false;
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override UInt64 GetLength()
        {
            var eleSize = GetElementSize();
            return (UInt64)eleSize.Length + eleSize.Value + (UInt64)ElementId.Length;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override VInt GetElementSize()
        {
            if (ForceValueLength.HasValue)
            {
                return new VInt((UInt64)ForceValueLength.Value);
            }
            return new VInt((UInt64)(this.Value?.Length ?? 0) + 4);
        }

        /// <summary>
        /// 写入元素
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Write(EbmlStream stream)
        {
            Int32 l1 = stream.Write(this.ElementId);
            var size = this.GetElementSize();
            Int32 l2 = stream.Write(size);
            stream.Write(this.Header.TrackNumber.GetEncodedValue(), this.Header.TrackNumber.Length);
            stream.Write(this.Header.Timestamp, 2);
            stream.Write((Byte)this.Header.HeaderFlags, 1);
            Int32 l3 = stream.Write(this.Value, 0, this.Value.Length);
            return l1 + l2 + l3 + 4;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Read(EbmlStream stream)
        {
            EbmlId id; VInt size;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            VInt track;
            Int32 l3 = stream.Read(out track);
            Int64 timestamp;
            Int32 l4 = stream.Read(out timestamp, 2);
            Int64 flags;
            Int32 l5 = stream.Read(out flags, 1);
            this.Header = new SimpleBlockHeader(track, Convert.ToInt16(timestamp), (SimpleBlockHeaderFlags)flags);
            Byte[] buffer = new byte[size.Value - 4];
            Int32 l6 = stream.Read(buffer, 0, buffer.Length);
            this.Value = buffer;
            return l1 + l2 + l3 + l4 + l5 + l6;
        }
    }
}
