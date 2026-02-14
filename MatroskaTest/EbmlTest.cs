using Howell.Medium.Matroska;
using Howell.Medium.Matroska.Ebmls;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MatroskaTest
{
    /// <summary>
    /// 
    /// </summary>
    public class EbmlTest
    {
        [Test]
        public void Value0Element()
        {
            var sintElement = new EbmlSInteger(new EbmlId(0xE1), 0);
            Assert.AreEqual(new VInt(1), sintElement.GetElementSize());
            var uintElement = new EbmlUInteger(new EbmlId(0xE1), 0); 
            Assert.AreEqual(new VInt(1), uintElement.GetElementSize());

        }
        [Test]
        public void EbmlHeaderTest()
        {
            EbmlMasterElement ebml = MatroskaUtil.CreateEBML();
            using (var stream = EbmlStream.CreateFileStream("E:\\MKV视频文件\\ebml-v2.mkv"))
            {
                Int32  writeLength = ebml.WriteAll(stream);
                //创建SEGEMENT
                var segment = MatroskaUtil.CreateSegment(stream.Stream.Position);
                segment.Write(stream);
                var seekVoid = MatroskaUtil.CreateFixedVoid(1024, stream.Stream.Position);
                seekVoid.Write(stream);

                Dictionary<EbmlId, Int64> seeks = new Dictionary<EbmlId, Int64>();
                var seekHead = MatroskaUtil.CreateSeekHead(stream.Stream.Position);


                
                DateTime creationTime = DateTime.Now;                
                var segmentInfo = MatroskaUtil.CreateSegmentInfo(stream.Stream.Position, creationTime, $"{creationTime.ToString("yyyy_MM_dd_HH_mm_ss.1080p.WEB-DL.AAC2.0.H.264")}",12345);
                seeks.Add(segmentInfo.ElementId, segmentInfo.StartPosition);
                int segmentInfoSize = segmentInfo.WriteAll(stream);
                Console.WriteLine(segmentInfoSize);
                //添加Seek
                seekHead.Children.Add(MatroskaUtil.CreateSeek(segmentInfo.ElementId, segmentInfo.StartPosition - seekVoid.StartPosition));

                Byte[] videoPrivate = new Byte[]
                {
                    0x01,0x4d,0x00,0x33,0xff,0xe1,0x00,0x19,0x67,0x4d,
                    0x00,0x33,0x8a,0x8a,0x50,0x28,0x02,0xdd,0xff,0x80,
                    0x00,0x80,0x00,0xb6,0x40,0x00,0x00,0xfa,0x00,0x00,
                    0x30,0xd4,0x01,0x01,0x00,0x04,0x68,0xee,0x3c,0x80
                };

                Byte[] audioPrivate = new Byte[] { 0x11, 0x90 };

                var videoTrack = MatroskaUtil.CreateH264TrackEntry(videoPrivate, 25, 1920, 1080);
                var audioTrack = MatroskaUtil.CreateAACTrackEntry(audioPrivate, 16000, 1, 16);
                var osdTrack = MatroskaUtil.CreateSrtTrackEntry("OSD",3);
                var gpsTrack = MatroskaUtil.CreateSrtTrackEntry("GPS",4);

                var tracks = MatroskaUtil.CreateTracks(stream.Stream.Position, videoTrack, audioTrack, osdTrack, gpsTrack);
                seeks.Add(tracks.ElementId, tracks.StartPosition);
                int tracksSize =  tracks.WriteAll(stream);
                Console.WriteLine(tracksSize);
                //添加Seek
                seekHead.Children.Add(MatroskaUtil.CreateSeek(tracks.ElementId, tracks.StartPosition - seekVoid.StartPosition));


                var videoTag = MatroskaUtil.CreateTag(1, TimeSpan.Zero, "192.168.18.148", DateTime.Now);
                var audioTag = MatroskaUtil.CreateTag(2, TimeSpan.Zero, "192.168.18.148", DateTime.Now);
                var tags = MatroskaUtil.CreateTags(stream.Stream.Position, videoTag, audioTag);
                tags.WriteAll(stream);
                //添加Seek
                seekHead.Children.Add(MatroskaUtil.CreateSeek(tags.ElementId, tags.StartPosition - seekVoid.StartPosition));


                var cues = MatroskaUtil.CreateCuesByVoid(stream.Stream.Position);
                cues.WriteAll(stream);

                //添加Seek
                seekHead.Children.Add(MatroskaUtil.CreateSeek(cues.ElementId, cues.StartPosition - seekVoid.StartPosition));
                //添加Seek
                var clusterType = DTDBase.GetEbmlType("Cluster");
                seekHead.Children.Add(MatroskaUtil.CreateSeek(clusterType.Id, stream.Stream.Position - seekVoid.StartPosition));

                seekVoid.RewriteSeekHead(seekHead, stream);

                var cuePoint = MatroskaUtil.CreateCuePoint(0, 1, stream.Stream.Position - seekHead.StartPosition, 3);

                

                var cuesVoid = cues.Children.First();

                cuesVoid.Write(stream);

                segment.RewriteSegmentSize(stream);
                Console.WriteLine(writeLength);
            }
                
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void EbmlTracksTest()
        {
            using (var stream = EbmlStream.CreateFileStream("E:\\MKV视频文件\\ebml-v2.mkv"))
            {
                Byte[] videoPrivate = new Byte[]
                {
                    0x01,0x4d,0x00,0x33,0xff,0xe1,0x00,0x19,0x67,0x4d,
                    0x00,0x33,0x8a,0x8a,0x50,0x28,0x02,0xdd,0xff,0x80,
                    0x00,0x80,0x00,0xb6,0x40,0x00,0x00,0xfa,0x00,0x00,
                    0x30,0xd4,0x01,0x01,0x00,0x04,0x68,0xee,0x3c,0x80
                };

                Byte[] audioPrivate = new Byte[] { 0x11, 0x90 };

                var videoTrack = MatroskaUtil.CreateH264TrackEntry(videoPrivate, 25, 1920, 1080);
                var audioTrack = MatroskaUtil.CreateAACTrackEntry(audioPrivate, 16000, 1, 16);
                var osdTrack = MatroskaUtil.CreateSrtTrackEntry("OSD", 3);
                var gpsTrack = MatroskaUtil.CreateSrtTrackEntry("GPS",4);

                var tracks = MatroskaUtil.CreateTracks(stream.Stream.Position, videoTrack, audioTrack, osdTrack, gpsTrack);
                Int32 tracksSize = tracks.Write(stream);
                Int32 videoSize = videoTrack.WriteAll(stream);
                Int32 audioSize = audioTrack.WriteAll(stream);
                Int32 osdSize = osdTrack.WriteAll(stream);
                Int32 gpsSize = gpsTrack.WriteAll(stream);
                Assert.AreEqual(tracksSize, 6);
                Assert.AreEqual(videoSize, Convert.ToUInt32(videoTrack.GetElementSize().Value + (ulong)videoTrack.GetElementSize().Length + 1));
                Assert.AreEqual(audioSize, Convert.ToUInt32(audioTrack.GetElementSize().Value + (ulong)audioTrack.GetElementSize().Length + 1));
                Assert.AreEqual(osdSize, Convert.ToUInt32(osdTrack.GetElementSize().Value + (ulong)osdTrack.GetElementSize().Length + 1));
                Assert.AreEqual(gpsSize, Convert.ToUInt32(gpsTrack.GetElementSize().Value + (ulong)gpsTrack.GetElementSize().Length + 1));

                //int tracksSize = tracks.Write(stream);
                //Console.WriteLine(tracksSize);
            }

        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void EbmlTagsTest()
        {
            using (var stream = EbmlStream.CreateFileStream("E:\\MKV视频文件\\ebml-v2.mkv"))
            {
                var videoTag = MatroskaUtil.CreateTag(1, TimeSpan.Zero, "192.168.18.148", DateTime.Now,1,"HW-10024");
                var audioTag = MatroskaUtil.CreateTag(2, TimeSpan.Zero, "192.168.18.148", DateTime.Now, 1, "HW-10024");
                var tags = MatroskaUtil.CreateTags(0, videoTag, audioTag);
                tags.WriteAll(stream);
            }
        }

    }
}
