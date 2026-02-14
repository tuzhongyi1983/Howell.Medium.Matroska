using Howell.Medium.Matroska;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace MatroskaTest
{
    public class WriterTest
    {
        [Test]
        public void CreateFile()
        {
            MatroskaFileInfo file = new MatroskaFileInfo()
            {
                CameraIp = "192.168.18.148",
                FileName = "E:\\MKV视频文件\\ebml-v2.mkv",
                FirstSimpleTime = DateTime.Now,
                FirstSimpleTimeStamp = 1700000,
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
                         TrackID = 2,
                         Name = "OSD"
                     },
                     new SubtitleTrack()
                     {
                         TrackID = 3,
                         Name = "GPS"
                     }
                 }
            };
            using (MatroskaWriter writer = new MatroskaWriter(file))
            {
                Int64 length = writer.WriteHead();
                writer.LastFrameTimestamp = file.FirstSimpleTimeStamp + 1600;
                writer.Flush();
                Console.WriteLine(length);
            }
        }
    }
}
