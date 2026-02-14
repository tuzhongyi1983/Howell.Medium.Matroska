using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 浮点数类型
    /// </summary>
    public class EbmlFloat : EbmlElement<Double>
    {
        /// <summary>
        /// 
        /// </summary>
        public EbmlFloat()
        {
            this.Value = 0;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public EbmlFloat(EbmlId id)
        {
            this.ElementId = id;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        public EbmlFloat(EbmlId id, Double value)
        {
            this.ElementId = id;
            this.Value = value;
            this.SetForceValueLength(4);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="valueLength"></param>
        public EbmlFloat(EbmlId id, Double value, Int32 valueLength)
        {
            this.ElementId = id;
            this.Value = value;
            this.SetForceValueLength(valueLength);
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
            if (length !=4  && length != 8)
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
            if (ForceValueLength.HasValue)
            {
                return new VInt((UInt64)ForceValueLength.Value);
            }
            return new VInt(4);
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
            Int32 l3 = stream.Write(this.Value, (int)size.Value);
            return l1 + l2 + l3;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Read(EbmlStream stream)
        {

            EbmlId id; VInt size; Double value;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            Int32 l3 = stream.Read(out value, (Int32)size.Value);
            this.SetForceValueLength((Int32)size.Value);
            this.Value = value;
            return l1 + l2 + l3;
        }
    }
}
