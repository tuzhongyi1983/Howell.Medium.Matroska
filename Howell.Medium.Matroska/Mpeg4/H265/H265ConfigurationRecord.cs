using System;
using System.Collections.Generic;
using System.IO;
using Howell.DotNet.Extensions.IO;

namespace Howell.NetSdk.Medium.Mpeg4.H265
{
    /// <summary>
    /// H265配置记录解析器
    /// </summary>
    public class H265ConfigurationRecord
    {
        /// <summary>
        /// 从H265关键帧数据中创建HEVCDecoderConfigurationRecord
        /// </summary>
        /// <param name="keyFrameData">H265关键帧数据</param>
        /// <returns>HEVCDecoderConfigurationRecord对象</returns>
        public static HEVCDecoderConfigurationRecord CreateFromKeyFrame(byte[] keyFrameData)
        {
            if (keyFrameData == null || keyFrameData.Length == 0)
                throw new ArgumentNullException(nameof(keyFrameData));

            var configRecord = new HEVCDecoderConfigurationRecord();
            var naluPackets = new List<HEVCDecoderNaluPacket>();
            
            using (var stream = new MemoryStream(keyFrameData))
            using (var reader = new BitReader(stream))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length - 8)
                {
                    // 读取NALU起始码
                    if (reader.ReadByte() == 0x00 && reader.ReadByte() == 0x00)
                    {
                        if (reader.ReadByte() == 0x01)
                        {
                            // 读取NALU类型
                            byte naluHeader = reader.ReadByte();
                            int naluType = (naluHeader >> 1) & 0x3F; // 取6位NALU类型

                            // 读取NALU数据
                            var naluData = new List<byte>();
                            while (reader.BaseStream.Position < reader.BaseStream.Length)
                            {
                                byte b = reader.ReadByte();
                                if (b == 0x00 && reader.BaseStream.Position < reader.BaseStream.Length - 2)
                                {
                                    byte next1 = reader.ReadByte();
                                    byte next2 = reader.ReadByte();
                                    if (next1 == 0x00 && next2 == 0x01)
                                    {
                                        reader.BaseStream.Position -= 3;
                                        break;
                                    }
                                    naluData.Add(b);
                                    naluData.Add(next1);
                                    naluData.Add(next2);
                                }
                                else
                                {
                                    naluData.Add(b);
                                }
                            }

                            // 创建NALU包
                            var naluPacket = new HEVCNaluPacket
                            {
                                NaluLength = (short)naluData.Count,
                                NaluData = naluData.ToArray()
                            };

                            // 根据NALU类型添加到对应的包中
                            var decoderPacket = new HEVCDecoderNaluPacket
                            {
                                ArrayCompleteness = 1,
                                Reserved = 0,
                                NaluType = (H265NaluType)naluType,
                                NumNalus = 1,
                                HEVCNaluPackets = new[] { naluPacket }
                            };

                            naluPackets.Add(decoderPacket);
                        }
                    }
                }
            }

            // 设置配置记录
            configRecord.HEVCDecoderNaluPackets = naluPackets;
            configRecord.NumOfArrays = (byte)naluPackets.Count;

            // 从SPS中提取其他配置信息
            var spsPacket = naluPackets.Find(p => p.NaluType == H265NaluType.NAL_SPS);
            if (spsPacket != null && spsPacket.HEVCNaluPackets.Length > 0)
            {
                var spsData = spsPacket.HEVCNaluPackets[0].NaluData;
                using (var stream = new MemoryStream(spsData))
                using (var reader = new BitReader(stream))
                {
                    // 跳过NALU头部
                    reader.ReadByte();
                    
                    // 读取SPS中的配置信息
                    configRecord.GeneralProfileSpace = reader.ReadBits(2);
                    configRecord.GeneralTierFlag = reader.ReadBit();
                    configRecord.GeneralProfileIdc = reader.ReadBits(5);
                    configRecord.GeneralProfileCompatibilityFlags = reader.ReadUInt32();
                    configRecord.GeneralConstraintIndicatorFlags = reader.ReadBits64(48);
                    configRecord.GeneralLevelIdc = reader.ReadByte();
                }
            }

            return configRecord;
        }
    }
} 