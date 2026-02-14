using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// Track编码ID
    /// </summary>
    public  class CodecID
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        public CodecID(String id, String name) 
        {
            this.ID = id;
            this.Name = name; 
        }
        /// <summary>
        /// 编码ID
        /// </summary>
        public String ID { get; private set; }
        /// <summary>
        /// 编码名称
        /// </summary>
        public String Name { get; private set; }
    }
}
