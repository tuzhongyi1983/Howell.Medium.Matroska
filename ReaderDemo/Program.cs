using Howell.Medium.Matroska;
using Howell.Medium.Matroska.Ebmls;
using System;
using System.Collections.Generic;
using System.IO.Pipes;

namespace ReaderDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //注意G.711的音频会影响正常的播放H5的进度拖动
            using var fileStream = System.IO.File.Open("C1_2025_01_14T10_07_22.mkv", System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
            using var videoStream = System.IO.File.Create("video.h264");

            MatroskaFileInfo file = new MatroskaFileInfo()
            {
                CameraIp = "192.168.18.148",
                FileName = "output1.mkv",
                FirstSimpleTime = DateTime.Now,
                FirstSimpleTimeStamp = 0,
                Title = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss.1080p.H.264"),
                Video = new MatroskaVideo()
                {
                    Codec = VideoCodec.H264,
                    FrameRate = 25,
                    PixedHeight = 1080,
                    PixedWidth = 1920,
                    CodecPrivate = new Byte[]
                    {
                        0x01,0x4d,0x00,0x33,0xff,0xe1,0x00,0x19,0x67,0x4d,
                        0x00,0x33,0x8a,0x8a,0x50,0x28,0x02,0xdd,0xff,0x80,
                        0x00,0x80,0x00,0xb6,0x40,0x00,0x00,0xfa,0x00,0x00,
                        0x30,0xd4,0x01,0x01,0x00,0x04,0x68,0xee,0x3c,0x80
                    }
                },
                Subtitles = new SubtitleTrack[]
                 {
                     new SubtitleTrack() {
                         TrackID = 3,
                         Name = "OSD"
                     },
                     new SubtitleTrack()
                     {
                         TrackID = 4,
                         Name = "GPS"
                     }
                 }
            };

            MatroskaWriter writer = new MatroskaWriter(file);
            writer.WriteHead();
            writer.Flush();
            List<FileGpsItem> items = new List<FileGpsItem>();
            Int32 no = 0;
            using (var reader = new MatroskaReader(new Howell.Medium.Matroska.Ebmls.EbmlStream(fileStream)))
            {
                EbmlElement element = null;
                DateTime? utcTime = null;
                UInt64? timestamp = 0;//单位毫秒
                while (reader.ReadSingleNext(out element) > 0)
                {
                    var type = DTDBase.GetEbmlType(element.ElementId);
                    if(type.Name == "DateUTC")
                    {
                        utcTime = (element as EbmlDate)?.Value;
                    }
                    else if(type.Name == "Timestamp")
                    {
                        timestamp = (element as EbmlUInteger)?.Value;
                    }
                    else if(type.Name == "Block")
                    {
                        var block = (element as Block);
                        if(block.Header.TrackNumber.Value == 4)
                        {
                            //OSD数据
                            Double longitude,latitude;
                            if(MatroskaUtil.GetGpsSimple(block.Value,out longitude, out latitude ) == true)
                            {
                                var ts = TimeSpan.FromMilliseconds((double)(timestamp ?? 0) + (double)block.Header.Timestamp);
                                items.Add(new FileGpsItem()
                                {
                                    Latitude = latitude,
                                    Longitude = longitude,
                                    No = ++no,
                                    OffsetTime = ts,
                                    OSDTime = utcTime?.Add(ts),
                                });
                            }
                            writer.WriteBlockGroup(4, file.FirstSimpleTimeStamp + (ulong)timestamp + (ulong)block.Header.Timestamp, block.Value,1000);
                            writer.Flush();
                        }
                    }
                    else if(type.Name == "SimpleBlock")
                    {
                        var block = (element as SimpleBlock);
                        if (block.Header.TrackNumber.Value == 1)
                        {
                            var seconds = (double)block.Header.Timestamp / 1000;
                            Console.Write($"{seconds},");
                            if(block.Header.HeaderFlags == SimpleBlockHeaderFlags.KeyframeOnly)
                            {
                                writer.ChangeCluster(file.FirstSimpleTimeStamp + (ulong)timestamp);
                                writer.Flush();
                                //关键帧
                                //Console.Write("KFrame,");
                            }
                            //Console.WriteLine($"{block.Value.Length}");
                            videoStream.Write(block.Value, 0, block.Value.Length);
                            writer.WriteSimple(1, file.FirstSimpleTimeStamp + (ulong)timestamp + (ulong)block.Header.Timestamp, block.Value, block.Header.HeaderFlags == SimpleBlockHeaderFlags.KeyframeOnly);
                            writer.Flush();
                        }
                    }
                    //for (int i = 0; i < element.Level; ++i)
                    //{
                    //    Console.Write("  ");
                    //}
                    //Console.WriteLine($"{element.ElementId},{type.Name}");
                }
            }
            writer.Flush();
            foreach (var item in items)
            {
                Console.WriteLine($"{item.OSDTime.Value}, {item.Longitude},{item.Latitude}");
            }
            Console.ReadKey();
        }



        
    }
}
