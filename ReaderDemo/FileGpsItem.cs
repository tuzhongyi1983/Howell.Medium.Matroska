using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReaderDemo
{
    /// <summary>
    /// 文件GPS项
    /// </summary>
    [JsonObject]
    public class FileGpsItem
    {
        /// <summary>
        /// 坐标序号，从1开始
        /// </summary>
        [JsonProperty("No", Required = Required.Always)]
        public Int64 No { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        [JsonProperty("Longitude", Required = Required.Always)]
        public Double Longitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        [JsonProperty("Latitude", Required = Required.Always)]
        public Double Latitude { get; set; }
        /// <summary>
        /// 绝对时间
        /// </summary>
        [JsonProperty("OSDTime", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(DateTime2ISO8601StringConverter))]
        public DateTime? OSDTime { get; set; }
        /// <summary>
        /// 相对时间
        /// </summary>
        [JsonProperty("OffsetTime", Required = Required.Always)]
        [JsonConverter(typeof(TimeSpan2StringConverter))]
        public TimeSpan OffsetTime { get; set; }
    }
}
