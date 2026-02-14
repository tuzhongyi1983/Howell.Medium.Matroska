using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// Ebml版本
    /// </summary>
    public class EbmlDocVersion : EbmlSInteger
    {

        /// <summary>
        /// 版本号
        /// </summary>
        /// <param name="version"></param>
        public EbmlDocVersion(Byte version)
            : base(new EbmlId(0x4286),version) 
        {
            if (IsValidInVersion(version) == false) 
                throw new ArgumentOutOfRangeException("Version is not valid.[1,4]");
        }

        /// <summary>
        /// 最小版本号
        /// </summary>
        public const Int32 MinVersion = 1;
        /// <summary>
        /// 最大版本号
        /// </summary>
        public const Int32 MaxVersion = 4;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public static Boolean IsValidInVersion(Int32 version)
        {
            if (version >= MinVersion && version <= MaxVersion) return true;
            return false;
        }
        /// <summary>
        /// 元素大小
        /// </summary>
        public override VInt GetElementSize() => new VInt(1);
        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public override bool IsContainer => false;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override UInt64 GetLength()
        {
            var eleSize = GetElementSize();
            return (UInt64)eleSize.Length + eleSize.Value + (UInt64)ElementId.Length;
        }
    }
}
