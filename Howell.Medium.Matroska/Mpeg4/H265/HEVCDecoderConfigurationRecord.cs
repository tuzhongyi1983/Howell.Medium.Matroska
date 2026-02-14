using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// 
    /// </summary>
    public class HEVCDecoderConfigurationRecord : IBitSerializable
    {
        /// <summary>
        /// 版本
        /// </summary>
        public Byte ConfigurationVersion { get; set; } = 1;

        /// <summary>
        /// 2 bits,
        /// </summary>
        public Int32 GeneralProfileSpace { get; set; } = 0;
        /// <summary>
        /// 1 bit
        /// </summary>
        public Int32 GeneralTierFlag { get; set; } = 0;
        /// <summary>
        /// 5 bits
        /// </summary>
        public Int32 GeneralProfileIdc { get; set; } = 1;
        /// <summary>
        /// 32 bits
        /// </summary>
        public UInt32 GeneralProfileCompatibilityFlags { get; set; } = 0;
        /// <summary>
        /// 48 bits
        /// </summary>
        public Int64 GeneralConstraintIndicatorFlags { get; set; } = 0;
        /// <summary>
        /// 8 bits
        /// </summary>
        public Byte GeneralLevelIdc { get; set; } = 0;
        /// <summary>
        /// 4 bits(1111)
        /// </summary>
        public Int32 Reserved1 { get; set; } = 0x0F;
        /// <summary>
        /// 12 bits
        /// </summary>
        public Int32 MinSpatialSegmentationIdc { get; set; } = 0;
        /// <summary>
        /// 6 bits(111111)
        /// </summary>
        public Int32 Reserved2 { get; set; } = 0x3F;
        /// <summary>
        /// 2 bits
        /// </summary>
        public Int32 ParallelismType { get; set; } = 0x00;
        /// <summary>
        /// 6 bits(111111)
        /// </summary>
        public Int32 Reserved3 { get; set; } = 0x3F;
        /// <summary>
        /// 2 bits
        /// </summary>
        public Int32 ChromaFormat { get; set; } = 0x01;
        /// <summary>
        /// 5 bits(11111)
        /// </summary>
        public Int32 Reserved4 { get; set; } = 0x1F;
        /// <summary>
        /// 3 bits
        /// </summary>
        public Int32 BitDepthLumaMinus8 { get; set; } = 0;
        /// <summary>
        /// 5 bits(11111)
        /// </summary>
        public Int32 Reserved5 { get; set; } = 0x1F;
        /// <summary>
        /// 3 bits
        /// </summary>
        public Int32 BitDepthChromaMinus8 { get; set; } = 0;
        /// <summary>
        /// 16 bits
        /// </summary>
        public Int16 AvgFrameRate { get; set; } = 0;
        /// <summary>
        /// 2 bits
        /// </summary>
        public Int32 ConstantFrameRate { get; set; } = 0;
        /// <summary>
        /// 3 bits
        /// </summary>
        public Int32 NumTemporalLayers { get; set; } = 0;
        /// <summary>
        /// 1 bit
        /// </summary>
        public Int32 TemporalIdNested { get; set; } = 0;
        /// <summary>
        /// 2 bits
        /// </summary>
        public Int32 LengthSizeMinusOne { get; set; } = 3;
        /// <summary>
        /// NALU数据包数组数量
        /// </summary>
        public Byte NumOfArrays { get; set; }
        /// <summary>
        /// NALU数据包数组
        /// </summary>
        public List<HEVCDecoderNaluPacket> HEVCDecoderNaluPackets { get; set; } = new List<HEVCDecoderNaluPacket>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.ConfigurationVersion = reader.ReadByte();
            this.GeneralProfileSpace = reader.ReadBits(2);
            this.GeneralTierFlag = reader.ReadBit();
            this.GeneralProfileIdc = reader.ReadBits(5);
            this.GeneralProfileCompatibilityFlags = reader.ReadUInt32();
            this.GeneralConstraintIndicatorFlags = reader.ReadBits64(48);
            this.GeneralLevelIdc = reader.ReadByte();
            this.Reserved1 = reader.ReadBits(4);
            this.MinSpatialSegmentationIdc = reader.ReadBits(12);
            this.Reserved2 = reader.ReadBits(6);
            this.ParallelismType = reader.ReadBits(2);
            this.Reserved3 = reader.ReadBits(6);
            this.ChromaFormat = reader.ReadBits(2);
            this.Reserved4 = reader.ReadBits(5);
            this.BitDepthLumaMinus8 = reader.ReadBits(3);
            this.Reserved5 = reader.ReadBits(5);
            this.BitDepthChromaMinus8 = reader.ReadBits(3);
            this.AvgFrameRate = reader.ReadInt16();
            this.ConstantFrameRate = reader.ReadBits(2);
            this.NumTemporalLayers = reader.ReadBits(3);
            this.TemporalIdNested = reader.ReadBit();
            this.LengthSizeMinusOne = reader.ReadBits(2);
            this.NumOfArrays = reader.ReadByte();
            this.HEVCDecoderNaluPackets = new List<HEVCDecoderNaluPacket>();
            for (int i = 0; i < this.NumOfArrays; ++i)
            {
                var packet  = new HEVCDecoderNaluPacket();
                packet.ReadBitFormat(reader);
                this.HEVCDecoderNaluPackets.Add(packet);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.Write(this.ConfigurationVersion);
            writer.WriteBits(this.GeneralProfileSpace, 2);
            writer.WriteBit(this.GeneralTierFlag);
            writer.WriteBits(this.GeneralProfileIdc, 5);
            writer.Write(this.GeneralProfileCompatibilityFlags);
            writer.WriteBits(this.GeneralConstraintIndicatorFlags, 48);
            writer.Write(this.GeneralLevelIdc);
            writer.WriteBits(this.Reserved1, 4);
            writer.WriteBits(this.MinSpatialSegmentationIdc, 12);
            writer.WriteBits(this.Reserved2, 6);
            writer.WriteBits(this.ParallelismType, 2);
            writer.WriteBits(this.Reserved3, 6);
            writer.WriteBits(this.ChromaFormat, 2);
            writer.WriteBits(this.Reserved4, 5);
            writer.WriteBits(this.BitDepthLumaMinus8, 3);
            writer.WriteBits(this.Reserved5, 5);
            writer.WriteBits(this.BitDepthChromaMinus8, 3);
            writer.Write(this.AvgFrameRate);
            writer.WriteBits(this.ConstantFrameRate, 2);
            writer.WriteBits(this.NumTemporalLayers, 3);
            writer.WriteBit(this.TemporalIdNested);
            writer.WriteBits(this.LengthSizeMinusOne, 2);
            this.NumOfArrays = (Byte)(this.HEVCDecoderNaluPackets?.Count ?? 0);
            writer.Write(this.NumOfArrays);
            if (this.HEVCDecoderNaluPackets != null)
            {
                for (int i = 0; i < this.HEVCDecoderNaluPackets.Count; ++i)
                {
                    this.HEVCDecoderNaluPackets[i].WriteBitFormat(writer);
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            Int32 result = 23;
            if (this.HEVCDecoderNaluPackets != null)
            {
                for (int i = 0; i < this.HEVCDecoderNaluPackets.Count; ++i)
                {
                    result += this.HEVCDecoderNaluPackets[i].GetLength();
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            Byte[] result = new Byte[GetLength()];
            result[0] = this.ConfigurationVersion;
            result[1] += Convert.ToByte((this.GeneralProfileSpace << 6) & 0xC0);
            result[1] += Convert.ToByte((this.GeneralTierFlag << 5) & 0x20);
            result[1] += Convert.ToByte((this.GeneralProfileIdc) & 0x1F);
            result[2] = Convert.ToByte((this.GeneralProfileCompatibilityFlags >> 24) & 0xFF);
            result[3] = Convert.ToByte((this.GeneralProfileCompatibilityFlags >> 16) & 0xFF);
            result[4] = Convert.ToByte((this.GeneralProfileCompatibilityFlags >> 8) & 0xFF);
            result[5] = Convert.ToByte((this.GeneralProfileCompatibilityFlags >> 0) & 0xFF);
            result[6] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 40) & 0xFF);
            result[7] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 32) & 0xFF);
            result[8] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 24) & 0xFF);
            result[9] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 16) & 0xFF);
            result[10] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 8) & 0xFF);
            result[11] = Convert.ToByte((this.GeneralConstraintIndicatorFlags >> 0) & 0xFF);
            result[12] = this.GeneralLevelIdc;
            result[13] += Convert.ToByte((this.Reserved1 << 4) & 0xF0);
            result[13] += Convert.ToByte((this.MinSpatialSegmentationIdc >> 8) & 0x0F);
            result[14] = Convert.ToByte((this.MinSpatialSegmentationIdc >> 0) & 0xFF);
            result[15] += Convert.ToByte((this.Reserved2 << 2) & 0xFC);
            result[15] += Convert.ToByte((this.ParallelismType << 0) & 0x03);
            result[16] += Convert.ToByte((this.Reserved3 << 2) & 0xFC);
            result[16] += Convert.ToByte((this.ChromaFormat << 0) & 0x03);
            result[17] += Convert.ToByte((this.Reserved4 << 3) & 0xF8);
            result[17] += Convert.ToByte((this.BitDepthLumaMinus8 << 0) & 0x07);
            result[18] += Convert.ToByte((this.Reserved5 << 3) & 0xF8);
            result[18] += Convert.ToByte((this.BitDepthChromaMinus8 << 0) & 0x07);
            result[19] = Convert.ToByte((this.AvgFrameRate >> 8) & 0xFF);
            result[20] = Convert.ToByte((this.AvgFrameRate >> 0) & 0xFF);
            result[21] += Convert.ToByte((this.ConstantFrameRate << 6) & 0xC0);
            result[21] += Convert.ToByte((this.NumTemporalLayers << 3) & 0x38);
            result[21] += Convert.ToByte((this.TemporalIdNested << 2) & 0x04);
            result[21] += Convert.ToByte((this.LengthSizeMinusOne << 0) & 0x03);
            this.NumOfArrays = (Byte)(this.HEVCDecoderNaluPackets?.Count ?? 0);
            result[22] = this.NumOfArrays;

            Int32 index = 23;
            if (this.HEVCDecoderNaluPackets != null)
            {
                for (int i = 0; i < this.HEVCDecoderNaluPackets.Count; ++i)
                {
                    Byte[] data = this.HEVCDecoderNaluPackets[i].ToBytes();
                    Array.Copy(data, 0, result, index, data.Length);
                    index += data.Length;
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Boolean HasVPSPacket()
        {
            if (this.HEVCDecoderNaluPackets == null) return false;
            return (this.HEVCDecoderNaluPackets.Where(x => x.NaluType == H265NaluType.NAL_VPS).Count() > 0);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Boolean HasSPSPacket()
        {
            if (this.HEVCDecoderNaluPackets == null) return false;
            return (this.HEVCDecoderNaluPackets.Where(x => x.NaluType == H265NaluType.NAL_SPS).Count() > 0);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Boolean HasPPSPacket()
        {
            if (this.HEVCDecoderNaluPackets == null) return false;
            return (this.HEVCDecoderNaluPackets.Where(x => x.NaluType == H265NaluType.NAL_PPS).Count() > 0);
        }

    }

    /// <summary>
    /// Nalu解码数据包
    /// </summary>
    public class HEVCDecoderNaluPacket : IBitSerializable
    {
        /// <summary>
        /// 1 bit
        /// </summary>
        public Int32 ArrayCompleteness { get; set; } = 0;
        /// <summary>
        /// 1 bit
        /// </summary>
        public Int32 Reserved { get; set; } = 0;
        /// <summary>
        /// 6 bits
        /// </summary>
        public H265NaluType NaluType { get; set; }
        /// <summary>
        /// 16 bits, Nalu数据包数量
        /// </summary>
        public Int16 NumNalus { get; set; }
        /// <summary>
        /// Nalu数据包数组
        /// </summary>
        public HEVCNaluPacket[] HEVCNaluPackets { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.ArrayCompleteness = reader.ReadBit();
            this.Reserved = reader.ReadBit();
            this.NaluType = (H265NaluType)reader.ReadBits(6);
            this.NumNalus = reader.ReadInt16();
            this.HEVCNaluPackets = new HEVCNaluPacket[this.NumNalus];
            for (int i = 0; i < this.NumNalus; ++i)
            {
                this.HEVCNaluPackets[i] = new HEVCNaluPacket();
                this.HEVCNaluPackets[i].ReadBitFormat(reader);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            writer.WriteBit(this.ArrayCompleteness);
            writer.WriteBit(this.Reserved);
            writer.WriteBits((Int32)this.NaluType, 6);
            this.NumNalus = (Int16)this.HEVCNaluPackets.Length;
            writer.Write(this.NumNalus);
            for (int i = 0; i < this.HEVCNaluPackets.Length; ++i)
            {
                this.HEVCNaluPackets[i].WriteBitFormat(writer);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            Int32 result = 3;
            for (int i = 0; i < this.HEVCNaluPackets.Length; ++i)
            {
                result += this.HEVCNaluPackets[i].GetLength();
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            Byte[] result = new Byte[GetLength()];
            result[0] = Convert.ToByte((this.ArrayCompleteness << 7) & 0x80);
            result[0] += Convert.ToByte((this.Reserved << 6) & 0x40);
            result[0] += Convert.ToByte((Int32)this.NaluType & 0x3F);
            result[1] = Convert.ToByte((this.NumNalus >> 8) & 0xFF);
            result[2] = Convert.ToByte((this.NumNalus >> 0) & 0xFF);
            Int32 index = 3;
            for (int i = 0; i < this.HEVCNaluPackets.Length; ++i)
            {
                Byte[] data = this.HEVCNaluPackets[i].ToBytes();
                Array.Copy(data, 0, result, index, data.Length);
                index += data.Length;
            }
            return result;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class HEVCNaluPacket : IBitSerializable
    {

        /// <summary>
        /// Nalu字节长度
        /// </summary>
        public Int16 NaluLength { get; set; }
        /// <summary>
        /// Nalu数据
        /// </summary>
        public Byte[] NaluData { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public void ReadBitFormat(BitReader reader)
        {
            this.NaluLength = reader.ReadInt16();
            this.NaluData = reader.ReadBytes(this.NaluLength);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteBitFormat(BitWriter writer)
        {
            this.NaluLength = (Int16)this.NaluData.Length;
            writer.Write(this.NaluLength);
            writer.Write(this.NaluData);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Int32 GetLength()
        {
            return this.NaluData.Length + 2;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Byte[] ToBytes()
        {
            Byte[] result = new Byte[GetLength()];
            result[0] = Convert.ToByte((this.NaluLength >> 8) & 0xFF);
            result[1] = Convert.ToByte((this.NaluLength >> 0) & 0xFF);
            Array.Copy(this.NaluData, 0, result, 2, this.NaluData.Length);
            return result;
        }
    }
}
