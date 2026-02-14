using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Howell.DotNet.Extensions.IO;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// NAL Unit Packet
    /// </summary>
    public class NaluPacket : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public NaluPacket()
        {
            this.StartCode = 0x00000001;
            this.Header = new NaluHeader();
            this.DataPointer = new Byte[0];
        }
        /// <summary>
        /// 开始标记  4字节 '0x00000001'
        /// </summary>
        public Int32 StartCode { get; set; }
        /// <summary>
        /// NAL Unit 包头结构
        /// </summary>
        public NaluHeader Header { get; set; }
        /// <summary>
        /// 数据内容
        /// </summary>
        public Byte[] DataPointer { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.StartCode = reader.ReadInt32();
            this.Header = new NaluHeader();
            this.Header.ReadBitFormat(reader);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.Write(this.StartCode);
            this.Header.WriteBitFormat(writer);
            if(this.DataPointer != null)
            {
                writer.Write(this.DataPointer);
            }
        }
        #endregion


    }

    /// <summary>
    /// NAL Unit Packet
    /// </summary>
    public class NaluPacketEx : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public NaluPacketEx()
        {
            this.StartCode = 0x00000001;
            this.Header = new NaluHeader();
            this.DataPointer = new Byte[0];
        }
        /// <summary>
        /// 开始标记  4字节 '0x00000001'
        /// </summary>
        public Int32 StartCode { get; set; }
        /// <summary>
        /// NAL Unit 包头结构
        /// </summary>
        public NaluHeader Header { get; set; }
        /// <summary>
        /// 数据内容
        /// </summary>
        public Byte[] DataPointer { get; set; }

        #region IBitSerializable 成员
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.StartCode = reader.ReadInt32();
            this.Header = new NaluHeader();
            this.Header.ReadBitFormat(reader);
            Int64 position = reader.BaseStream.Position;
            Int64 endPosition = position;
            Byte b1 = 255, b2 = 255, b3 = 255, b4 = 255;
            while (reader.BaseStream.Position <= reader.BaseStream.Length - 8)
            {
                b1 = b2;
                b2 = b3;
                b3 = b4;
                b4 = reader.ReadByte();
                if(b1 == 0 && b2 == 0 && b3 == 0 && b4 == 1)
                {
                    endPosition = reader.BaseStream.Position - 4 * 8;
                    break;
                }
            };
            if (endPosition == position) endPosition = reader.BaseStream.Position;
            reader.BaseStream.Position = position;
            this.DataPointer = reader.ReadBytes(Convert.ToInt32((endPosition - position) / 8));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.Write(this.StartCode);
            this.Header.WriteBitFormat(writer);
            if (this.DataPointer != null)
            {
                writer.Write(this.DataPointer);
            }
        }
        #endregion
    }
}
