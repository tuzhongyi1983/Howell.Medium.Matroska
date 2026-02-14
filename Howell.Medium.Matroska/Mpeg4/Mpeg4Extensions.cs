using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// MPEG4功能扩展函数
    /// </summary>
    public static class Mpeg4Extensions
    {
        /// <summary>
        /// 获取AVCDecoder配置
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static AVCDecoderConfigurationRecord GetAVCDecoderConfiguration(this Byte[] buffer)
        {
            Boolean _getSPSAndPPS = false;
            AVCDecoderConfigurationRecord _avcDecoderConfig = new AVCDecoderConfigurationRecord();
            using (var stream = new System.IO.MemoryStream(buffer))
            {
                using (BitReader reader = new BitReader(stream))
                {
                    while (reader.BaseStream.Position < (reader.BaseStream.Length - 8))
                    {
                        //Console.WriteLine("Position:{0} Length{1}", reader.BaseStream.Position, reader.BaseStream.Length);
                        NaluPacketEx packet = new NaluPacketEx();
                        packet.ReadBitFormat(reader);
                        if ((packet.Header.Type == NaluType.SPS)
                                                           && _avcDecoderConfig?.SPSPackets == null)
                        {
                            if (_avcDecoderConfig == null)
                                _avcDecoderConfig = new AVCDecoderConfigurationRecord();
                            _avcDecoderConfig.AVCProfileIndication = packet.DataPointer[0];
                            _avcDecoderConfig.ProfileCompatibility = packet.DataPointer[1];
                            _avcDecoderConfig.AVCLevelIndication = packet.DataPointer[2];
                            _avcDecoderConfig.NumOfSequenceParameterSets = 1;
                            _avcDecoderConfig.SPSPackets = new SequenceParameterSetPacket[1];
                            _avcDecoderConfig.SPSPackets[0] = new SequenceParameterSetPacket()
                            {
                                SequenceParameterSetLength = Convert.ToInt16(packet.DataPointer.Length + 1)
                            };
                            _avcDecoderConfig.SPSPackets[0].SPSData = new byte[packet.DataPointer.Length + 1];
                            _avcDecoderConfig.SPSPackets[0].SPSData[0] = packet.Header.ToByte();
                            Array.Copy(packet.DataPointer, 0, _avcDecoderConfig.SPSPackets[0].SPSData, 1, packet.DataPointer.Length);
                            if (_avcDecoderConfig.SPSPackets != null && _avcDecoderConfig.PPSPackets != null)
                                _getSPSAndPPS = true;
                        }
                        else if ((packet.Header.Type == NaluType.PPS)
                            && _avcDecoderConfig?.PPSPackets == null)
                        {
                            if (_avcDecoderConfig == null)
                                _avcDecoderConfig = new AVCDecoderConfigurationRecord();
                            _avcDecoderConfig.NumOfPictureParameterSets = 1;
                            _avcDecoderConfig.PPSPackets = new PictureParameterSetPacket[1];
                            _avcDecoderConfig.PPSPackets[0] = new PictureParameterSetPacket()
                            {
                                PictureParameterSetLength = Convert.ToInt16(packet.DataPointer.Length + 1)
                            };
                            _avcDecoderConfig.PPSPackets[0].PPSData = new byte[packet.DataPointer.Length + 1];
                            _avcDecoderConfig.PPSPackets[0].PPSData[0] = packet.Header.ToByte();
                            Array.Copy(packet.DataPointer, 0, _avcDecoderConfig.PPSPackets[0].PPSData, 1, packet.DataPointer.Length);
                            if (_avcDecoderConfig.SPSPackets != null && _avcDecoderConfig.PPSPackets != null)
                                _getSPSAndPPS = true;
                        }
                    }
                }
            }
            if (_getSPSAndPPS == true) return _avcDecoderConfig;
            throw new FormatException("Load SPS or PPS failed.");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static HEVCDecoderConfigurationRecord GetHEVCDecoderConfiguration(this Byte[] buffer)
        {
            Boolean _getSPSAndPPS = false;
            HEVCDecoderConfigurationRecord _hevcDecoderConfig = new HEVCDecoderConfigurationRecord();
            using (var stream = new MemoryStream(buffer))
            {
                using (BitReader reader = new BitReader(stream))
                {
                    while (reader.BaseStream.Position < (reader.BaseStream.Length - 8))
                    {
                        //Console.WriteLine("Position:{0} Length{1}", reader.BaseStream.Position, reader.BaseStream.Length);
                        H265NaluPacketEx packet = new H265NaluPacketEx();
                        packet.ReadBitFormat(reader);
                        if ((packet.Header.Type == H265NaluType.NAL_SPS)
                            && ( _hevcDecoderConfig.HEVCDecoderNaluPackets == null || _hevcDecoderConfig.HasSPSPacket() == false))
                        {
                            HEVCDecoderNaluPacket hevcPacket = new HEVCDecoderNaluPacket();
                            hevcPacket.NaluType = H265NaluType.NAL_SPS;
                            hevcPacket.NumNalus = 1;
                            hevcPacket.HEVCNaluPackets = new HEVCNaluPacket[1];
                            hevcPacket.HEVCNaluPackets[0] = new HEVCNaluPacket();
                            hevcPacket.HEVCNaluPackets[0].NaluData = packet.GetNaluBytes();
                            hevcPacket.HEVCNaluPackets[0].NaluLength = Convert.ToInt16(hevcPacket.HEVCNaluPackets[0].NaluData.Length);
                            _hevcDecoderConfig.HEVCDecoderNaluPackets.Add(hevcPacket);
                            if (_hevcDecoderConfig.HasPPSPacket() != false
                                && _hevcDecoderConfig.HasSPSPacket() != false
                                && _hevcDecoderConfig.HasVPSPacket() != false)
                                _getSPSAndPPS = true;
                        }
                        else if ((packet.Header.Type == H265NaluType.NAL_PPS)
                             && (_hevcDecoderConfig.HEVCDecoderNaluPackets == null || _hevcDecoderConfig.HasPPSPacket() == false))
                        {

                            HEVCDecoderNaluPacket hevcPacket = new HEVCDecoderNaluPacket();
                            hevcPacket.NaluType = H265NaluType.NAL_PPS;
                            hevcPacket.NumNalus = 1;
                            hevcPacket.HEVCNaluPackets = new HEVCNaluPacket[1];
                            hevcPacket.HEVCNaluPackets[0] = new HEVCNaluPacket();
                            hevcPacket.HEVCNaluPackets[0].NaluData = packet.GetNaluBytes();
                            hevcPacket.HEVCNaluPackets[0].NaluLength = Convert.ToInt16(hevcPacket.HEVCNaluPackets[0].NaluData.Length);
                            _hevcDecoderConfig.HEVCDecoderNaluPackets.Add(hevcPacket);
                            if (_hevcDecoderConfig.HasPPSPacket() != false
                                && _hevcDecoderConfig.HasSPSPacket() != false
                                && _hevcDecoderConfig.HasVPSPacket() != false)
                                _getSPSAndPPS = true;
                        }
                        else if ((packet.Header.Type == H265NaluType.NAL_VPS)
                             && (_hevcDecoderConfig.HEVCDecoderNaluPackets == null || _hevcDecoderConfig.HasVPSPacket() == false))
                        {
                            //解析VPS
                            using (MemoryStream ms = new MemoryStream(packet.DataPointer.RemoveNalu000003()))
                            {
                                using (BitReader vpsReader = new BitReader(ms))
                                {
                                    VideoParameterSet vps = new VideoParameterSet();
                                    vps.ReadBitFormat(vpsReader);
                                    _hevcDecoderConfig.GeneralProfileSpace = vps.ProfileTierLevel.general_profile_space;
                                    _hevcDecoderConfig.GeneralTierFlag = vps.ProfileTierLevel.general_tier_flag;
                                    _hevcDecoderConfig.GeneralProfileIdc = vps.ProfileTierLevel.general_profile_idc;
                                    _hevcDecoderConfig.GeneralProfileCompatibilityFlags = 0;
                                    for (int i = 0; i < vps.ProfileTierLevel.general_profile_compatibility_flag.Length; ++i)
                                    {
                                        _hevcDecoderConfig.GeneralProfileCompatibilityFlags += Convert.ToUInt32((vps.ProfileTierLevel.general_profile_compatibility_flag[i] << (31 - i)));
                                    }
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags = 0;
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags += ((Int64)vps.ProfileTierLevel.general_progressive_source_flag << 47);
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags += ((Int64)vps.ProfileTierLevel.general_interlaced_source_flag << 46);
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags += ((Int64)vps.ProfileTierLevel.general_non_packed_constraint_flag << 45);
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags += ((Int64)vps.ProfileTierLevel.general_frame_only_constraint_flag << 44);
                                    _hevcDecoderConfig.GeneralConstraintIndicatorFlags += ((Int64)vps.ProfileTierLevel.general_reserved_zero_44bits << 0);
                                    _hevcDecoderConfig.GeneralLevelIdc = (Byte)vps.ProfileTierLevel.general_level_idc;
                                    _hevcDecoderConfig.TemporalIdNested = vps.vps_temporal_id_nesting_flag;
                                    _hevcDecoderConfig.NumTemporalLayers = vps.vps_max_sub_layers_minus1 + 1;
                                }
                            }

                            HEVCDecoderNaluPacket hevcPacket = new HEVCDecoderNaluPacket();
                            hevcPacket.NaluType = H265NaluType.NAL_VPS;
                            hevcPacket.NumNalus = 1;
                            hevcPacket.HEVCNaluPackets = new HEVCNaluPacket[1];
                            hevcPacket.HEVCNaluPackets[0] = new HEVCNaluPacket();
                            hevcPacket.HEVCNaluPackets[0].NaluData = packet.GetNaluBytes();
                            hevcPacket.HEVCNaluPackets[0].NaluLength = Convert.ToInt16(hevcPacket.HEVCNaluPackets[0].NaluData.Length);
                            _hevcDecoderConfig.HEVCDecoderNaluPackets.Add(hevcPacket);
                            if (_hevcDecoderConfig.HasPPSPacket() != false
                                && _hevcDecoderConfig.HasSPSPacket() != false
                                && _hevcDecoderConfig.HasVPSPacket() != false)
                                _getSPSAndPPS = true;
                        }
                    }
                    if (_getSPSAndPPS == true) return _hevcDecoderConfig;
                    throw new FormatException("Load SPS or PPS or VPS failed.");
                }
            }
        }
    }
}
