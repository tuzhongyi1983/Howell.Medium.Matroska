# Howell.Medium.Matroska

一个用于读写 Matroska (MKV) 视频容器格式的 .NET 库，支持 H.264/H.265 视频编码和多种音频编码。

## 功能特性

- **MKV 文件读取** - 流式解析 Matroska 容器格式
- **MKV 文件写入** - 生成标准 MKV 视频文件
- **EBML 格式支持** - 完整的 Extensible Binary Meta Language 解析
- **视频编码支持**
  - H.264/AVC
  - H.265/HEVC
- **音频编码支持**
  - AAC
  - PCM
- **字幕轨道** - 支持 OSD 时间字幕和 GPS 坐标数据
- **GPS 数据提取** - 从 MKV 字幕轨中解析 GPS 坐标

## 支持的平台

| 目标框架 | 版本 |
|---------|------|
| .NET Core | netcoreapp3.1 |
| .NET Framework | net461 |
| .NET Standard | netstandard2.1 |

## 安装

通过 NuGet 安装：

```bash
dotnet add package Howell.Medium.Matroska
```

## 快速开始

### 读取 MKV 文件

```csharp
using Howell.Medium.Matroska;
using Howell.Medium.Matroska.Ebmls;
using System.IO;

// 打开 MKV 文件
using var fileStream = File.Open("video.mkv", FileMode.Open, FileAccess.Read, FileShare.Read);
using var reader = new MatroskaReader(new EbmlStream(fileStream));

EbmlElement element = null;
while (reader.ReadSingleNext(out element) > 0)
{
    var type = DTDBase.GetEbmlType(element.ElementId);

    switch (type.Name)
    {
        case "SimpleBlock":
            var block = element as SimpleBlock;
            // 处理视频/音频数据块
            Console.WriteLine($"Track: {block.Header.TrackNumber.Value}, Timestamp: {block.Header.Timestamp}");
            break;

        case "DateUTC":
            var date = element as EbmlDate;
            Console.WriteLine($"UTC Time: {date?.Value}");
            break;
    }
}
```

### 写入 MKV 文件

```csharp
using Howell.Medium.Matroska;
using Howell.Medium.Matroska.Ebmls;

// 配置文件信息
var fileInfo = new MatroskaFileInfo
{
    FileName = "output.mkv",
    Title = "2025_01_14_10_00_00.1080p.H.264",
    FirstSimpleTime = DateTime.Now,
    FirstSimpleTimeStamp = 0,
    CameraIp = "192.168.1.100",
    Video = new MatroskaVideo
    {
        Codec = VideoCodec.H264,
        FrameRate = 25,
        PixedWidth = 1920,
        PixedHeight = 1080,
        CodecPrivate = spsPpsData // SPS/PPS 数据
    },
    Subtitles = new SubtitleTrack[]
    {
        new SubtitleTrack { TrackID = 3, Name = "OSD" },
        new SubtitleTrack { TrackID = 4, Name = "GPS" }
    }
};

// 创建写入器并写入文件头
using var writer = new MatroskaWriter(fileInfo);
writer.WriteHead();

// 写入关键帧时创建新的 Cluster
writer.ChangeCluster(0);

// 写入视频帧数据
writer.WriteSimple(1, timestamp, frameData, isKeyFrame: true);

// 写入 GPS 字幕数据
writer.WriteBlockGroup(4, timestamp, gpsData, 1000);

// 刷新并保存
writer.Flush();
```

### 提取 H.264 视频流

```csharp
using var fileStream = File.Open("input.mkv", FileMode.Open, FileAccess.Read);
using var videoStream = File.Create("output.h264");
using var reader = new MatroskaReader(new EbmlStream(fileStream));

EbmlElement element = null;
while (reader.ReadSingleNext(out element) > 0)
{
    var type = DTDBase.GetEbmlType(element.ElementId);

    if (type.Name == "SimpleBlock")
    {
        var block = element as SimpleBlock;
        if (block.Header.TrackNumber.Value == 1) // 视频轨道
        {
            videoStream.Write(block.Value, 0, block.Value.Length);
        }
    }
}
```

## 项目结构

```
Howell.Medium.Matroska/
├── Howell.Medium.Matroska/           # 核心库
│   ├── MatroskaReader.cs             # MKV 读取器
│   ├── MatroskaWriter.cs             # MKV 写入器
│   ├── MatroskaFileInfo.cs           # 文件信息模型
│   ├── SimpleBlock.cs                # SimpleBlock 数据块
│   ├── Codecs.cs                     # 编解码器定义
│   ├── Ebmls/                        # EBML 格式支持
│   │   ├── EbmlElement.cs            # 元素基类
│   │   ├── EbmlMasterElement.cs      # 容器元素
│   │   ├── EbmlStream.cs             # 流处理
│   │   ├── VInt.cs                   # 变长整数
│   │   ├── DTDBase.cs                # 数据类型定义
│   │   └── ...                       # 其他数据类型
│   └── Mpeg4/                        # MPEG-4 编码支持
│       ├── H264/                     # H.264/AVC
│       └── H265/                     # H.265/HEVC
├── MatroskaTest/                     # 单元测试
└── ReaderDemo/                       # 使用示例
```

## 轨道说明

MKV 文件支持以下轨道类型：

| 轨道 ID | 类型 | 说明 |
|--------|------|------|
| 1 | 视频 | H.264 或 H.265 视频流 |
| 2 | 音频 | AAC 或 PCM 音频流 |
| 3 | 字幕 | OSD 时间字幕 (格式: `2024-09-20 13:40:15`) |
| 4 | 字幕 | GPS 坐标 (格式: `121.309200,31.201013`) |

## 依赖项

- [Howell.DotNet.Extensions](https://www.nuget.org/packages/Howell.DotNet.Extensions/) (>= 3.1.1)

## 版本历史

| 版本 | 说明 |
|------|------|
| 1.1.7 | 当前版本 |

## 许可证

本项目采用 MIT 许可证。

## 贡献

欢迎提交 Issue 和 Pull Request。
