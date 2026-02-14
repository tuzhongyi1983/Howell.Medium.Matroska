using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Howell.Medium.Matroska.Ebmls
{

    /// <summary>
    /// Ebml的Ascii字符串对象
    /// </summary>
    public class EbmlDate : EbmlElement<DateTime>
    {
        /// <summary>
        /// 起始时间
        /// </summary>
        internal static readonly DateTime MilleniumStart = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);


        /// <summary>
        /// 
        /// </summary>
        public EbmlDate()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public EbmlDate(EbmlId id)
        {
            this.ElementId = id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        public EbmlDate(EbmlId id, DateTime value)
        {
            this.ElementId = id;
            this.Value = value;
            this.SetForceValueLength(8);
        }
        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public override bool IsContainer => false;
        /// <summary>
        /// 判断长度是否有效
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public override bool LengthValidate(Int64 length)
        {
            if (length != 8)
                return false;
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override UInt64 GetLength()
        {
            var eleSize = GetElementSize();
            return (UInt64)eleSize.Length + eleSize.Value + (UInt64)ElementId.Length;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override VInt GetElementSize()
        {
            return new VInt(8);
        }
        /// <summary>
        /// 写入元素
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Write(EbmlStream stream)
        {
            if (StartPosition == 0)
            {
                StartPosition = stream.Stream.Position;
            }
            Int32 l1 = stream.Write(this.ElementId);
            var size = this.GetElementSize();
            Int32 l2 = stream.Write(size);
            Int32 l3 = stream.Write(this.Value);
            return l1 + l2 + l3;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Read(EbmlStream stream)
        {
            EbmlId id; VInt size; DateTime value;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            Int32 l3 = stream.Read(out value);
            this.Value = value;
            return l1 + l2 + l3;
        }

    }
}
