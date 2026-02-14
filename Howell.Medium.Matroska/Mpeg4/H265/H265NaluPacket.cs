using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{

    /// <summary>
    /// NAL Unit Packet
    /// </summary>
    public class H265NaluPacket : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public H265NaluPacket()
        {
            this.StartCode = 0x00000001;
            this.Header = new H265NaluHeader();
            this.DataPointer = new Byte[0];
        }
        /// <summary>
        /// 开始标记  4字节 '0x00000001'
        /// </summary>
        public Int32 StartCode { get; set; }
        /// <summary>
        /// NAL Unit 包头结构
        /// </summary>
        public H265NaluHeader Header { get; set; }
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
            this.Header = new H265NaluHeader();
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
            if (this.DataPointer != null)
            {
                writer.Write(this.DataPointer);
            }
        }

        #endregion
    }


    /// <summary>
    /// NAL Unit Packet
    /// </summary>
    public class H265NaluPacketEx : IBitSerializable
    {
        /// <summary>
        /// 
        /// </summary>
        public H265NaluPacketEx()
        {
            this.StartCode = 0x00000001;
            this.Header = new H265NaluHeader();
            this.DataPointer = new Byte[0];
        }
        /// <summary>
        /// 开始标记  4字节 '0x00000001'
        /// </summary>
        public Int32 StartCode { get; set; }
        /// <summary>
        /// NAL Unit 包头结构
        /// </summary>
        public H265NaluHeader Header { get; set; }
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
            this.Header = new H265NaluHeader();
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
                if (b1 == 0 && b2 == 0 && b3 == 0 && b4 == 1)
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
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte [] GetNaluBytes()
        {
            Byte [] datas = Header.ToBytes();
            Byte[] result = new byte[datas.Length + this.DataPointer.Length];
            Array.Copy(datas, 0, result, 0, datas.Length);
            Array.Copy(DataPointer, 0, result, datas.Length, DataPointer.Length);
            return result;
        }
    }
}
