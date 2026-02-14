using Howell.DotNet.Extensions.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// Embl元素
    /// </summary>
    public abstract class EbmlElement
    {
        /// <summary>
        /// 
        /// </summary>
        public EbmlElement()
        {
        }
        /// <summary>
        /// 强制长度
        /// </summary>
        protected Int64? ForceValueLength = null;
        /// <summary>
        /// 长度的长度
        /// </summary>
        protected Int32? ForceSizeLength = null;
        /// <summary>
        /// 元素ID
        /// </summary>
        public virtual EbmlId ElementId { get; set; }
        /// <summary>
        /// 文件上的位置
        /// </summary>
        public virtual Int64 StartPosition { get; set; } = 0;
        /// <summary>
        /// 设置强制长度
        /// </summary>
        /// <param name="valueLength"></param>
        public virtual void SetForceValueLength(Int64 valueLength)
        {            
            if(LengthValidate(valueLength) == false) throw new ArgumentException(nameof(valueLength));
            if (valueLength == 0) this.ForceValueLength = null;
            else this.ForceValueLength = valueLength;
        }
        /// <summary>
        /// 判断长度是否合法
        /// </summary>
        /// <param name="valueLength"></param>
        /// <returns></returns>
        public abstract Boolean LengthValidate(Int64 valueLength);
        /// <summary>
        /// 元素大小
        /// </summary>
        public virtual VInt GetElementSize()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 获取名称
        /// </summary>
        /// <returns></returns>
        public virtual String GetElementName()
        {
            return DTDBase.GetEbmlType(this.ElementId).Name;
        }
        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public abstract Boolean IsContainer { get;  }
        /// <summary>
        /// 层级，从0开始
        /// </summary>
        public Int32 Level { get; set; }
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public virtual Int32 Write(EbmlStream stream)
        {
            throw new NotSupportedException();
        }
        /// <summary>
        /// 读取
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public virtual Int32 Read(EbmlStream stream)
        {
            throw new NotSupportedException();
        }
        /// <summary>
        /// 元素总长度
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public abstract UInt64 GetLength();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class EbmlElement<T> : EbmlElement
    {
        /// <summary>
        /// 数值
        /// </summary>
        public T Value { get; set; }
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
