using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{

    /// <summary>
    /// SPS数据包
    /// </summary>
    public class SequenceParameterSetPacket : IBitSerializable
    {
        /// <summary>
        /// SPS字节长度
        /// </summary>
        public Int16 SequenceParameterSetLength { get; set; }
        /// <summary>
        /// SPS数据
        /// </summary>
        public Byte [] SPSData { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.SequenceParameterSetLength =  reader.ReadInt16();
            this.SPSData = reader.ReadBytes(this.SequenceParameterSetLength);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            this.SequenceParameterSetLength = (Int16)this.SPSData.Length;
            writer.Write(this.SequenceParameterSetLength);
            writer.Write(this.SPSData);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return this.SPSData.Length + 2;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            Byte[] result = new Byte[GetLength()];
            result[0] = Convert.ToByte((this.SequenceParameterSetLength >> 8) & 0xFF);
            result[1] = Convert.ToByte((this.SequenceParameterSetLength >> 0) & 0xFF);
            Array.Copy(this.SPSData, 0, result, 2, this.SPSData.Length);
            return result;
        }
    }
    /// <summary>
    /// PPS数据包
    /// </summary>
    public class PictureParameterSetPacket : IBitSerializable
    {
        /// <summary>
        /// PPS字节长度
        /// </summary>
        public Int16 PictureParameterSetLength { get; set; }
        /// <summary>
        /// PPS数据
        /// </summary>
        public Byte[] PPSData { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.PictureParameterSetLength = reader.ReadInt16();
            this.PPSData = reader.ReadBytes(this.PictureParameterSetLength);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            this.PictureParameterSetLength = (Int16)this.PPSData.Length;
            writer.Write(this.PictureParameterSetLength);
            writer.Write(this.PPSData);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return this.PPSData.Length + 2;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            Byte[] result = new Byte[GetLength()];
            result[0] = Convert.ToByte((this.PictureParameterSetLength >> 8) & 0xFF);
            result[1] = Convert.ToByte((this.PictureParameterSetLength >> 0) & 0xFF);
            Array.Copy(this.PPSData, 0, result, 2, this.PPSData.Length);
            return result;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class AVCDecoderConfigurationRecord : IBitSerializable
    {
        /// <summary>
        /// 版本
        /// </summary>
        public Byte ConfigurationVersion { get; set; } = 1;
        /// <summary>
        /// AVC文件格式，SPS[1],0x42=Base Line
        /// </summary>
        public Byte AVCProfileIndication { get; set; } = 0x42;
        /// <summary>
        /// SPS[2]
        /// </summary>
        public Byte ProfileCompatibility { get; set; } 
        /// <summary>
        /// SPS[3]
        /// </summary>
        public Byte AVCLevelIndication { get; set; }
        /// <summary>
        /// 6位，111111
        /// </summary>
        public Int32 Reserved1 { get; set; } = 0x3F;
        /// <summary>
        /// H264中，该值始终是3, LengthSizeMinusOne + (Reserved1 << 2) = 0xFF
        /// </summary>
        public Int32 LengthSizeMinusOne { get; set; } = 0x03;
        /// <summary>
        /// 3位，111
        /// </summary>
        public Int32 Reserved2 { get; set; } = 0x07;
        /// <summary>
        /// 5位，SPS数量，一般都是：1
        /// </summary>
        public Int32 NumOfSequenceParameterSets { get; set; } = 1;
        /// <summary>
        /// SPS数据包
        /// </summary>
        public SequenceParameterSetPacket [] SPSPackets { get; set; }
        /// <summary>
        /// PPS数量，一般都是：1
        /// </summary>
        public Byte NumOfPictureParameterSets { get; set; } = 1;
        /// <summary>
        /// PPS数据包
        /// </summary>
        public PictureParameterSetPacket [] PPSPackets { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.ConfigurationVersion = reader.ReadByte();
            this.AVCProfileIndication = reader.ReadByte();
            this.ProfileCompatibility = reader.ReadByte();
            this.AVCLevelIndication = reader.ReadByte();
            this.Reserved1 = reader.ReadBits(6);
            this.LengthSizeMinusOne = reader.ReadBits(2);
            this.Reserved2 = reader.ReadBits(3);
            this.NumOfSequenceParameterSets = reader.ReadBits(5);
            this.SPSPackets = new SequenceParameterSetPacket[this.NumOfSequenceParameterSets];
            for(int i = 0;i < this.SPSPackets.Length;++i)
            {
                this.SPSPackets[i].ReadBitFormat(reader);
            }
            this.NumOfPictureParameterSets = reader.ReadByte();
            this.PPSPackets = new PictureParameterSetPacket[this.NumOfPictureParameterSets];
            for (int i = 0; i < this.PPSPackets.Length; ++i)
            {
                this.PPSPackets[i].ReadBitFormat(reader);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.Write(this.ConfigurationVersion);
            writer.Write(this.AVCProfileIndication);
            writer.Write(this.ProfileCompatibility);
            writer.Write(this.AVCLevelIndication);
            writer.WriteBits(this.Reserved1, 6);
            writer.WriteBits(this.LengthSizeMinusOne, 2);
            writer.WriteBits(this.Reserved2, 3);
            writer.WriteBits(this.NumOfSequenceParameterSets,5);
            for(int i = 0; i < this.SPSPackets.Length; ++i)
            {
                this.SPSPackets[i].WriteBitFormat(writer);
            }
            writer.Write(this.NumOfPictureParameterSets);
            for (int i = 0; i < this.PPSPackets.Length; ++i)
            {
                this.PPSPackets[i].WriteBitFormat(writer);
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            Int32 result = 7;
            for(int i = 0;i < this.SPSPackets.Length;++i)
            {
                result += this.SPSPackets[i].GetLength();
            }
            for(int i = 0;i < this.PPSPackets.Length;++i)
            {
                result += this.PPSPackets[i].GetLength();
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte [] ToBytes()
        {
            Byte[] result = new byte[GetLength()];
            result[0] = this.ConfigurationVersion;
            result[1] = this.AVCProfileIndication;
            result[2] = this.ProfileCompatibility;
            result[3] = this.AVCLevelIndication;
            result[4] = Convert.ToByte(((this.Reserved1 << 2) & 0xFC) + (this.LengthSizeMinusOne & 0x03));
            result[5] = Convert.ToByte(((this.Reserved2 << 5) & 0xE0) + (this.NumOfSequenceParameterSets & 0x1F));
            Int32 index = 6;
            for(int i= 0;i < this.SPSPackets.Length;++i)
            {
                Byte [] data = this.SPSPackets[i].ToBytes();
                Array.Copy(data, 0, result, index, data.Length);
                index += data.Length;
            }
            result[index] = this.NumOfPictureParameterSets;
            index += 1;
            for (int i = 0; i < this.PPSPackets.Length; ++i)
            {
                Byte[] data = this.PPSPackets[i].ToBytes();
                Array.Copy(data, 0, result, index, data.Length);
                index += data.Length;
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public Boolean GetPictureSize(out Int32 width, out Int32 height)
        {
            width = 0;
            height = 0;
            SequenceParameterSetPacket packet = this.SPSPackets.FirstOrDefault();
            if (packet == null) return false;
            try
            {
                SequenceParameterSet sps = new SequenceParameterSet();        
                using (var ms = new System.IO.MemoryStream(packet.SPSData,1, packet.SPSData.Length -1))
                {
                    using (BitReader reader = new BitReader(ms))
                    {
                        sps.ReadBitFormat(reader);
                        width = (Int32)sps.GetPictureWidth();
                        height = (Int32)sps.GetPictureHeight();
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
