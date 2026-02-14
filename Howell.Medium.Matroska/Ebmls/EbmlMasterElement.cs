using Howell.DotNet.Extensions.GB;
using System;
using System.Collections.Generic;
using System.Core;
using System.IO;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 
    /// </summary>
    public class EbmlMasterElement : EbmlElement
    {
        /// <summary>
        /// 
        /// </summary>
        public EbmlMasterElement()
        {
            this.Children = new List<EbmlElement>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public EbmlMasterElement(EbmlId id)
        {
            this.ElementId = id;
            this.Children = new List<EbmlElement>();
        }
        /// <summary>
        /// 子元素
        /// </summary>
        public List<EbmlElement> Children { get; protected set; }
        /// <summary>
        /// 保留时标，单位：ms
        /// </summary>
        public UInt64 Timestamp { get; set; }
        /// <summary>
        /// 第一个音频时标
        /// </summary>
        public UInt64? AudoTimestamp { get; set; } = null;
        /// <summary>
        /// 是否为容器元素
        /// </summary>
        public override bool IsContainer => true;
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
                UInt64 length = 0;
                foreach (var item in this.Children)
                {
                    length += item.GetLength();
                }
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
        public override Int32 Write(EbmlStream stream)
        {
            if(StartPosition == 0)
            {
                StartPosition = stream.Stream.Position;
            }
            Int32 l1 = stream.Write(this.ElementId);
            var size = this.GetElementSize();
            Int32 l2 = stream.Write(size);
            return l1 + l2;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public override Int32 Read(EbmlStream stream)
        {
            EbmlId id; VInt size;
            Int32 l1 = 0;
            if (this.ElementId == null)
            {
                l1 = stream.Read(out id);
                this.ElementId = id;
            }
            Int32 l2 = stream.Read(out size);
            this.SetForceValueLength((Int32)size.Value);
            return l1 + l2;
        }
        /// <summary>
        /// 写入自身和全部子元素
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public virtual Int32 WriteAll(EbmlStream stream)
        {
            Int32 length = 0;
            length += this.Write(stream);
            if (this.Children.HasValue())
            {
                foreach (var item in this.Children)
                {
                    if (item.IsContainer == true)
                    {
                        length += (item as EbmlMasterElement).WriteAll(stream);
                    }
                    else
                    {
                        length += item.Write(stream);
                    }
                }
            }
            return length;
        }
        /// <summary>
        ///  读取全部数据
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public virtual Int32 ReadAll(EbmlStream stream)
        {
            Int32 length = 0;
            Int64 start = (this.ElementId == null)?stream.Stream.Position: stream.Stream.Position - this.ElementId.Length;
            
            length += this.Read(stream);
            Int64 totalLength = (Int64)this.GetLength();
            while(stream.Stream.Position - start < totalLength)
            {
                EbmlId id;
                Int32 idLength = stream.Read(out id);
                if (idLength <= 0 || idLength > 4) throw new InvalidOperationException("Id length is out of range [1,4].");
                var element = DTDBase.CreateEbmlElement(id);
                this.Children.Add(element);
                if (element is EbmlMasterElement)
                {
                    (element as EbmlMasterElement).ReadAll(stream);
                }
                else
                {
                    element.Read(stream);
                }
            }
            return (Int32)(stream.Stream.Position - start);
        }
    }
}
