using System.Collections.Generic;
using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// DTD基础信息
    /// https://github.com/cellar-wg/matroska-specification/blob/master/ebml_matroska.xml
    /// </summary>
    public static class DTDBase
    {
        /// <summary>
        /// Ebml元素类型列表
        /// </summary>
        public static readonly Dictionary<EbmlId, EbmlType> EbmlTypes = new Dictionary<EbmlId, EbmlType>();
        /// <summary>
        /// 视频编码格式
        /// </summary>
        public static readonly List<CodecID> VideoCodecs = new List<CodecID>();
        /// <summary>
        /// 音频编码格式
        /// </summary>
        public static readonly List<CodecID> AudioCodecs = new List<CodecID>();
        /// <summary>
        /// 字幕编码格式
        /// </summary>
        public static readonly List<CodecID> SubtitleCodecs = new List<CodecID>();
        /// <summary>
        /// 
        /// </summary>
        static DTDBase()
        {
            VideoCodecs.Add(new CodecID("V_MPEG4/ISO/AVC", "AVC/H.264"));
            VideoCodecs.Add(new CodecID("V_MPEGH/ISO/HEVC", "HEVC/H.265"));


            AudioCodecs.Add(new CodecID("A_MPEG/L3", "MPEG Audio 1, 2, 2.5 Layer III"));
            AudioCodecs.Add(new CodecID("A_MPEG/L2", "MPEG Audio 1, 2 Layer II"));
            AudioCodecs.Add(new CodecID("A_MPEG/L1", "MPEG Audio 1, 2 Layer I"));
            AudioCodecs.Add(new CodecID("A_PCM/INT/BIG", "PCM Integer Big Endian"));
            AudioCodecs.Add(new CodecID("A_PCM/INT/LIT", "PCM Integer Little  Endian"));
            AudioCodecs.Add(new CodecID("A_PCM/FLOAT/IEEE", "Floating Point, IEEE compatible"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG2/MAIN", "MPEG2 Main Profile"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG2/LC", "Low Complexity"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG2/LC/SBR", "Low Complexity with Spectral Band Replication"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG2/SSR", "Scalable Sampling Rate"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG4/MAIN", "MPEG4 Main Profile"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG4/LC", "Low Complexity"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG4/LC/SBR", "Low Complexity with Spectral Band Replication"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG4/SSR", "Scalable Sampling Rate"));
            AudioCodecs.Add(new CodecID("A_AAC/MPEG4/LTP", "Long Term Prediction"));
            AudioCodecs.Add(new CodecID("A_VORBIS", "Vorbis"));
            AudioCodecs.Add(new CodecID("A_AAC", "AAC"));

            SubtitleCodecs.Add(new CodecID("S_TEXT/UTF8", "UTF-8 Plain Text"));
            SubtitleCodecs.Add(new CodecID("S_TEXT/SSA", "Subtitles Format"));
            SubtitleCodecs.Add(new CodecID("S_TEXT/ASS", "Advanced Subtitles Format"));
            SubtitleCodecs.Add(new CodecID("S_TEXT/WEBVTT", "Web Video Text Tracks Format (WebVTT)"));
            SubtitleCodecs.Add(new CodecID("S_IMAGE/BMP", "Bitmap"));
            SubtitleCodecs.Add(new CodecID("S_DVBSUB", "Digital Video Broadcasting (DVB) subtitles"));
            SubtitleCodecs.Add(new CodecID("S_VOBSUB", "VobSub subtitles"));
            SubtitleCodecs.Add(new CodecID("S_HDMV/PGS", "HDMV presentation graphics subtitles (PGS)"));
            SubtitleCodecs.Add(new CodecID("S_HDMV/TEXTST", "HDMV text subtitles"));
            SubtitleCodecs.Add(new CodecID("S_KATE", "Karaoke And Text Encapsulation"));
            SubtitleCodecs.Add(new CodecID("S_ARIBSUB", "ARIB STD-B24 subtitles"));

            

            EbmlTypes.Add(new EbmlId(0x1A45DFA3), new EbmlType(new EbmlId(0x1A45DFA3), "EBML", 0, EbmlElementType.MasterElement, "\\EBML", null,true, false, null, null, "Set the EBML characteristics of the data to follow. Each EBML Document has to start with this."));
            EbmlTypes.Add(new EbmlId(0x4286), new EbmlType(new EbmlId(0x4286), "EBMLVersion", 1, EbmlElementType.UnsignedInteger, "\\EBML\\EBMLVersion", new EbmlId(0x1A45DFA3), true, false, "not 0", "1", "The version of EBML specifications used to create the EBML Document. The version of EBML defined in this document is 1, so EBMLVersion SHOULD be 1."));
            EbmlTypes.Add(new EbmlId(0x42F7), new EbmlType(new EbmlId(0x42F7), "EBMLReadVersion", 1, EbmlElementType.UnsignedInteger, "\\EBML\\EBMLReadVersion", new EbmlId(0x1A45DFA3), true, false, "1", "1", "The minimum EBML version an EBML Reader has to support to read this EBML Document. The EBMLReadVersion Element MUST be less than or equal to EBMLVersion."));
            EbmlTypes.Add(new EbmlId(0x42F2), new EbmlType(new EbmlId(0x42F2), "EBMLMaxIDLength", 1, EbmlElementType.UnsignedInteger, "\\EBML\\EBMLMaxIDLength", new EbmlId(0x1A45DFA3), true, false, ">= 4", "4", "The EBMLMaxIDLength Element stores the maximum permitted length in octets of the Element IDs to be found within the EBML Body. An EBMLMaxIDLength Element value of four is RECOMMENDED, though larger values are allowed."));
            EbmlTypes.Add(new EbmlId(0x42F3), new EbmlType(new EbmlId(0x42F3), "EBMLMaxSizeLength", 1, EbmlElementType.UnsignedInteger, "\\EBML\\EBMLMaxSizeLength", new EbmlId(0x1A45DFA3), true, false, "not 0", "8", "The EBMLMaxSizeLength Element stores the maximum permitted length in octets of the expressions of all Element Data Sizes to be found within the EBML Body. The EBMLMaxSizeLength Element documents an upper bound for the length of all Element Data Size expressions within the EBML Body and not an upper bound for the value of all Element Data Size expressions within the EBML Body.EBML Elements that have an Element Data Size expression that is larger in octets than what is expressed by EBMLMaxSizeLength Element are invalid."));
            EbmlTypes.Add(new EbmlId(0x4282), new EbmlType(new EbmlId(0x4282), "DocType", 1, EbmlElementType.AsciiString, "\\EBML\\DocType", new EbmlId(0x1A45DFA3), true, false, null, "matroska", "A string that describes and identifies the content of the EBML Body that follows this EBML Header."));
            EbmlTypes.Add(new EbmlId(0x4287), new EbmlType(new EbmlId(0x4287), "DocTypeVersion", 1, EbmlElementType.UnsignedInteger, "\\EBML\\DocTypeVersion", new EbmlId(0x1A45DFA3), true, false, "not 0", "4", "The version of DocType interpreter used to create the EBML Document."));
            EbmlTypes.Add(new EbmlId(0x4285), new EbmlType(new EbmlId(0x4285), "DocTypeReadVersion", 1, EbmlElementType.UnsignedInteger, "\\EBML\\DocTypeReadVersion", new EbmlId(0x1A45DFA3), true, false, "not 0", "2", "The minimum DocType version an EBML Reader has to support to read this EBML Document. The value of the DocTypeReadVersion Element MUST be less than or equal to the value of the DocTypeVersion Element."));
            EbmlTypes.Add(new EbmlId(0x4281), new EbmlType(new EbmlId(0x4281), "DocTypeExtension", 1, EbmlElementType.MasterElement, "\\EBML\\DocTypeExtension", new EbmlId(0x1A45DFA3), false, false, null,null, "A DocTypeExtension adds extra Elements to the main DocType + DocTypeVersion tuple it's attached to. An EBML Reader MAY know these extra Elements and how to use them. A DocTypeExtension MAY be used to iterate between experimental Elements before they are integrated into a regular DocTypeVersion. Reading one DocTypeExtension version of a DocType+DocTypeVersion tuple doesn't imply one should be able to read upper versions of this DocTypeExtension."));
            EbmlTypes.Add(new EbmlId(0x4283), new EbmlType(new EbmlId(0x4283), "DocTypeExtensionName", 2, EbmlElementType.AsciiString, "\\EBML\\DocTypeExtension\\DocTypeExtensionName", new EbmlId(0x4281), true, false, null, null, "The name of the DocTypeExtension to differentiate it from other DocTypeExtensions of the same DocType + DocTypeVersion tuple.A DocTypeExtensionName value MUST be unique within the EBML Header."));
            EbmlTypes.Add(new EbmlId(0x4284), new EbmlType(new EbmlId(0x4284), "DocTypeExtensionVersion", 2, EbmlElementType.UnsignedInteger, "\\EBML\\DocTypeExtension\\DocTypeExtensionVersion", new EbmlId(0x4281), true, false, "not 0", null, "The version of the DocTypeExtension.Different DocTypeExtensionVersion values of the same DocType + DocTypeVersion + DocTypeExtensionName tuple MAY contain completely different sets of extra Elements.An EBML Reader MAY support multiple versions of the same tuple, only one version of the tuple, or not support the tuple at all."));
            EbmlTypes.Add(new EbmlId(0xBF), new EbmlType(new EbmlId(0xBF), "CRC-32", 0, EbmlElementType.Binary, "\\CRC-32", null, false, false, null, null, "The CRC-32 Element contains a 32 - bit Cyclic Redundancy Check value of all the Element Data of the Parent Element as stored except for the CRC-32 Element itself.When the CRC - 32 Element is present, the CRC - 32 Element MUST be the first ordered EBML Element within its Parent Element for easier reading. All Top - Level Elements of an EBML Document that are Master Elements SHOULD include a CRC - 32 Element as a Child Element.The CRC in use is the IEEE - CRC - 32 algorithm as used in the[ISO3309] standard and in Section 8.1.1.6.2 of[ITU.V42], with initial value of 0xFFFFFFFF.The CRC value MUST be computed on a little - endian bytestream and MUST use little - endian storage.") {  IsGlobal = true});
            EbmlTypes.Add(new EbmlId(0xEC), new EbmlType(new EbmlId(0xEC), "Void", 0, EbmlElementType.Binary, "\\Void", null, false, true, null, null, "Used to void data or to avoid unexpected behaviors when using damaged data. The content is discarded.Also used to reserve space in a subelement for later use.") { IsGlobal = true });

            EbmlTypes.Add(new EbmlId(0x18538067), new EbmlType(new EbmlId(0x18538067), "Segment", 0, EbmlElementType.MasterElement, "\\Segment", null, true, false, null, null, "The Root Element that contains all other Top-Level Elements; see data-layout."));
            
            EbmlTypes.Add(new EbmlId(0x114D9B74), new EbmlType(new EbmlId(0x114D9B74), "SeekHead", 1, EbmlElementType.MasterElement, "\\Segment\\SeekHead", new EbmlId(0x18538067), false, true, null, null, "Contains seeking information of Top-Level Elements; see data-layout."));
            EbmlTypes.Add(new EbmlId(0x4DBB), new EbmlType(new EbmlId(0x4DBB), "Seek", 2, EbmlElementType.MasterElement, "\\Segment\\SeekHead\\Seek", new EbmlId(0x114D9B74), true, true, null, null, "Contains a single seek entry to an EBML Element."));
            EbmlTypes.Add(new EbmlId(0x53AB), new EbmlType(new EbmlId(0x53AB), "SeekID", 3, EbmlElementType.Binary, "\\Segment\\SeekHead\\Seek\\SeekID", new EbmlId(0x4DBB), true, false, null, null, "The binary EBML ID of a Top-Level Element."));
            EbmlTypes.Add(new EbmlId(0x53AC), new EbmlType(new EbmlId(0x53AC), "SeekPosition", 3, EbmlElementType.UnsignedInteger, "\\Segment\\SeekHead\\Seek\\SeekPosition", new EbmlId(0x4DBB), true, false, null, null, "The Segment Position (segment-position) of a Top-Level Element."));

            EbmlTypes.Add(new EbmlId(0x1549A966), new EbmlType(new EbmlId(0x1549A966), "Info", 1, EbmlElementType.MasterElement, "\\Segment\\Info", new EbmlId(0x18538067), true, false, null, null, "Contains general information about the Segment."));
            EbmlTypes.Add(new EbmlId(0x73A4), new EbmlType(new EbmlId(0x73A4), "SegmentUUID", 2, EbmlElementType.Binary, "\\Segment\\Info\\SegmentUUID", new EbmlId(0x1549A966), false, false, null, null, "A randomly generated unique ID to identify the Segment amongst many others(128 bits).It is equivalent to a UUID v4[@!RFC4122] with all bits randomly(or pseudo-randomly) chosen.An actual UUID v4 value, where some bits are not random, **MAY * *also be used. If the Segment is a part of a Linked Segment, then this Element is **REQUIRED * *.The value of the unique ID** MUST**contain at least one bit set to 1."));
            EbmlTypes.Add(new EbmlId(0x7384), new EbmlType(new EbmlId(0x7384), "SegmentFilename", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\SegmentFilename", new EbmlId(0x1549A966), false, false, null, null, "A filename corresponding to this Segment."));
            EbmlTypes.Add(new EbmlId(0x3CB923), new EbmlType(new EbmlId(0x3CB923), "PrevUUID", 2, EbmlElementType.Binary, "\\Segment\\Info\\PrevUUID", new EbmlId(0x1549A966), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x3C83AB), new EbmlType(new EbmlId(0x3C83AB), "PrevFilename", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\PrevFilename", new EbmlId(0x1549A966), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x3EB923), new EbmlType(new EbmlId(0x3EB923), "NextUUID", 2, EbmlElementType.Binary, "\\Segment\\Info\\NextUUID", new EbmlId(0x1549A966), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x3E83BB), new EbmlType(new EbmlId(0x3E83BB), "NextFilename", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\NextFilename", new EbmlId(0x1549A966), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x4444), new EbmlType(new EbmlId(0x4444), "SegmentFamily", 2, EbmlElementType.Binary, "\\Segment\\Info\\SegmentFamily", new EbmlId(0x1549A966), false, true, null, null, ""));
           
            EbmlTypes.Add(new EbmlId(0x6924), new EbmlType(new EbmlId(0x6924), "ChapterTranslate", 2, EbmlElementType.MasterElement, "\\Segment\\Info\\ChapterTranslate", new EbmlId(0x1549A966), false, true, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x69A5), new EbmlType(new EbmlId(0x69A5), "ChapterTranslateID", 3, EbmlElementType.Binary, "\\Segment\\Info\\ChapterTranslate\\ChapterTranslateID", new EbmlId(0x6924),  true, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x69BF), new EbmlType(new EbmlId(0x69BF), "ChapterTranslateCodec", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Info\\ChapterTranslate\\ChapterTranslateCodec", new EbmlId(0x6924), true, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x69FC), new EbmlType(new EbmlId(0x69FC), "ChapterTranslateEditionUID", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Info\\ChapterTranslate\\ChapterTranslateEditionUID", new EbmlId(0x6924),  false, true, null, null, ""));
            
            EbmlTypes.Add(new EbmlId(0x2AD7B1), new EbmlType(new EbmlId(0x2AD7B1), "TimestampScale", 2, EbmlElementType.UnsignedInteger, "\\Segment\\Info\\TimestampScale", new EbmlId(0x1549A966), true, false, "not 0", "1000000", "Base unit for Segment Ticks and Track Ticks, in nanoseconds.A TimestampScale value of 1000000 means scaled timestamps in the Segment are expressed in milliseconds; see timestamps on how to interpret timestamps."));
            EbmlTypes.Add(new EbmlId(0x4489), new EbmlType(new EbmlId(0x4489), "Duration", 2, EbmlElementType.Float, "\\Segment\\Info\\Duration", new EbmlId(0x1549A966), false, false, "> 0.0", null, "Duration of the Segment, expressed in Segment Ticks which is based on TimestampScale; see timestamp-ticks."));
            EbmlTypes.Add(new EbmlId(0x4461), new EbmlType(new EbmlId(0x4461), "DateUTC", 2, EbmlElementType.Date, "\\Segment\\Info\\DateUTC", new EbmlId(0x1549A966), false, false, null, null, "The date and time that the Segment was created by the muxing application or library."));
            EbmlTypes.Add(new EbmlId(0x7BA9), new EbmlType(new EbmlId(0x7BA9), "Title", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\Title", new EbmlId(0x1549A966), false, false, null, null, "General name of the Segment."));
            EbmlTypes.Add(new EbmlId(0x4D80), new EbmlType(new EbmlId(0x4D80), "MuxingApp", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\MuxingApp", new EbmlId(0x1549A966), true, false, null, "libmatroska-0.4.3", "Include the full name of the application or library followed by the version number."));
            EbmlTypes.Add(new EbmlId(0x5741), new EbmlType(new EbmlId(0x5741), "WritingApp", 2, EbmlElementType.UnicodeString, "\\Segment\\Info\\WritingApp", new EbmlId(0x1549A966), true, false, null, "mkvmerge-0.3.3", "Writing application(example: \"mkvmerge-0.3.3\").Include the full name of the application followed by the version number."));

            //Cluster
            EbmlTypes.Add(new EbmlId(0x1F43B675), new EbmlType(new EbmlId(0x1F43B675), "Cluster", 1, EbmlElementType.MasterElement, "\\Segment\\Cluster", new EbmlId(0x18538067),  false, true, null, null, "The Top - Level Element containing the(monolithic) Block structure."));
            EbmlTypes.Add(new EbmlId(0xE7), new EbmlType(new EbmlId(0xE7), "Timestamp", 2, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\Timestamp", new EbmlId(0x1F43B675), true, false, null, null, "Absolute timestamp of the cluster, expressed in Segment Ticks which is based on TimestampScale; see timestamp-ticks.This element** SHOULD**be the first child element of the Cluster it belongs to, or the second if that Cluster contains a CRC-32 element(crc - 32)."));
            EbmlTypes.Add(new EbmlId(0x5854), new EbmlType(new EbmlId(0x5854), "SilentTracks", 2, EbmlElementType.MasterElement, "\\Segment\\Cluster\\SilentTracks", new EbmlId(0x1F43B675), false, false, null, null, "The list of tracks that are not used in that part of the stream.It is useful when using overlay tracks on seeking or to decide what track to use."));
            EbmlTypes.Add(new EbmlId(0x58D7), new EbmlType(new EbmlId(0x58D7), "SilentTrackNumber", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\SilentTracks\\SilentTrackNumber", new EbmlId(0x5854), false, true, null, null, "One of the track number that are not used from now on in the stream. It could change later if not specified as silent in a further Cluster."));
            EbmlTypes.Add(new EbmlId(0xA7), new EbmlType(new EbmlId(0xA7), "Position", 2, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\Position", new EbmlId(0x1F43B675), false, false, null, null, "The Segment Position of the Cluster in the Segment(0 in live streams). It might help to resynchronise offset on damaged streams."));
            EbmlTypes.Add(new EbmlId(0xAB), new EbmlType(new EbmlId(0xAB), "PrevSize", 2, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\PrevSize", new EbmlId(0x1F43B675), false, false, null, null, "Size of the previous Cluster, in octets.Can be useful for backward playing."));
            EbmlTypes.Add(new EbmlId(0xA3), new EbmlType(new EbmlId(0xA3), "SimpleBlock", 2, EbmlElementType.Binary, "\\Segment\\Cluster\\SimpleBlock", new EbmlId(0x1F43B675), false, true, null, null, "Similar to Block, see basics, but without all the extra information, mostly used to reduced overhead when no extra feature is needed; see basics on SimpleBlock Structure."));
            EbmlTypes.Add(new EbmlId(0xA0), new EbmlType(new EbmlId(0xA0), "BlockGroup", 2, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup", new EbmlId(0x1F43B675), false, true, null, null, "Basic container of information containing a single Block and information specific to that Block."));
            EbmlTypes.Add(new EbmlId(0xA1), new EbmlType(new EbmlId(0xA1), "Block", 3, EbmlElementType.Binary, "\\Segment\\Cluster\\BlockGroup\\Block", new EbmlId(0xA0), true, false, null, null, "Block containing the actual data to be rendered and a timestamp relative to the Cluster Timestamp; see basics on Block Structure."));
            EbmlTypes.Add(new EbmlId(0xA2), new EbmlType(new EbmlId(0xA2), "BlockVirtual", 3, EbmlElementType.Binary, "\\Segment\\Cluster\\BlockGroup\\BlockVirtual", new EbmlId(0xA0), false, false, null, null, "A Block with no data.It must be stored in the stream at the place the real Block would be in display order."));
            EbmlTypes.Add(new EbmlId(0x75A1), new EbmlType(new EbmlId(0x75A1), "BlockAdditions", 3, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup\\BlockAdditions", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xA6), new EbmlType(new EbmlId(0xA6), "BlockMore", 4, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup\\BlockAdditions\\BlockMore", new EbmlId(0x75A1), true, true, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xA5), new EbmlType(new EbmlId(0xA5), "BlockAdditional", 5, EbmlElementType.Binary, "\\Segment\\Cluster\\BlockGroup\\BlockAdditions\\BlockMore\\BlockAdditional", new EbmlId(0xA6), true, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xEE), new EbmlType(new EbmlId(0xEE), "BlockAddID", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\BlockAdditions\\BlockMore\\BlockAddID", new EbmlId(0xA6), true, false, "not 0", "1", ""));
            EbmlTypes.Add(new EbmlId(0x9B), new EbmlType(new EbmlId(0x9B), "BlockDuration", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\BlockDuration", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xFA), new EbmlType(new EbmlId(0xFA), "ReferencePriority", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\ReferencePriority", new EbmlId(0xA0), true, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xFB), new EbmlType(new EbmlId(0xFB), "ReferenceBlock", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\ReferenceBlock", new EbmlId(0xA0), false, true, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xFD), new EbmlType(new EbmlId(0xFD), "ReferenceVirtual", 3, EbmlElementType.SignedInteger, "\\Segment\\Cluster\\BlockGroup\\ReferenceVirtual", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xA4), new EbmlType(new EbmlId(0xA4), "CodecState", 3, EbmlElementType.Binary, "\\Segment\\Cluster\\BlockGroup\\CodecState", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x75A2), new EbmlType(new EbmlId(0x75A2), "DiscardPadding", 3, EbmlElementType.SignedInteger, "\\Segment\\Cluster\\BlockGroup\\DiscardPadding", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x8E), new EbmlType(new EbmlId(0x8E), "Slices", 3, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup\\Slices", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xE8), new EbmlType(new EbmlId(0xE8), "TimeSlice", 4, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice", new EbmlId(0x8E), false, true, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCC), new EbmlType(new EbmlId(0xCC), "LaceNumber", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice\\LaceNumber", new EbmlId(0xE8), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCD), new EbmlType(new EbmlId(0xCD), "FrameNumber", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice\\FrameNumber", new EbmlId(0xE8), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCB), new EbmlType(new EbmlId(0xCB), "BlockAdditionID", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice\\BlockAdditionID", new EbmlId(0xE8), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCE), new EbmlType(new EbmlId(0xCE), "Delay", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice\\Delay", new EbmlId(0xE8), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCF), new EbmlType(new EbmlId(0xCF), "SliceDuration", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\Slices\\TimeSlice\\SliceDuration", new EbmlId(0xE8), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xC8), new EbmlType(new EbmlId(0xC8), "ReferenceFrame", 3, EbmlElementType.MasterElement, "\\Segment\\Cluster\\BlockGroup\\ReferenceFrame", new EbmlId(0xA0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xC9), new EbmlType(new EbmlId(0xC9), "ReferenceOffset", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\ReferenceFrame\\ReferenceOffset", new EbmlId(0xC8), true, false,  null, null, ""));
            EbmlTypes.Add(new EbmlId(0xCA), new EbmlType(new EbmlId(0xCA), "ReferenceTimestamp", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cluster\\BlockGroup\\ReferenceFrame\\ReferenceTimestamp", new EbmlId(0xC8), true, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xAF), new EbmlType(new EbmlId(0xAF), "EncryptedBlock", 2, EbmlElementType.Binary, "\\Segment\\Cluster\\EncryptedBlock", new EbmlId(0x1F43B675), false, true, null, null, "Similar to SimpleBlock, see basics, but the data inside the Block are Transformed(encrypt and / or signed)."));

            //Tracks
            EbmlTypes.Add(new EbmlId(0x1654AE6B), new EbmlType(new EbmlId(0x1654AE6B), "Tracks", 1, EbmlElementType.MasterElement, "\\Segment\\Tracks", new EbmlId(0x18538067), false, false, null, null, "A Top - Level Element of information with many tracks described."));
            EbmlTypes.Add(new EbmlId(0xAE), new EbmlType(new EbmlId(0xAE), "TrackEntry", 2, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry", new EbmlId(0x1654AE6B), true, true, null, null, "Describes a track with all Elements."));
            EbmlTypes.Add(new EbmlId(0xD7), new EbmlType(new EbmlId(0xD7), "TrackNumber", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackNumber", new EbmlId(0xAE), true, false, "not 0", null, "The track number as used in the Block Header."));
            EbmlTypes.Add(new EbmlId(0x73C5), new EbmlType(new EbmlId(0x73C5), "TrackUID", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackUID", new EbmlId(0xAE), true, false, "not 0", null, "A unique ID to identify the Track."));
            EbmlTypes.Add(new EbmlId(0x83), new EbmlType(new EbmlId(0x83), "TrackType", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackType", new EbmlId(0xAE), true, false, "not 0", null, "The `TrackType` defines the type of each frame found in the Track. The value **SHOULD * *be stored on 1 octet."));
            EbmlTypes.Add(new EbmlId(0xB9), new EbmlType(new EbmlId(0xB9), "FlagEnabled", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagEnabled", new EbmlId(0xAE), true, false, "0-1", "1", "Set to 1 if the track is usable.It is possible to turn a not usable track into a usable track using chapter codecs or control tracks."));
            EbmlTypes.Add(new EbmlId(0x88), new EbmlType(new EbmlId(0x88), "FlagDefault", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagDefault", new EbmlId(0xAE), true, false, "0-1", "1", "Set if that track(audio, video or subs) is eligible for automatic selection by the player; see default - track - selection for more details."));
            EbmlTypes.Add(new EbmlId(0x55AA), new EbmlType(new EbmlId(0x55AA), "FlagForced", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagForced", new EbmlId(0xAE), true, false, "0-1", "0", "Applies only to subtitles.Set if that track is eligible for automatic selection by the player if it matches the user's language preference, even if the user's preferences would normally not enable subtitles with the selected audio track; this can be used for tracks containing only translations of foreign - language audio or onscreen text.See default - track - selection for more details."));
            EbmlTypes.Add(new EbmlId(0x55AB), new EbmlType(new EbmlId(0x55AB), "FlagHearingImpaired", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagHearingImpaired", new EbmlId(0xAE), false, false, "0-1", null, ""));
            EbmlTypes.Add(new EbmlId(0x55AC), new EbmlType(new EbmlId(0x55AC), "FlagVisualImpaired", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagVisualImpaired", new EbmlId(0xAE), false, false, "0-1", null, ""));
            EbmlTypes.Add(new EbmlId(0x55AD), new EbmlType(new EbmlId(0x55AD), "FlagTextDescriptions", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagTextDescriptions", new EbmlId(0xAE), false, false, "0-1", null, ""));
            EbmlTypes.Add(new EbmlId(0x55AE), new EbmlType(new EbmlId(0x55AE), "FlagOriginal", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagOriginal", new EbmlId(0xAE), false, false, "0-1", null, ""));
            EbmlTypes.Add(new EbmlId(0x55AF), new EbmlType(new EbmlId(0x55AF), "FlagCommentary", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagCommentary", new EbmlId(0xAE), false, false, "0-1", null, ""));
            EbmlTypes.Add(new EbmlId(0x9C), new EbmlType(new EbmlId(0x9C), "FlagLacing", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\FlagLacing", new EbmlId(0xAE), true, false, "0-1", "1", "Set to 1 if the track** MAY**contain blocks using lacing.When set to 0 all blocks **MUST * *have their lacing flags set to No lacing; see block-lacing on Block Lacing."));
            EbmlTypes.Add(new EbmlId(0x6DE7), new EbmlType(new EbmlId(0x6DE7), "MinCache", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\MinCache", new EbmlId(0xAE), false, false, null, "0", ""));
            EbmlTypes.Add(new EbmlId(0x6DF8), new EbmlType(new EbmlId(0x6DF8), "MaxCache", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\MaxCache", new EbmlId(0xAE), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0x23E383), new EbmlType(new EbmlId(0x23E383), "DefaultDuration", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\DefaultDuration", new EbmlId(0xAE), false, false, "not 0", null, "Number of nanoseconds per frame, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks(frame in the Matroska sense-- one Element put into a(Simple)Block)."));
            EbmlTypes.Add(new EbmlId(0x234E7A), new EbmlType(new EbmlId(0x234E7A), "DefaultDecodedFieldDuration", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\DefaultDecodedFieldDuration", new EbmlId(0xAE), false, false, "not 0", null, "The period between two successive fields at the output of the decoding process, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks.see notes for more information."));
            EbmlTypes.Add(new EbmlId(0x23314F), new EbmlType(new EbmlId(0x23314F), "TrackTimestampScale", 3, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\TrackTimestampScale", new EbmlId(0xAE), false, false, "> 0.0", "1.0", "The scale to apply on this track to work at normal speed in relation with other tracks(mostly used to adjust video speed when the audio length differs)"));
            EbmlTypes.Add(new EbmlId(0x537F), new EbmlType(new EbmlId(0x537F), "TrackOffset", 3, EbmlElementType.SignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackOffset", new EbmlId(0xAE), false, false, null, "0", "A value to add to the Block's Timestamp, expressed in Matroska Ticks -- i.e., in nanoseconds; see timestamp-ticks. This can be used to adjust the playback offset of a track."));
            EbmlTypes.Add(new EbmlId(0x55EE), new EbmlType(new EbmlId(0x55EE), "MaxBlockAdditionID", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\MaxBlockAdditionID", new EbmlId(0xAE), true, false, null, "0", "The maximum value of BlockAddID(BlockAddID). A value 0 means there is no BlockAdditions (BlockAdditions) for this track."));
            EbmlTypes.Add(new EbmlId(0x41E4), new EbmlType(new EbmlId(0x41E4), "BlockAdditionMapping", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\BlockAdditionMapping", new EbmlId(0xAE), false, true, null, null, "Contains elements that extend the track format, by adding content either to each frame, with BlockAddID(BlockAddID), or to the track as a whole with BlockAddIDExtraData."));
            EbmlTypes.Add(new EbmlId(0x41F0), new EbmlType(new EbmlId(0x41F0), "BlockAddIDValue", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\BlockAdditionMapping\\BlockAddIDValue", new EbmlId(0x41E4), false, false, ">= 2", null, "If the track format extension needs content beside frames, the value refers to the BlockAddID(BlockAddID), value being described.To keep MaxBlockAdditionID as low as possible, small values * *SHOULD * *be used."));
            EbmlTypes.Add(new EbmlId(0x41A4), new EbmlType(new EbmlId(0x41A4), "BlockAddIDName", 4, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\BlockAdditionMapping\\BlockAddIDName", new EbmlId(0x41E4), false, false, null, null, "A human - friendly name describing the type of BlockAdditional data, as defined by the associated Block Additional Mapping."));
            EbmlTypes.Add(new EbmlId(0x41E7), new EbmlType(new EbmlId(0x41E7), "BlockAddIDType", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\BlockAdditionMapping\\BlockAddIDType", new EbmlId(0x41E4), true, false, null, "0", "Stores the registered identifier of the Block Additional Mapping to define how the BlockAdditional data should be handled.If BlockAddIDType is 0, the BlockAddIDValue and corresponding BlockAddID values * *MUST * *be 1."));
            EbmlTypes.Add(new EbmlId(0x41ED), new EbmlType(new EbmlId(0x41ED), "BlockAddIDExtraData", 4, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\BlockAdditionMapping\\BlockAddIDExtraData", new EbmlId(0x41E4), false, false, null,null, "Extra binary data that the BlockAddIDType can use to interpret the BlockAdditional data.The interpretation of the binary data depends on the BlockAddIDType value and the corresponding Block Additional Mapping."));

            EbmlTypes.Add(new EbmlId(0x536E), new EbmlType(new EbmlId(0x536E), "Name", 3, EbmlElementType.UnicodeString, "\\Segment\\Tracks\\TrackEntry\\Name", new EbmlId(0xAE), false, false, null, null, "A human - readable track name."));
            EbmlTypes.Add(new EbmlId(0x22B59C), new EbmlType(new EbmlId(0x22B59C), "Language", 3, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\Language", new EbmlId(0xAE), true, false, null, "eng", "The language of the track, in the Matroska languages form; see basics on language codes.This Element **MUST * *be ignored if the LanguageBCP47 Element is used in the same TrackEntry."));
            EbmlTypes.Add(new EbmlId(0x22B59D), new EbmlType(new EbmlId(0x22B59D), "LanguageBCP47", 3, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\LanguageBCP47", new EbmlId(0xAE), false, false, null, null, "The language of the track, in the[@!BCP47] form; see basics on language codes.If this Element is used, then any Language Elements used in the same TrackEntry** MUST**be ignored."));
            EbmlTypes.Add(new EbmlId(0x86), new EbmlType(new EbmlId(0x86), "CodecID", 3, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\CodecID", new EbmlId(0xAE), true, false, null, null, "An ID corresponding to the codec, see Matroska codec RFC for more info."));
            EbmlTypes.Add(new EbmlId(0x63A2), new EbmlType(new EbmlId(0x63A2), "CodecPrivate", 3, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\CodecPrivate", new EbmlId(0xAE), false, false, null, null, "Private data only known to the codec."));
            EbmlTypes.Add(new EbmlId(0x258688), new EbmlType(new EbmlId(0x258688), "CodecName", 3, EbmlElementType.UnicodeString, "\\Segment\\Tracks\\TrackEntry\\CodecName", new EbmlId(0xAE), false, false, null, null, "A human - readable string specifying the codec."));

            EbmlTypes.Add(new EbmlId(0x7446), new EbmlType(new EbmlId(0x7446), "AttachmentLink", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\AttachmentLink", new EbmlId(0xAE), false, false, "not 0", null, "The UID of an attachment that is used by this codec.The value **MUST * *match the `FileUID` value of an attachment found in this Segment."));
            EbmlTypes.Add(new EbmlId(0x3A9697), new EbmlType(new EbmlId(0x3A9697), "CodecSettings", 3, EbmlElementType.UnicodeString, "\\Segment\\Tracks\\TrackEntry\\CodecSettings", new EbmlId(0xAE), false, false, null, null, "A string describing the encoding setting used."));
            EbmlTypes.Add(new EbmlId(0x3B4040), new EbmlType(new EbmlId(0x3B4040), "CodecInfoURL", 3, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\CodecInfoURL", new EbmlId(0xAE), false, true, null, null, "A URL to find information about the codec used."));
            EbmlTypes.Add(new EbmlId(0x26B240), new EbmlType(new EbmlId(0x26B240), "CodecDownloadURL", 3, EbmlElementType.AsciiString, "\\Segment\\Tracks\\TrackEntry\\CodecDownloadURL", new EbmlId(0xAE), false, true, null, null, "A URL to download about the codec used."));
            EbmlTypes.Add(new EbmlId(0xAA), new EbmlType(new EbmlId(0xAA), "CodecDecodeAll", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\CodecDecodeAll", new EbmlId(0xAE), true,false,  "0-1", "1", "Set to 1 if the codec can decode potentially damaged data."));
            EbmlTypes.Add(new EbmlId(0x6FAB), new EbmlType(new EbmlId(0x6FAB), "TrackOverlay", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackOverlay", new EbmlId(0xAE), false, true, null, null, "Specify that this track is an overlay track for the Track specified(in the u - integer).That means when this track has a gap on SilentTracks, the overlay track should be used instead.The order of multiple TrackOverlay matters, the first one is the one that should be used.If not found it should be the second, etc."));
            EbmlTypes.Add(new EbmlId(0x56AA), new EbmlType(new EbmlId(0x56AA), "CodecDelay", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\CodecDelay", new EbmlId(0xAE), true, false,  null, "0", "CodecDelay is The codec - built -in delay, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks.It represents the amount of codec samples that will be discarded by the decoder during playback.This timestamp value** MUST**be subtracted from each frame timestamp in order to get the timestamp that will be actually played. The value **SHOULD * *be small so the muxing of tracks with the same actual timestamp are in the same Cluster."));
            EbmlTypes.Add(new EbmlId(0x56BB), new EbmlType(new EbmlId(0x56BB), "SeekPreRoll", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\SeekPreRoll", new EbmlId(0xAE), true, false, null, "0", "After a discontinuity, SeekPreRoll is the duration of the data the decoder** MUST**decode before the decoded data is valid, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks."));
            EbmlTypes.Add(new EbmlId(0x6624), new EbmlType(new EbmlId(0x6624), "TrackTranslate", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackTranslate", new EbmlId(0xAE),  false,true, null, null, "The mapping between this `TrackEntry` and a track value in the given Chapter Codec. Chapter Codec may need to address content in specific track, but they may not know of the way to identify tracks in Matroska.This element and its child elements add a way to map the internal tracks known to the Chapter Codec to the track IDs in Matroska.This allows remuxing a file with Chapter Codec without changing the content of the codec data, just the track mapping."));
            EbmlTypes.Add(new EbmlId(0x66A5), new EbmlType(new EbmlId(0x66A5), "TrackTranslateTrackID", 4, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\TrackTranslate\\TrackTranslateTrackID", new EbmlId(0x6624), true, false, null, null, "The binary value used to represent this `TrackEntry` in the chapter codec data. The format depends on the `ChapProcessCodecID` used; see ChapProcessCodecID."));
            EbmlTypes.Add(new EbmlId(0x66BF), new EbmlType(new EbmlId(0x66BF), "TrackTranslateCodec", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackTranslate\\TrackTranslateCodec", new EbmlId(0x6624), true, false, null, null, "This `TrackTranslate` applies to this chapter codec of the given chapter edition(s); see ChapProcessCodecID.0 - Matroska Script,\r\n1 - DVD-menu"));
            EbmlTypes.Add(new EbmlId(0x66FC), new EbmlType(new EbmlId(0x66FC), "TrackTranslateEditionUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackTranslate\\TrackTranslateEditionUID", new EbmlId(0x6624), false, true, null, null, "Specify a chapter edition UID on which this `TrackTranslate` applies.When no `TrackTranslateEditionUID` is specified in the `TrackTranslate`, the `TrackTranslate` applies to all chapter editions found in the Segment using the given `TrackTranslateCodec`."));

            //Video
            EbmlTypes.Add(new EbmlId(0xE0), new EbmlType(new EbmlId(0xE0), "Video", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\Video", new EbmlId(0xAE), false, false, null, null, "Video settings"));
            EbmlTypes.Add(new EbmlId(0x9A), new EbmlType(new EbmlId(0x9A), "FlagInterlaced", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\FlagInterlaced", new EbmlId(0xE0), true, false, null, "0", "Specify whether the video frames in this track are interlaced.0 - undetermined,\r\n1 - interlaced,\r\n2 - progressive"));
            EbmlTypes.Add(new EbmlId(0x9D), new EbmlType(new EbmlId(0x9D), "FieldOrder", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\FieldOrder", new EbmlId(0xE0), true, false, null, "2", "Specify the field ordering of video frames in this track.If FlagInterlaced is not set to 1, this Element** MUST**be ignored."));
            EbmlTypes.Add(new EbmlId(0x53B8), new EbmlType(new EbmlId(0x53B8), "StereoMode", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\StereoMode", new EbmlId(0xE0), true, false, null, "0", "Stereo-3D video mode. There are some more details in notes."));
            EbmlTypes.Add(new EbmlId(0x53C0), new EbmlType(new EbmlId(0x53C0), "AlphaMode", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\StereoMode", new EbmlId(0xE0), true, false, null, "0", "Indicate whether the BlockAdditional Element with BlockAddID of \"1\" contains Alpha data, as defined by to the Codec Mapping for the `CodecID`. Undefined values * *SHOULD NOT * *be used as the behavior of known implementations is different(considered either as 0 or 1).0 - none,\r\n1 - present"));
            EbmlTypes.Add(new EbmlId(0x53B9), new EbmlType(new EbmlId(0x53B9), "OldStereoMode", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\OldStereoMode", new EbmlId(0xE0), false, false, null, null, ""));
            EbmlTypes.Add(new EbmlId(0xB0), new EbmlType(new EbmlId(0xB0), "PixelWidth", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelWidth", new EbmlId(0xE0), true, false, "not 0", null, "Width of the encoded video frames in pixels."));
            EbmlTypes.Add(new EbmlId(0xBA), new EbmlType(new EbmlId(0xBA), "PixelHeight", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelHeight", new EbmlId(0xE0), true, false, "not 0", null, "Height of the encoded video frames in pixels."));
            EbmlTypes.Add(new EbmlId(0x54AA), new EbmlType(new EbmlId(0x54AA), "PixelCropBottom", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelCropBottom", new EbmlId(0xE0), true, false, null, "0", "The number of video pixels to remove at the bottom of the image."));
            EbmlTypes.Add(new EbmlId(0x54BB), new EbmlType(new EbmlId(0x54BB), "PixelCropTop", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelCropTop", new EbmlId(0xE0), true, false, null, "0", "The number of video pixels to remove at the top of the image."));
            EbmlTypes.Add(new EbmlId(0x54CC), new EbmlType(new EbmlId(0x54CC), "PixelCropLeft", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelCropLeft", new EbmlId(0xE0), true, false, null, "0", "The number of video pixels to remove on the left of the image."));
            EbmlTypes.Add(new EbmlId(0x54DD), new EbmlType(new EbmlId(0x54DD), "PixelCropRight", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\PixelCropRight", new EbmlId(0xE0), true, false, null, "0", "The number of video pixels to remove on the right of the image."));
            EbmlTypes.Add(new EbmlId(0x54B0), new EbmlType(new EbmlId(0x54B0), "DisplayWidth", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\DisplayWidth", new EbmlId(0xE0), false, false, "not 0", null, "Width of the video frames to display. Applies to the video frame after cropping(PixelCrop * Elements).If the DisplayUnit of the same TrackEntry is 0, then the default value for DisplayWidth is equal to PixelWidth - PixelCropLeft - PixelCropRight, else there is no default value."));
            EbmlTypes.Add(new EbmlId(0x54BA), new EbmlType(new EbmlId(0x54BA), "DisplayHeight", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\DisplayHeight", new EbmlId(0xE0), false, false, "not 0", null, "Height of the video frames to display. Applies to the video frame after cropping(PixelCrop * Elements).If the DisplayUnit of the same TrackEntry is 0, then the default value for DisplayWidth is equal to PixelWidth - PixelCropLeft - PixelCropRight, else there is no default value."));
            EbmlTypes.Add(new EbmlId(0x54B2), new EbmlType(new EbmlId(0x54B2), "DisplayUnit", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\DisplayUnit", new EbmlId(0xE0), true, false, null, "0", "How DisplayWidth & DisplayHeight are interpreted.0 - pixels,\r\n1 - centimeters,\r\n2 - inches,\r\n3 - display aspect ratio,\r\n4 - unknown"));
            EbmlTypes.Add(new EbmlId(0x54B3), new EbmlType(new EbmlId(0x54B3), "AspectRatioType", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\AspectRatioType", new EbmlId(0xE0), false, false, null, "0", "Specify the possible modifications to the aspect ratio.0 - free resizing,\r\n1 - keep aspect ratio,\r\n2 - fixed"));
            EbmlTypes.Add(new EbmlId(0x2EB524), new EbmlType(new EbmlId(0x2EB524), "UncompressedFourCC", 4, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\Video\\UncompressedFourCC", new EbmlId(0xE0), false, false, null, null, "Specify the uncompressed pixel format used for the Track's data as a FourCC. This value is similar in scope to the biCompression value of AVI's `BITMAPINFO` [@?AVIFormat].There is no definitive list of FourCC values, nor an official registry.Some common values for YUV pixel formats can be found at[@?MSYUV8], [@?MSYUV16] and[@?FourCC - YUV].Some common values for uncompressed RGB pixel formats can be found at[@?MSRGB] and[@?FourCC - RGB].UncompressedFourCC * *MUST * *be set in TrackEntry, when the CodecID Element of the TrackEntry is set to \"V_UNCOMPRESSED\"."));
            EbmlTypes.Add(new EbmlId(0x2FB523), new EbmlType(new EbmlId(0x2FB523), "GammaValue", 4, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\GammaValue", new EbmlId(0xE0), false, false, "> 0.0", null, "Gamma Value."));
            EbmlTypes.Add(new EbmlId(0x2383E3), new EbmlType(new EbmlId(0x2383E3), "FrameRate", 4, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\GammaValue", new EbmlId(0xE0), false, false, "> 0.0", null, "Number of frames per second.This value is Informational only. It is intended for constant frame rate streams, and should not be used for a variable frame rate TrackEntry."));
            EbmlTypes.Add(new EbmlId(0x55B0), new EbmlType(new EbmlId(0x55B0), "Colour", 4, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour", new EbmlId(0xE0), false, false, null, null, "Settings describing the colour format."));
            EbmlTypes.Add(new EbmlId(0x55B1), new EbmlType(new EbmlId(0x55B1), "MatrixCoefficients", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MatrixCoefficients", new EbmlId(0x55B0), true, false, null, "2", "The Matrix Coefficients of the video used to derive luma and chroma values from red, green, and blue color primaries.For clarity, the value and meanings for MatrixCoefficients are adopted from Table 4 of ISO / IEC 23001 - 8:2016 or ITU - T H.273."));
            EbmlTypes.Add(new EbmlId(0x55B2), new EbmlType(new EbmlId(0x55B2), "BitsPerChannel", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\BitsPerChannel", new EbmlId(0x55B0), true, false, null, "0", "Number of decoded bits per channel.A value of 0 indicates that the BitsPerChannel is unspecified."));
            EbmlTypes.Add(new EbmlId(0x55B3), new EbmlType(new EbmlId(0x55B3), "ChromaSubsamplingHorz", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\ChromaSubsamplingHorz", new EbmlId(0x55B0), false, false, null, null, "The amount of pixels to remove in the Cr and Cb channels for every pixel not removed horizontally.Example: For video with 4:2:0 chroma subsampling, the ChromaSubsamplingHorz * *SHOULD * *be set to 1."));
            EbmlTypes.Add(new EbmlId(0x55B4), new EbmlType(new EbmlId(0x55B4), "ChromaSubsamplingVert", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\ChromaSubsamplingVert", new EbmlId(0x55B0), false, false, null, null, "The amount of pixels to remove in the Cr and Cb channels for every pixel not removed vertically.Example: For video with 4:2:0 chroma subsampling, the ChromaSubsamplingVert * *SHOULD * *be set to 1."));
            EbmlTypes.Add(new EbmlId(0x55B5), new EbmlType(new EbmlId(0x55B5), "CbSubsamplingHorz", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\CbSubsamplingHorz", new EbmlId(0x55B0), false, false, null, null, "The amount of pixels to remove in the Cb channel for every pixel not removed horizontally.This is additive with ChromaSubsamplingHorz.Example: For video with 4:2:1 chroma subsampling, the ChromaSubsamplingHorz * *SHOULD * *be set to 1 and CbSubsamplingHorz * *SHOULD * *be set to 1."));
            EbmlTypes.Add(new EbmlId(0x55B6), new EbmlType(new EbmlId(0x55B6), "CbSubsamplingVert", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\CbSubsamplingVert", new EbmlId(0x55B0), false, false, null, null, "The amount of pixels to remove in the Cb channel for every pixel not removed vertically.This is additive with ChromaSubsamplingVert."));
            EbmlTypes.Add(new EbmlId(0x55B7), new EbmlType(new EbmlId(0x55B7), "ChromaSitingHorz", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\ChromaSitingHorz", new EbmlId(0x55B0), true, false, null, "0", "How chroma is subsampled horizontally.0 - unspecified,\r\n1 - left collocated,\r\n2 - half"));
            EbmlTypes.Add(new EbmlId(0x55B8), new EbmlType(new EbmlId(0x55B8), "ChromaSitingVert", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\ChromaSitingVert", new EbmlId(0x55B0), true, false, null, "0", "How chroma is subsampled vertically.0 - unspecified,\r\n1 - left collocated,\r\n2 - half"));
            EbmlTypes.Add(new EbmlId(0x55B9), new EbmlType(new EbmlId(0x55B9), "Range", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\Range", new EbmlId(0x55B0), true, false, null, "0", "Clipping of the color ranges.0 - unspecified,\r\n1 - broadcast range,\r\n2 - full range (no clipping),\r\n3 - defined by MatrixCoefficients / TransferCharacteristics"));
            EbmlTypes.Add(new EbmlId(0x55BA), new EbmlType(new EbmlId(0x55BA), "TransferCharacteristics", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\TransferCharacteristics", new EbmlId(0x55B0), true, false, null, "2", "The transfer characteristics of the video.For clarity, the value and meanings for TransferCharacteristics are adopted from Table 3 of ISO / IEC 23091 - 4 or ITU - T H.273."));
            EbmlTypes.Add(new EbmlId(0x55BB), new EbmlType(new EbmlId(0x55BB), "Primaries", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\Primaries", new EbmlId(0x55B0), true, false, null, "2", "The colour primaries of the video.For clarity, the value and meanings for Primaries are adopted from Table 2 of ISO / IEC 23091 - 4 or ITU - T H.273."));
            EbmlTypes.Add(new EbmlId(0x55BC), new EbmlType(new EbmlId(0x55BC), "MaxCLL", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MaxCLL", new EbmlId(0x55B0), false, false, null, null, "Maximum brightness of a single pixel(Maximum Content Light Level) in candelas per square meter(cd / m ^ 2 ^)."));
            EbmlTypes.Add(new EbmlId(0x55BD), new EbmlType(new EbmlId(0x55BD), "MaxFALL", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MaxFALL", new EbmlId(0x55B0), false, false, null, null, "Maximum brightness of a single full frame(Maximum Frame - Average Light Level) in candelas per square meter(cd / m ^ 2 ^)."));
            EbmlTypes.Add(new EbmlId(0x55D0), new EbmlType(new EbmlId(0x55D0), "MasteringMetadata", 5, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata", new EbmlId(0x55B0), false, false, null, null, "SMPTE 2086 mastering data."));
            EbmlTypes.Add(new EbmlId(0x55D1), new EbmlType(new EbmlId(0x55D1), "PrimaryRChromaticityX", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryRChromaticityX", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Red X chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D2), new EbmlType(new EbmlId(0x55D2), "PrimaryRChromaticityY", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryRChromaticityY", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Red Y chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D3), new EbmlType(new EbmlId(0x55D3), "PrimaryGChromaticityX", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryGChromaticityX", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Green X chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D4), new EbmlType(new EbmlId(0x55D4), "PrimaryGChromaticityY", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryGChromaticityY", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Green Y chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D5), new EbmlType(new EbmlId(0x55D5), "PrimaryBChromaticityX", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryBChromaticityX", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Blue X chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D6), new EbmlType(new EbmlId(0x55D6), "PrimaryBChromaticityY", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\PrimaryBChromaticityY", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "Blue Y chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D7), new EbmlType(new EbmlId(0x55D7), "WhitePointChromaticityX", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\WhitePointChromaticityX", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "White X chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D8), new EbmlType(new EbmlId(0x55D8), "WhitePointChromaticityY", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\WhitePointChromaticityY", new EbmlId(0x55D0), false, false, "0.0-0x1p+0", null, "White Y chromaticity coordinate, as defined by [@!CIE-1931]."));
            EbmlTypes.Add(new EbmlId(0x55D9), new EbmlType(new EbmlId(0x55D9), "LuminanceMax", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\LuminanceMax", new EbmlId(0x55D0), false, false, ">= 0.0", null, "Maximum luminance.Represented in candelas per square meter(cd / m ^ 2 ^)."));
            EbmlTypes.Add(new EbmlId(0x55DA), new EbmlType(new EbmlId(0x55DA), "LuminanceMin", 6, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Colour\\MasteringMetadata\\LuminanceMin", new EbmlId(0x55D0), false, false, ">= 0.0", null, "Minimum luminance.Represented in candelas per square meter(cd / m ^ 2 ^)."));
            EbmlTypes.Add(new EbmlId(0x7670), new EbmlType(new EbmlId(0x7670), "Projection", 4, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection", new EbmlId(0xE0), false, false, null, null, "Describes the video projection details.Used to render spherical, VR videos or flipping videos horizontally / vertically."));
            EbmlTypes.Add(new EbmlId(0x7671), new EbmlType(new EbmlId(0x7671), "ProjectionType", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection\\ProjectionType", new EbmlId(0x7670), true, false, null, "0", "Describes the projection used for this video track."));
            EbmlTypes.Add(new EbmlId(0x7672), new EbmlType(new EbmlId(0x7672), "ProjectionPrivate", 5, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection\\ProjectionPrivate", new EbmlId(0x7670), false, false, null, "0", "Private data that only applies to a specific projection. * If `ProjectionType` equals 0(Rectangular), then this element * *MUST NOT * *be present. * If `ProjectionType` equals 1(Equirectangular), then this element * *MUST * *be present and contain the same binary data that would be stored inside an ISOBMFF Equirectangular Projection Box('equi'). * If `ProjectionType` equals 2(Cubemap), then this element * *MUST * *be present and contain the same binary data that would be stored inside an ISOBMFF Cubemap Projection Box('cbmp'). * If `ProjectionType` equals 3(Mesh), then this element * *MUST * *be present and contain the same binary data that would be stored inside an ISOBMFF Mesh Projection Box('mshp').ISOBMFF box size and fourcc fields are not included in the binary data, but the FullBox version and flag fields are.This is to avoid redundant framing information while preserving versioning and semantics between the two container formats."));
            EbmlTypes.Add(new EbmlId(0x7673), new EbmlType(new EbmlId(0x7673), "ProjectionPoseYaw", 5, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection\\ProjectionPoseYaw", new EbmlId(0x7670), true, false, ">= -0xB4p + 0, <= 0xB4p + 0", "0.0", "Specifies a yaw rotation to the projection. Value represents a clockwise rotation, in degrees, around the up vector. This rotation must be applied before any `ProjectionPosePitch` or `ProjectionPoseRoll` rotations.The value of this element** MUST**be in the - 180 to 180 degree range, both included.Setting `ProjectionPoseYaw` to 180 or - 180 degrees, with the `ProjectionPoseRoll` and `ProjectionPosePitch` set to 0 degrees flips the image horizontally."));
            EbmlTypes.Add(new EbmlId(0x7674), new EbmlType(new EbmlId(0x7674), "ProjectionPosePitch", 5, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection\\ProjectionPosePitch", new EbmlId(0x7670), true, false, ">= -0x5Ap + 0, <= 0x5Ap + 0", "0.0", "Specifies a pitch rotation to the projection. Value represents a counter-clockwise rotation, in degrees, around the right vector. This rotation must be applied after the `ProjectionPoseYaw` rotation and before the `ProjectionPoseRoll` rotation.The value of this element** MUST**be in the - 90 to 90 degree range, both included."));
            EbmlTypes.Add(new EbmlId(0x7675), new EbmlType(new EbmlId(0x7675), "ProjectionPoseRoll", 5, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Video\\Projection\\ProjectionPoseRoll", new EbmlId(0x7670), true, false, ">= -0xB4p + 0, <= 0xB4p + 0", "0.0", "Specifies a roll rotation to the projection. Value represents a counter-clockwise rotation, in degrees, around the forward vector. This rotation must be applied after the `ProjectionPoseYaw` and `ProjectionPosePitch` rotations.The value of this element** MUST**be in the - 180 to 180 degree range, both included.Setting `ProjectionPoseRoll` to 180 or - 180 degrees, the `ProjectionPoseYaw` to 180 or - 180 degrees with `ProjectionPosePitch` set to 0 degrees flips the image vertically.Setting `ProjectionPoseRoll` to 180 or - 180 degrees, with the `ProjectionPoseYaw` and `ProjectionPosePitch` set to 0 degrees flips the image horizontally and vertically."));

            //Audio
            EbmlTypes.Add(new EbmlId(0xE1), new EbmlType(new EbmlId(0xE1), "Audio", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\Audio", new EbmlId(0xAE), false, false, null, null, "Audio settings."));
            EbmlTypes.Add(new EbmlId(0xB5), new EbmlType(new EbmlId(0xB5), "SamplingFrequency", 4, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Audio\\SamplingFrequency", new EbmlId(0xE1), true, false, "> 0.0", "8000.0", "Sampling frequency in Hz."));
            EbmlTypes.Add(new EbmlId(0x78B5), new EbmlType(new EbmlId(0x78B5), "OutputSamplingFrequency", 4, EbmlElementType.Float, "\\Segment\\Tracks\\TrackEntry\\Audio\\OutputSamplingFrequency", new EbmlId(0xE1), false, false, "> 0.0", null, "Real output sampling frequency in Hz(used for SBR techniques).The default value for OutputSamplingFrequency of the same TrackEntry is equal to the SamplingFrequency."));
            EbmlTypes.Add(new EbmlId(0x9F), new EbmlType(new EbmlId(0x9F), "Channels", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Audio\\Channels", new EbmlId(0xE1), true, false, "not 0", "1", "Numbers of channels in the track."));
            EbmlTypes.Add(new EbmlId(0x7D7B), new EbmlType(new EbmlId(0x7D7B), "ChannelPositions", 4, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\Audio\\ChannelPositions", new EbmlId(0xE1), false, false, null,null, "Table of horizontal angles for each successive channel."));
            EbmlTypes.Add(new EbmlId(0x6264), new EbmlType(new EbmlId(0x6264), "BitDepth", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Audio\\BitDepth", new EbmlId(0xE1), false, false, "not 0", null, "Bits per sample, mostly used for PCM."));
            EbmlTypes.Add(new EbmlId(0x52F1), new EbmlType(new EbmlId(0x52F1), "Emphasis", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\Audio\\BitDepth", new EbmlId(0xE1), true, false, null, "0", "Audio emphasis applied on audio samples.The player * *MUST * *apply the inverse emphasis to get the proper audio samples."));

            EbmlTypes.Add(new EbmlId(0xE2), new EbmlType(new EbmlId(0xE2), "TrackOperation", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackOperation", new EbmlId(0xAE), false, false, null, null, "Operation that needs to be applied on tracks to create this virtual track.For more details look at notes."));
            EbmlTypes.Add(new EbmlId(0xE3), new EbmlType(new EbmlId(0xE3), "TrackCombinePlanes", 4, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackCombinePlanes", new EbmlId(0xE2), false, false, null, null, "Contains the list of all video plane tracks that need to be combined to create this 3D track."));
            EbmlTypes.Add(new EbmlId(0xE4), new EbmlType(new EbmlId(0xE4), "TrackPlane", 5, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackCombinePlanes\\TrackPlane", new EbmlId(0xE3), true, true, null, null, "Contains a video plane track that need to be combined to create this 3D track."));
            EbmlTypes.Add(new EbmlId(0xE5), new EbmlType(new EbmlId(0xE5), "TrackPlaneUID", 6, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackCombinePlanes\\TrackPlane\\TrackPlaneUID", new EbmlId(0xE4), true, false, "not 0", null, "The trackUID number of the track representing the plane."));
            EbmlTypes.Add(new EbmlId(0xE6), new EbmlType(new EbmlId(0xE6), "TrackPlaneType", 6, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackCombinePlanes\\TrackPlane\\TrackPlaneUID", new EbmlId(0xE4), true, false, null, null, "The kind of plane this track corresponds to."));
            EbmlTypes.Add(new EbmlId(0xE9), new EbmlType(new EbmlId(0xE9), "TrackJoinBlocks", 4, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackJoinBlocks", new EbmlId(0xE2), false, false, null, null, "Contains the list of all tracks whose Blocks need to be combined to create this virtual track"));
            EbmlTypes.Add(new EbmlId(0xED), new EbmlType(new EbmlId(0xED), "TrackJoinUID", 5, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\TrackOperation\\TrackJoinBlocks\\TrackJoinUID", new EbmlId(0xE9), true, true, "not 0", null,  "The trackUID number of a track whose blocks are used to create this virtual track."));

            EbmlTypes.Add(new EbmlId(0x6D80), new EbmlType(new EbmlId(0x6D80), "ContentEncodings", 3, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings", new EbmlId(0xAE), false, false, null, null, "Settings for several content encoding mechanisms like compression or encryption."));
            EbmlTypes.Add(new EbmlId(0x6240), new EbmlType(new EbmlId(0x6240), "ContentEncoding", 4, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding", new EbmlId(0x6D80), true, true, null, null, "Settings for one content encoding like compression or encryption."));
            EbmlTypes.Add(new EbmlId(0x5031), new EbmlType(new EbmlId(0x5031), "ContentEncodingOrder", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncodingOrder", new EbmlId(0x6240), true, false, null, "0", "Tell in which order to apply each `ContentEncoding` of the `ContentEncodings`. The decoder / demuxer * *MUST * *start with the `ContentEncoding` with the highest `ContentEncodingOrder` and work its way down to the `ContentEncoding` with the lowest `ContentEncodingOrder`. This value * *MUST * *be unique over for each `ContentEncoding` found in the `ContentEncodings` of this `TrackEntry`."));
            EbmlTypes.Add(new EbmlId(0x5032), new EbmlType(new EbmlId(0x5032), "ContentEncodingScope", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncodingScope", new EbmlId(0x6240), true, false, null, "1", "A bit field that describes which Elements have been modified in this way.Values(big - endian) can be OR'ed."));
            EbmlTypes.Add(new EbmlId(0x5033), new EbmlType(new EbmlId(0x5033), "ContentEncodingType", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncodingType", new EbmlId(0x6240), true, false, null, "0", "A value describing what kind of transformation is applied."));
            EbmlTypes.Add(new EbmlId(0x5034), new EbmlType(new EbmlId(0x5034), "ContentCompression", 5, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentCompression", new EbmlId(0x6240), false, false, null,null, "Settings describing the compression used.This Element * *MUST * *be present if the value of ContentEncodingType is 0 and absent otherwise. Each block **MUST * *be decompressable even if no previous block is available in order not to prevent seeking."));
            EbmlTypes.Add(new EbmlId(0x4254), new EbmlType(new EbmlId(0x4254), "ContentCompAlgo", 6, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentCompression\\ContentCompAlgo", new EbmlId(0x5034), true, false, null, "0", "The compression algorithm used.Compression method \"1\"(bzlib) and \"2\"(lzo1x) are lacking proper documentation on the format which limits implementation possibilities.Due to licensing conflicts on commonly available libraries compression methods \"2\"(lzo1x) does not offer widespread interoperability.A Matroska Writer** SHOULD NOT** use these compression methods by default.A Matroska Reader **MAY * *support methods \"1\" and \"2\" as possible, and** SHOULD**support other methods."));
            EbmlTypes.Add(new EbmlId(0x4255), new EbmlType(new EbmlId(0x4255), "ContentCompSettings", 6, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentCompression\\ContentCompSettings", new EbmlId(0x5034), false, false, null, null, "Settings that might be needed by the decompressor.For Header Stripping(`ContentCompAlgo`= 3), the bytes that were removed from the beginning of each frames of the track."));
            EbmlTypes.Add(new EbmlId(0x5035), new EbmlType(new EbmlId(0x5035), "ContentEncryption", 5, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncryption", new EbmlId(0x6240), false, false, null, null, "Settings describing the encryption used. This Element **MUST * *be present if the value of `ContentEncodingType` is 1(encryption) and **MUST * *be ignored otherwise. A Matroska Player** MAY**support encryption."));
            EbmlTypes.Add(new EbmlId(0x47E1), new EbmlType(new EbmlId(0x47E1), "ContentEncAlgo", 6, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncryption\\ContentEncAlgo", new EbmlId(0x5035), true, false, null, "0", "The encryption algorithm used."));
            EbmlTypes.Add(new EbmlId(0x47E2), new EbmlType(new EbmlId(0x47E2), "ContentEncKeyID", 6, EbmlElementType.Binary, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncryption\\ContentEncKeyID", new EbmlId(0x5035), false, false, null, null, "For public key algorithms this is the ID of the public key the the data was encrypted with."));
            EbmlTypes.Add(new EbmlId(0x47E7), new EbmlType(new EbmlId(0x47E7), "ContentEncAESSettings", 6, EbmlElementType.MasterElement, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncryption\\ContentEncAESSettings", new EbmlId(0x5035), false, false, null, null, "Settings describing the encryption algorithm used."));
            EbmlTypes.Add(new EbmlId(0x47E8), new EbmlType(new EbmlId(0x47E8), "AESSettingsCipherMode", 7, EbmlElementType.UnsignedInteger, "\\Segment\\Tracks\\TrackEntry\\ContentEncodings\\ContentEncoding\\ContentEncryption\\ContentEncAESSettings\\AESSettingsCipherMode", new EbmlId(0x47E7), true, false, null, null, "The AES cipher mode used in the encryption."));

            //Cueing Data
            EbmlTypes.Add(new EbmlId(0x1C53BB6B), new EbmlType(new EbmlId(0x1C53BB6B), "Cues", 1, EbmlElementType.MasterElement, "\\Segment\\Cues", new EbmlId(0x18538067), false, false, null, null, "A Top - Level Element to speed seeking access.All entries are local to the Segment.This Element **SHOULD * *be set when the Segment is not transmitted as a live stream(see #livestreaming)."));
            EbmlTypes.Add(new EbmlId(0xBB), new EbmlType(new EbmlId(0xBB), "CuePoint", 2, EbmlElementType.MasterElement, "\\Segment\\Cues\\CuePoint", new EbmlId(0x1C53BB6B), true, true, null, null, "Contains all information relative to a seek point in the Segment."));
            EbmlTypes.Add(new EbmlId(0xB3), new EbmlType(new EbmlId(0xB3), "CueTime", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTime", new EbmlId(0xBB), true, false, null, null, "Absolute timestamp of the seek point, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks."));
            EbmlTypes.Add(new EbmlId(0xB7), new EbmlType(new EbmlId(0xB7), "CueTrackPositions", 3, EbmlElementType.MasterElement, "\\Segment\\Cues\\CuePoint\\CueTrackPositions", new EbmlId(0xBB), true, true, null, null, "Contain positions for different tracks corresponding to the timestamp."));
            EbmlTypes.Add(new EbmlId(0xF7), new EbmlType(new EbmlId(0xF7), "CueTrack", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueTrack", new EbmlId(0xB7), true, false, "not 0", null, "The track for which a position is given."));
            EbmlTypes.Add(new EbmlId(0xF1), new EbmlType(new EbmlId(0xF1), "CueClusterPosition", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueClusterPosition", new EbmlId(0xB7), true, false, null, null, "The Segment Position(segment - position) of the Cluster containing the associated Block."));
            EbmlTypes.Add(new EbmlId(0xF0), new EbmlType(new EbmlId(0xF0), "CueRelativePosition", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueRelativePosition", new EbmlId(0xB7), false, false, null, null, "The relative position inside the Cluster of the referenced SimpleBlock or BlockGroup with 0 being the first possible position for an Element inside that Cluster."));
            EbmlTypes.Add(new EbmlId(0xB2), new EbmlType(new EbmlId(0xB2), "CueDuration", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueDuration", new EbmlId(0xB7), false, false, null, null, "The duration of the block, expressed in Segment Ticks which is based on TimestampScale; see timestamp-ticks.If missing, the track's DefaultDuration does not apply and no duration information is available in terms of the cues."));
            EbmlTypes.Add(new EbmlId(0x5378), new EbmlType(new EbmlId(0x5378), "CueBlockNumber", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueBlockNumber", new EbmlId(0xB7), false, false, "not 0", null, "Number of the Block in the specified Cluster."));
            EbmlTypes.Add(new EbmlId(0xEA), new EbmlType(new EbmlId(0xEA), "CueCodecState", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueCodecState", new EbmlId(0xB7), true, false, null, "0", "The Segment Position(segment-position) of the Codec State corresponding to this Cue Element. 0 means that the data is taken from the initial Track Entry."));
            EbmlTypes.Add(new EbmlId(0xDB), new EbmlType(new EbmlId(0xDB), "CueReference", 4, EbmlElementType.MasterElement, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueReference", new EbmlId(0xB7), false,true,  null,null, "The Clusters containing the referenced Blocks."));
            EbmlTypes.Add(new EbmlId(0x96), new EbmlType(new EbmlId(0x96), "CueRefTime", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Cues\\CuePoint\\CueTrackPositions\\CueReference\\CueRefTime", new EbmlId(0xDB), true, false,  null, null, "Timestamp of the referenced Block, expressed in Matroska Ticks --i.e., in nanoseconds; see timestamp-ticks."));


            //Attachments
            EbmlTypes.Add(new EbmlId(0x1941A469), new EbmlType(new EbmlId(0x1941A469), "Attachments", 1, EbmlElementType.MasterElement, "\\Segment\\Attachments", new EbmlId(0x18538067), false, false, null, null, "Contain attached files."));
            EbmlTypes.Add(new EbmlId(0x61A7), new EbmlType(new EbmlId(0x61A7), "AttachedFile", 2, EbmlElementType.MasterElement, "\\Segment\\Attachments\\AttachedFile", new EbmlId(0x1941A469), true, true, null, null, "An attached file."));
            EbmlTypes.Add(new EbmlId(0x467E), new EbmlType(new EbmlId(0x467E), "FileDescription", 3, EbmlElementType.UnicodeString, "\\Segment\\Attachments\\AttachedFile\\FileDescription", new EbmlId(0x61A7), false, false, null, null, "A human - friendly name for the attached file."));
            EbmlTypes.Add(new EbmlId(0x466E), new EbmlType(new EbmlId(0x466E), "FileName", 3, EbmlElementType.UnicodeString, "\\Segment\\Attachments\\AttachedFile\\FileName", new EbmlId(0x61A7), true, false, null, null, "Filename of the attached file."));
            EbmlTypes.Add(new EbmlId(0x4660), new EbmlType(new EbmlId(0x4660), "FileMediaType", 3, EbmlElementType.AsciiString, "\\Segment\\Attachments\\AttachedFile\\FileMediaType", new EbmlId(0x61A7), true, false, null, null, "Media type of the file following the[@!RFC6838] format."));
            EbmlTypes.Add(new EbmlId(0x465C), new EbmlType(new EbmlId(0x465C), "FileData", 3, EbmlElementType.Binary, "\\Segment\\Attachments\\AttachedFile\\FileData", new EbmlId(0x61A7), true, false, null, null, "The data of the file."));
            EbmlTypes.Add(new EbmlId(0x46AE), new EbmlType(new EbmlId(0x46AE), "FileUID", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Attachments\\AttachedFile\\FileUID", new EbmlId(0x61A7), true, false, "not 0", null, "Unique ID representing the file, as random as possible."));

            //Chapters
            EbmlTypes.Add(new EbmlId(0x1043A770), new EbmlType(new EbmlId(0x1043A770), "Chapters", 1, EbmlElementType.MasterElement, "\\Segment\\Chapters", new EbmlId(0x18538067), false, false, null, null, "A system to define basic menus and partition data. For more detailed information, look at the Chapters explanation in chapters."));
            EbmlTypes.Add(new EbmlId(0x45B9), new EbmlType(new EbmlId(0x45B9), "EditionEntry", 2, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry", new EbmlId(0x1043A770), true, true, null, null, "Contains all information about a Segment edition."));
            EbmlTypes.Add(new EbmlId(0x45BC), new EbmlType(new EbmlId(0x45BC), "EditionUID", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\EditionUID", new EbmlId(0x45B9), false, false, "not 0", null, "A unique ID to identify the edition. It's useful for tagging an edition."));
            EbmlTypes.Add(new EbmlId(0x45BD), new EbmlType(new EbmlId(0x45BD), "EditionFlagHidden", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\EditionFlagHidden", new EbmlId(0x45B9), true, false, "0-1", "0", "Set to 1 if an edition is hidden.Hidden editions * *SHOULD NOT** be available to the user interface (but still to Control Tracks; see notes on Chapter flags)."));
            EbmlTypes.Add(new EbmlId(0x45DB), new EbmlType(new EbmlId(0x45DB), "EditionFlagDefault", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\EditionFlagDefault", new EbmlId(0x45B9), true, false, "0-1", "0", "Set to 1 if the edition **SHOULD** be used as the default one."));
            EbmlTypes.Add(new EbmlId(0x45DD), new EbmlType(new EbmlId(0x45DD), "EditionFlagOrdered", 3, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\EditionFlagOrdered", new EbmlId(0x45B9), true, false, "0-1", "0", "Set to 1 if the chapters can be defined multiple times and the order to play them is enforced; see editionflagordered."));
            EbmlTypes.Add(new EbmlId(0x4520), new EbmlType(new EbmlId(0x4520), "EditionDisplay", 3, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\EditionDisplay", new EbmlId(0x45B9), false, true, null,null, "Contains a possible string to use for the edition display for the given languages."));
            EbmlTypes.Add(new EbmlId(0x4521), new EbmlType(new EbmlId(0x4521), "EditionString", 4, EbmlElementType.UnicodeString, "\\Segment\\Chapters\\EditionEntry\\EditionDisplay\\EditionString", new EbmlId(0x4520), true,false,  null, null, "Contains the string to use as the edition name."));
            EbmlTypes.Add(new EbmlId(0x45E4), new EbmlType(new EbmlId(0x45E4), "EditionLanguageIETF", 4, EbmlElementType.AsciiString, "\\Segment\\Chapters\\EditionEntry\\EditionDisplay\\EditionLanguageIETF", new EbmlId(0x4520), false, true, null, null, "One language corresponding to the EditionString, in the[@!BCP47] form; see basics on language codes."));
            EbmlTypes.Add(new EbmlId(0xB6), new EbmlType(new EbmlId(0xB6), "ChapterAtom", 3, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom", new EbmlId(0x45B9), true, true, null, null, "Contains the atom information to use as the chapter atom(apply to all tracks)."));
            EbmlTypes.Add(new EbmlId(0x73C4), new EbmlType(new EbmlId(0x73C4), "ChapterUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterUID", new EbmlId(0xB6), true, false, "not 0", null, "A unique ID to identify the Chapter."));
            EbmlTypes.Add(new EbmlId(0x5654), new EbmlType(new EbmlId(0x5654), "ChapterStringUID", 4, EbmlElementType.UnicodeString, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterStringUID", new EbmlId(0xB6), false, false, null, null, "A unique string ID to identify the Chapter. For example it is used as the storage for [@?WebVTT] cue identifier values."));
            EbmlTypes.Add(new EbmlId(0x91), new EbmlType(new EbmlId(0x91), "ChapterTimeStart", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterTimeStart", new EbmlId(0xB6), true, false, null, null, "Timestamp of the start of Chapter, expressed in Matroska Ticks -- i.e., in nanoseconds; see timestamp-ticks."));
            EbmlTypes.Add(new EbmlId(0x92), new EbmlType(new EbmlId(0x92), "ChapterTimeEnd", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterTimeEnd", new EbmlId(0xB6), false, false, null, null, "Timestamp of the end of Chapter timestamp excluded, expressed in Matroska Ticks -- i.e., in nanoseconds; see timestamp-ticks.The value **MUST** be greater than or equal to the `ChapterTimeStart` of the same `ChapterAtom`. The `ChapterTimeEnd` timestamp value being excluded, it **MUST** take in account the duration of the last frame it includes, especially for the `ChapterAtom` using the last frames of the `Segment`. ChapterTimeEnd** MUST** be set if the Edition is an ordered edition; see(#editionflagordered), unless it's a Parent Chapter; see (#nested-chapters)"));
            EbmlTypes.Add(new EbmlId(0x98), new EbmlType(new EbmlId(0x98), "ChapterFlagHidden", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterFlagHidden", new EbmlId(0xB6), true, false, "0-1", "0", "Set to 1 if a chapter is hidden.Hidden chapters **SHOULD NOT** be available to the user interface (but still to Control Tracks; see chapterflaghidden on Chapter flags)."));
            EbmlTypes.Add(new EbmlId(0x4598), new EbmlType(new EbmlId(0x4598), "ChapterFlagEnabled", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterFlagEnabled", new EbmlId(0xB6), true, false, "0-1", "1", "Set to 1 if the chapter is enabled.It can be enabled/disabled by a Control Track.When disabled, the movie** SHOULD** skip all the content between the TimeStart and TimeEnd of this chapter; see notes on Chapter flags."));
            EbmlTypes.Add(new EbmlId(0x6E67), new EbmlType(new EbmlId(0x6E67), "ChapterSegmentUUID", 4, EbmlElementType.Binary, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterSegmentUUID", new EbmlId(0xB6), false, false, null, null, "The SegmentUUID of another Segment to play during this chapter.The value **MUST NOT** be the `SegmentUUID` value of the `Segment` it belongs to.ChapterSegmentUUID** MUST** be set if ChapterSegmentEditionUID is used; see (#medium-linking) on medium-linking Segments."));
            EbmlTypes.Add(new EbmlId(0x4588), new EbmlType(new EbmlId(0x4588), "ChapterSkipType", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterSkipType", new EbmlId(0xB6), false, false, null, null, "Indicate what type of content the ChapterAtom contains and might be skipped.It can be used to automatically skip content based on the type.If a `ChapterAtom` is inside a `ChapterAtom` that has a `ChapterSkipType` set, it** MUST NOT** have a `ChapterSkipType` or have a `ChapterSkipType` with the same value as it's parent `ChapterAtom`. If the `ChapterAtom` doesn't contain a `ChapterTimeEnd`, the value of the `ChapterSkipType` is only valid until the next `ChapterAtom` with a `ChapterSkipType` value or the end of the file."));
            EbmlTypes.Add(new EbmlId(0x6EBC), new EbmlType(new EbmlId(0x6EBC), "ChapterSegmentEditionUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterSegmentEditionUID", new EbmlId(0xB6), false, false, "not 0", null, "The EditionUID to play from the Segment linked in ChapterSegmentUUID.If ChapterSegmentEditionUID is undeclared, then no Edition of the linked Segment is used; see medium-linking on medium-linking Segments."));
            EbmlTypes.Add(new EbmlId(0x63C3), new EbmlType(new EbmlId(0x63C3), "ChapterPhysicalEquiv", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterPhysicalEquiv", new EbmlId(0xB6), false, false, null, null, "Specify the physical equivalent of this ChapterAtom like \"DVD\" (60) or \"SIDE\" (50); see notes for a complete list of values."));
            EbmlTypes.Add(new EbmlId(0x8F), new EbmlType(new EbmlId(0x8F), "ChapterTrack", 4, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterTrack", new EbmlId(0xB6), false, false, null, null, "List of tracks on which the chapter applies.If this Element is not present, all tracks apply"));
            EbmlTypes.Add(new EbmlId(0x89), new EbmlType(new EbmlId(0x89), "ChapterTrackUID", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterTrack\\ChapterTrackUID", new EbmlId(0x8F), true, true, "not 0", null, "UID of the Track to apply this chapter to. In the absence of a control track, choosing this chapter will select the listed Tracks and deselect unlisted tracks. Absence of this Element indicates that the Chapter** SHOULD** be applied to any currently used Tracks."));
            EbmlTypes.Add(new EbmlId(0x80), new EbmlType(new EbmlId(0x80), "ChapterDisplay", 4, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterDisplay", new EbmlId(0xB6), false, true, null, null, "Contains all possible strings to use for the chapter display."));
            EbmlTypes.Add(new EbmlId(0x85), new EbmlType(new EbmlId(0x85), "ChapString", 5, EbmlElementType.UnicodeString, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterDisplay\\ChapString", new EbmlId(0x80), true, false,  null, null, "Contains the string to use as the chapter atom."));
            EbmlTypes.Add(new EbmlId(0x437C), new EbmlType(new EbmlId(0x437C), "ChapLanguage", 5, EbmlElementType.UnicodeString, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterDisplay\\ChapLanguage", new EbmlId(0x80), true, true, null, "eng", "A language corresponding to the string, in the Matroska languages form; see basics on language codes. This Element **MUST** be ignored if a ChapLanguageBCP47 Element is used within the same ChapterDisplay Element."));
            EbmlTypes.Add(new EbmlId(0x437D), new EbmlType(new EbmlId(0x437D), "ChapLanguageBCP47", 5, EbmlElementType.AsciiString, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterDisplay\\ChapLanguageBCP47", new EbmlId(0x80), false, true, null, null, "A language corresponding to the ChapString, in the [@!BCP47] form; see basics on language codes. If a ChapLanguageBCP47 Element is used, then any ChapLanguage and ChapCountry Elements used in the same ChapterDisplay **MUST** be ignored."));
            EbmlTypes.Add(new EbmlId(0x437E), new EbmlType(new EbmlId(0x437E), "ChapCountry", 5, EbmlElementType.AsciiString, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapterDisplay\\ChapCountry", new EbmlId(0x80), false, true, null, null, "A country corresponding to the string, in the Matroska countries form; see basics on country codes.This Element **MUST** be ignored if a ChapLanguageBCP47 Element is used within the same ChapterDisplay Element."));
            EbmlTypes.Add(new EbmlId(0x6944), new EbmlType(new EbmlId(0x6944), "ChapProcess", 4, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess", new EbmlId(0xB6), false, true, null, null, "Contains all the commands associated to the Atom."));
            EbmlTypes.Add(new EbmlId(0x6955), new EbmlType(new EbmlId(0x6955), "ChapProcessCodecID", 5, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess\\ChapProcessCodecID", new EbmlId(0x6944), true,  false,null, "0", "Contains the type of the codec used for the processing. A value of 0 means native Matroska processing (to be defined), a value of 1 means the DVD command set is used; see menu-features on DVD menus.More codec IDs can be added later."));
            EbmlTypes.Add(new EbmlId(0x450D), new EbmlType(new EbmlId(0x450D), "ChapProcessPrivate", 5, EbmlElementType.Binary, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess\\ChapProcessPrivate", new EbmlId(0x6944), false, false, null, null, "Some optional data attached to the ChapProcessCodecID information.For ChapProcessCodecID = 1, it is the \"DVD level\" equivalent; see menu-features on DVD menus."));
            EbmlTypes.Add(new EbmlId(0x6911), new EbmlType(new EbmlId(0x6911), "ChapProcessCommand", 5, EbmlElementType.MasterElement, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess\\ChapProcessCommand", new EbmlId(0x6944), false, false, null, null, "Contains all the commands associated to the Atom."));
            EbmlTypes.Add(new EbmlId(0x6922), new EbmlType(new EbmlId(0x6922), "ChapProcessTime", 6, EbmlElementType.UnsignedInteger, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess\\ChapProcessCommand\\ChapProcessTime", new EbmlId(0x6911), true, false, null, null, "Defines when the process command **SHOULD** be handled\r\n0 - during the whole chapter,\r\n1 - before starting playback,\r\n2 - after playback of the chapter"));
            EbmlTypes.Add(new EbmlId(0x6933), new EbmlType(new EbmlId(0x6933), "ChapProcessData", 6, EbmlElementType.Binary, "\\Segment\\Chapters\\EditionEntry\\ChapterAtom\\ChapProcess\\ChapProcessCommand\\ChapProcessData", new EbmlId(0x6911), true, false, null, null, "Contains the command information.The data **SHOULD** be interpreted depending on the ChapProcessCodecID value. For ChapProcessCodecID = 1, the data correspond to the binary DVD cell pre/post commands; see menu-features on DVD menus."));

            //Tags
            EbmlTypes.Add(new EbmlId(0x1254C367), new EbmlType(new EbmlId(0x1254C367), "Tags", 1, EbmlElementType.MasterElement, "\\Segment\\Tags", new EbmlId(0x18538067), false, true, null, null, "Element containing metadata describing Tracks, Editions, Chapters, Attachments, or the Segment as a whole.A list of valid tags can be found in Matroska tagging RFC."));
            EbmlTypes.Add(new EbmlId(0x7373), new EbmlType(new EbmlId(0x7373), "Tag", 2, EbmlElementType.MasterElement, "\\Segment\\Tags\\Tag", new EbmlId(0x1043A770), true, true, null, null, "A single metadata descriptor."));
            EbmlTypes.Add(new EbmlId(0x63C0), new EbmlType(new EbmlId(0x63C0), "Targets", 3, EbmlElementType.MasterElement, "\\Segment\\Tags\\Tag\\Targets", new EbmlId(0x7373), true, false, null, null, "Specifies which other elements the metadata represented by the Tag applies to.If empty or omitted, then the Tag describes everything in the Segment."));
            EbmlTypes.Add(new EbmlId(0x68CA), new EbmlType(new EbmlId(0x68CA), "TargetTypeValue", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\Targets\\TargetTypeValue", new EbmlId(0x63C0), true, false, null, "50", "A number to indicate the logical level of the target."));
            EbmlTypes.Add(new EbmlId(0x63CA), new EbmlType(new EbmlId(0x63CA), "TargetType", 4, EbmlElementType.AsciiString, "\\Segment\\Tags\\Tag\\Targets\\TargetType", new EbmlId(0x63C0), false, false, null, null, "An informational string that can be used to display the logical level of the target like \"ALBUM\", \"TRACK\", \"MOVIE\", \"CHAPTER\", etc. ; see Section 6.4 of Matroska tagging RFC."));
            EbmlTypes.Add(new EbmlId(0x63C5), new EbmlType(new EbmlId(0x63C5), "TagTrackUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\Targets\\TagTrackUID", new EbmlId(0x63C0), false, true, null, "0", "A unique ID to identify the Track(s) the tags belong to. If the value is 0 at this level, the tags apply to all tracks in the Segment. If set to any other value, it **MUST * *match the `TrackUID` value of a track found in this Segment."));
            EbmlTypes.Add(new EbmlId(0x63C9), new EbmlType(new EbmlId(0x63C9), "TagEditionUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\Targets\\TagEditionUID", new EbmlId(0x63C0), false, true, null, "0", "A unique ID to identify the EditionEntry(s) the tags belong to. If the value is 0 at this level, the tags apply to all editions in the Segment. If set to any other value, it **MUST * *match the `EditionUID` value of an edition found in this Segment."));
            EbmlTypes.Add(new EbmlId(0x63C4), new EbmlType(new EbmlId(0x63C4), "TagChapterUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\Targets\\TagChapterUID", new EbmlId(0x63C0), false, true, null, "0", "A unique ID to identify the Chapter(s) the tags belong to. If the value is 0 at this level, the tags apply to all chapters in the Segment. If set to any other value, it **MUST * *match the `ChapterUID` value of a chapter found in this Segment."));
            EbmlTypes.Add(new EbmlId(0x63C6), new EbmlType(new EbmlId(0x63C6), "TagAttachmentUID", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\Targets\\TagAttachmentUID", new EbmlId(0x63C0), false, true, null, "0", "A unique ID to identify the Attachment(s) the tags belong to. If the value is 0 at this level, the tags apply to all the attachments in the Segment. If set to any other value, it **MUST * *match the `FileUID` value of an attachment found in this Segment."));

            EbmlTypes.Add(new EbmlId(0x67C8), new EbmlType(new EbmlId(0x67C8), "SimpleTag", 3, EbmlElementType.MasterElement, "\\Segment\\Tags\\Tag\\SimpleTag", new EbmlId(0x63C0), true, true, null, null, "Contains general information about the target."));
            EbmlTypes.Add(new EbmlId(0x45A3), new EbmlType(new EbmlId(0x45A3), "TagName", 4, EbmlElementType.UnicodeString, "\\Segment\\Tags\\Tag\\SimpleTag\\TagName", new EbmlId(0x67C8), true, false, null, null, "The name of the Tag that is going to be stored."));
            EbmlTypes.Add(new EbmlId(0x447A), new EbmlType(new EbmlId(0x447A), "TagLanguage", 4, EbmlElementType.AsciiString, "\\Segment\\Tags\\Tag\\SimpleTag\\TagLanguage", new EbmlId(0x67C8), true, false, null, "und", "Specifies the language of the tag specified, in the Matroska languages form; see basics on language codes.This Element **MUST * *be ignored if the TagLanguageBCP47 Element is used within the same SimpleTag Element."));
            EbmlTypes.Add(new EbmlId(0x447B), new EbmlType(new EbmlId(0x447B), "TagLanguageBCP47", 4, EbmlElementType.AsciiString, "\\Segment\\Tags\\Tag\\SimpleTag\\TagLanguageBCP47", new EbmlId(0x67C8), false, false, null, null, "The language used in the TagString, in the[@!BCP47] form; see basics on language codes.If this Element is used, then any TagLanguage Elements used in the same SimpleTag** MUST**be ignored."));
            EbmlTypes.Add(new EbmlId(0x4484), new EbmlType(new EbmlId(0x4484), "TagDefault", 4, EbmlElementType.UnsignedInteger, "\\Segment\\Tags\\Tag\\SimpleTag\\TagDefault", new EbmlId(0x67C8), true, false, "0-1", "1", "A boolean value to indicate if this is the default / original language to use for the given tag."));
            EbmlTypes.Add(new EbmlId(0x4487), new EbmlType(new EbmlId(0x4487), "TagString", 4, EbmlElementType.UnicodeString, "\\Segment\\Tags\\Tag\\SimpleTag\\TagString", new EbmlId(0x67C8), false, false, null, null, "The value of the Tag."));
            EbmlTypes.Add(new EbmlId(0x4485), new EbmlType(new EbmlId(0x4485), "TagBinary", 4, EbmlElementType.Binary, "\\Segment\\Tags\\Tag\\SimpleTag\\TagBinary", new EbmlId(0x67C8), false, false, null, null, "The values of the Tag, if it is binary.Note that this cannot be used in the same SimpleTag as TagString."));

        }

        /// <summary>
        /// 创建Void对象
        /// </summary>
        /// <param name="valueLength"></param>
        /// <returns></returns>
        public static EbmlBinary CreateVoid(Int64 valueLength, Boolean onlyIdAndLength = false)
        {
            EbmlBinary voidElement;
            if (onlyIdAndLength == true)
            {
                voidElement = DTDBase.CreateEbmlType("Void", null) as EbmlBinary;
                voidElement.SetForceValueLength(valueLength);
            }
            else
            {
                voidElement = DTDBase.CreateEbmlType("Void", new Byte[valueLength]) as EbmlBinary;
            }
            return voidElement;
        }
        /// <summary>
        /// 获取指定ID的元素类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public static EbmlType GetEbmlType(EbmlId id)
        {
            if (EbmlTypes.ContainsKey(id) == false) throw new KeyNotFoundException($"{id}");
            return EbmlTypes[id];
        }
        /// <summary>
        /// 获取指定ID的元素类型
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public static EbmlType GetEbmlType(String name)
        {
            var result = EbmlTypes.Values.Where(x => x.Name == name).SingleOrDefault();
            if (result  == null) throw new KeyNotFoundException($"{name}");
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static EbmlElement CreateEbmlType(String name, Object value, Int32? length = null)
        {
            EbmlType type = GetEbmlType(name);
            if(type.ElementType == EbmlElementType.MasterElement)
            {
                return new EbmlMasterElement(type.Id);
            }
            else  if(type.ElementType == EbmlElementType.Binary)
            {
                if ((value is Byte[]) == false) throw new ArgumentException("Binary Element's type is not Byte[].",nameof(value));
                return new EbmlBinary(type.Id, value as Byte[]);
            }
            else if(type.ElementType == EbmlElementType.UnsignedInteger)
            {
               
                if((value is ulong)  == false && (value is long) ==false && (value is uint) == false && (value is int) == false &&
                    (value is ushort) == false && (value is short) == false && (value is byte) == false && (value is sbyte) == false)
                    throw new ArgumentException("UnsignedInteger Element's type is not UInt64.", nameof(value));
                if(length.HasValue == false)
                    return new  EbmlUInteger(type.Id, Convert.ToUInt64(value));
                else 
                    return new  EbmlUInteger(type.Id, Convert.ToUInt64(value), length.Value);
            }
            else if(type.ElementType == EbmlElementType.SignedInteger)
            {
                if ((value is ulong) == false && (value is long) == false && (value is uint) == false && (value is int) == false &&
    (value is ushort) == false && (value is short) == false && (value is byte) == false && (value is sbyte) == false) 
                    throw new ArgumentException("SignedInteger Element's type is not Int64.", nameof(value));
                if (length.HasValue == false)
                    return new EbmlSInteger(type.Id, Convert.ToInt64(value));
                else
                    return new EbmlSInteger(type.Id, Convert.ToInt64(value), length.Value);
            }
            else if (type.ElementType == EbmlElementType.Float)
            {
                if ((value is double) == false && (value is float) == false) throw new ArgumentException("Float Element's type is not Double.", nameof(value));
                if (length.HasValue == false)
                    return new EbmlFloat(type.Id, Convert.ToDouble(value));
                else
                    return new EbmlFloat(type.Id, Convert.ToDouble(value), length.Value);
            }
            else if (type.ElementType == EbmlElementType.AsciiString)
            {
                if ((value is String) == false) throw new ArgumentException("AsciiString Element's type is not String.", nameof(value));
                return new EbmlAsciiString(type.Id, value as String);
            }
            else if (type.ElementType == EbmlElementType.UnicodeString)
            {
                if ((value is String) == false) throw new ArgumentException("UnicodeString Element's type is not String.", nameof(value));
                return new EbmlAsciiString(type.Id, value as String);
            }
            else if (type.ElementType == EbmlElementType.Date)
            {
                if ((value is DateTime) == false) throw new ArgumentException("Date Element's type is not DateTime.", nameof(value));
                return new EbmlDate(type.Id, Convert.ToDateTime(value));
            }
            else 
            {
                throw new NotSupportedException($"Type of {type.ElementType} is not supported. Name :{type.Name}");                
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static EbmlElement CreateEbmlElement(EbmlId id)
        {
            EbmlType type = GetEbmlType(id);
            if(type.Name == "SimpleBlock")
            {
                return new SimpleBlock();
            }
            else if(type.Name == "Block")
            {
                return new Block();
            }
            else if (type.ElementType == EbmlElementType.MasterElement)
            {
                return new EbmlMasterElement(type.Id);
            }
            else if (type.ElementType == EbmlElementType.Binary)
            {
                return new EbmlBinary(type.Id);
            }
            else if (type.ElementType == EbmlElementType.UnsignedInteger)
            {
                return new EbmlUInteger(type.Id);
            }
            else if (type.ElementType == EbmlElementType.SignedInteger)
            {
                return new EbmlSInteger(type.Id);
            }
            else if (type.ElementType == EbmlElementType.Float)
            {
                return new EbmlFloat(type.Id);
            }
            else if (type.ElementType == EbmlElementType.AsciiString)
            {
                return new EbmlAsciiString(type.Id);
            }
            else if (type.ElementType == EbmlElementType.UnicodeString)
            {
                return new EbmlAsciiString(type.Id);
            }
            else if (type.ElementType == EbmlElementType.Date)
            {
                return new EbmlDate(type.Id);
            }
            else
            {
                throw new NotSupportedException($"Type of {type.ElementType} is not supported. Name :{type.Name}");
            }
        }
    }
}
