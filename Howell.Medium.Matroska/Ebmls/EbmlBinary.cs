using System;
using System.Collections.Generic;
using System.Core;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{


    /// <summary>
    /// Ebml的Ascii字符串对象
    /// </summary>
    public class EbmlBinary : EbmlElement<Byte[]>
    {

        /// <summary>
        /// 
        /// </summary>
        public EbmlBinary()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public EbmlBinary(EbmlId id)
        {
            this.ElementId = id;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        public EbmlBinary(EbmlId id, Byte[] value)
        {
            this.ElementId = id;
            this.Value = value;
            SetForceValueLength(value.Length);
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
            if (length < 0)
                return false;
            return true;
        }
        /// <summary>
        /// 设置强制长度
        /// </summary>
        /// <param name="length"></param>
        /// <param name="sizeLength"></param>
        public virtual void SetForceValueLength(Int64 length, Int32 sizeLength)
        {
            if (LengthValidate(length) == false) throw new ArgumentException(nameof(length));

            if (sizeLength <= 0 || sizeLength > 8) throw new ArgumentException(nameof(sizeLength));
            if (length == 0)
            {
                this.ForceValueLength = null;
            }
            else
            {
                this.ForceValueLength = length;
            }
            if (sizeLength == 0)
            {
                this.ForceSizeLength = null;
            }
            else
            {
                this.ForceSizeLength = sizeLength;
            }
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
                if (ForceSizeLength.HasValue == false)
                {
                    return new VInt((UInt64)ForceValueLength.Value);
                }
                else
                {
                    return new VInt((UInt64)ForceValueLength.Value, ForceSizeLength.Value);
                }
            }
            else
            {
                UInt64 length = (UInt64)(this.Value?.Length ?? 0);
                if (ForceSizeLength.HasValue == false)
                {
                    return new VInt(length);
                }
                else
                {
                    return new VInt(length, ForceSizeLength.Value);
                }
            }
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
            Int32 l3 = 0;
            if (this.Value.HasValue())
            {
                stream.Write(this.Value, 0, (Int32)size.Value);
            }
            return l1 + l2 + l3;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override int Read(EbmlStream stream)
        {
            EbmlId id; VInt size;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            Byte[] buffer = new byte[size.Value];

            Int32 l3 = stream.Read(buffer,0, (Int32)size.Value);
            this.SetForceValueLength((Int32)size.Value);
            this.Value = buffer;
            return l1 + l2 + l3;
        }

    }
}
