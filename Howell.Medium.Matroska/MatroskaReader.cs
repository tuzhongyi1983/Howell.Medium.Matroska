using Howell.Medium.Matroska.Ebmls;
using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska
{
    /// <summary>
    /// 
    /// </summary>
    public class MatroskaReader : IDisposable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public MatroskaReader(EbmlStream stream)
        {
            this.Stream = stream;
        }
        /// <summary>
        /// 数据流
        /// </summary>
        public EbmlStream Stream { get; private set; }

        /// <summary>
        /// 销毁
        /// </summary>
        public void Dispose()
        {
            if(this.Stream != null)
            {
                this.Stream.Dispose();
                this.Stream = null;
            }
        }
        /// <summary>
        /// 读取下一个元素
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public Int32 ReadNext(out EbmlElement element)
        {
            EbmlId id;
            element = null;
            if (this.Stream.Stream.Length - this.Stream.Stream.Position < 4) return -1;
            var position = this.Stream.Stream.Position;
            Int32 idLength = this.Stream.Read(out id);
            if (idLength <= 0 || idLength > 4) throw new InvalidOperationException("Id length is out of range [1,4].");        
            element = DTDBase.CreateEbmlElement(id);
            if (element is EbmlMasterElement)
            {
                return (element as EbmlMasterElement).ReadAll(Stream);
            }
            else
            {
                return element.Read(this.Stream);
            }
        }

        private Stack<EbmlMasterElement> masterElements= new Stack<EbmlMasterElement>();
        private Int32 level = 0;
        /// <summary>
        /// 读取下一个元素
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public Int32 ReadSingleNext(out EbmlElement element)
        {
            EbmlId id;
            element = null;
            if (this.Stream.Stream.Length - this.Stream.Stream.Position < 4) return -1;
            var position = this.Stream.Stream.Position;
            Int32 idLength = this.Stream.Read(out id);
            if (idLength <= 0 || idLength > 4) throw new InvalidOperationException("Id length is out of range [1,4].");
            element = DTDBase.CreateEbmlElement(id);
            element.Level = level;
            Int32 result = 0;
            if (element is EbmlMasterElement)
            {
                element.StartPosition = this.Stream.Stream.Position - idLength;
                level++;
                result = (element as EbmlMasterElement).Read(Stream);                
                masterElements.Push(element as EbmlMasterElement);
            }
            else
            {
                result = element.Read(this.Stream);                
               
                while (masterElements.Count > 0)
                {
                    var parent = masterElements.Peek();
                    if (this.Stream.Stream.Position - parent.StartPosition >= (Int64)parent.GetLength())
                    {
                        level--;
                        masterElements.Pop();
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return result;
        }
    }
}
