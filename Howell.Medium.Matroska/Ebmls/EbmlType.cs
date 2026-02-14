using System;
using System.Collections.Generic;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 元素类型字典
    /// </summary>
    public class EbmlType
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="level"></param>
        /// <param name="elementType"></param>
        /// <param name="path"></param>
        /// <param name="parentId"></param>
        public EbmlType(EbmlId id, String name, Int32 level, EbmlElementType elementType, String path, EbmlId parentId)
            : this(id, name, level, elementType, path, parentId, null, null)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="level"></param>
        /// <param name="elementType"></param>
        /// <param name="path"></param>
        /// <param name="parentId"></param>
        /// <param name="mandatory"></param>
        /// <param name="multiple"></param>
        public EbmlType(EbmlId id, String name, Int32 level, EbmlElementType elementType, String path, EbmlId parentId,
            Boolean? mandatory, Boolean? multiple)
            : this(id, name, level, elementType, path,parentId, mandatory, multiple, null, null, null)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="level"></param>
        /// <param name="elementType"></param>
        /// <param name="path"></param>
        /// <param name="parentId"></param>
        /// <param name="mandatory"></param>
        /// <param name="multiple"></param>
        /// <param name="range"></param>
        /// <param name="defaultValue"></param>
        /// <param name="description"></param>
        public EbmlType(EbmlId id, String name, Int32 level, EbmlElementType elementType, String path, EbmlId parentId,
                Boolean? mandatory, Boolean? multiple, String range, String defaultValue, String description)
        {
            this.Id = id;
            this.Name = name;
            this.Level = level;
            this.ElementType = elementType;
            this.Path= path;
            this.ParentId = parentId;
            this.Mandatory = mandatory;
            this.Multiple = multiple;
            this.Range = range;
            this.DefaultValue = defaultValue;
            this.Description = description;
            this.IsGlobal = false;
        }
        /// <summary>
        /// 元素ID
        /// </summary>
        public EbmlId Id { get; private set; }
        /// <summary>
        /// 元素名称
        /// </summary>
        public String Name { get; private set; }
        /// <summary>
        /// 层级，从0开始，越大越下层
        /// </summary>
        public Int32 Level { get; private set; }
        /// <summary>
        /// 元素类型
        /// </summary>
        public EbmlElementType ElementType { get; private set; }
        /// <summary>
        /// 元素路径
        /// </summary>
        public String Path { get; private set; }
        /// <summary>
        /// 父元素Id
        /// </summary>
        public EbmlId ParentId { get; private set; }
        /// <summary>
        /// 必须项
        /// </summary>
        public Boolean? Mandatory { get; private set; }
        /// <summary>
        /// 多项
        /// </summary>
        public Boolean? Multiple { get; private set; }
        /// <summary>
        /// 范围
        /// </summary>
        public String Range { get; private set; }
        /// <summary>
        /// 默认数值
        /// </summary>
        public String DefaultValue { get; private set; }
        /// <summary>
        /// 描述
        /// </summary>
        public String Description { get; private set; }
        /// <summary>
        /// 是否为全局元素
        /// </summary>
        public Boolean IsGlobal {  get;  set; }
    }
    /// <summary>
    /// 元素类型
    /// </summary>
    public enum EbmlElementType
    {
        /// <summary>
		/// The signed integer
		/// </summary>
		SignedInteger,

        /// <summary>
        /// The unsigned integer
        /// </summary>
        UnsignedInteger,

        /// <summary>
        /// The floating point number
        /// </summary>
        Float,

        /// <summary>
        /// The character string in the ASCII encoding
        /// </summary>
        AsciiString,

        /// <summary>
        /// The character string in the Unicode encoding
        /// </summary>
        UnicodeString,

        /// <summary>
        /// The date
        /// </summary>
        Date,

        /// <summary>
        /// The binary data
        /// </summary>
        Binary,

        /// <summary>
        /// Contains other EBML sub-elements of the next lower level
        /// </summary>
        MasterElement,
        /// <summary>
        /// 
        /// </summary>
        None = -1
    }

    
}
