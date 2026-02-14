using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Howell.NetSdk.Medium.Mpeg4
{
    /// <summary>
    /// H265视频编码扩展函数
    /// </summary>
    public static  class H265Extensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Byte [] RemoveNalu000003(this Byte [] data)
        {
            //当然，用起始码定位NALU边界存在一个问题，即NALU中可能存在与起始码相同的数据。为了防止这个问题，在构建NALU时，需要将数据中的0x000000,0x000001,0x000002,0x000003中插入防竞争字节（Emulation Prevention Bytes)0x03，使其变为：
            //0x000000 = 0x0000 03 00
            //0x000001 = 0x0000 03 01
            //0x000002 = 0x0000 03 02
            //0x000003 = 0x0000 03 03
            //解码器在检测到0x000003时，将0x03抛弃，恢复原始数据。

            List<Byte> result = new List<byte>();
            Int32 b1 = 255, b2 = 255, b3 = 255;
            for(int i =0;i < data.Length;++i)
            {
                b1 = b2;
                b2 = b3;
                b3 = data[i];
                if(b1 == 0 && b2 == 0 && b3 == 3)
                {
                    continue;
                }
                result.Add(data[i]);
            }
            return result.ToArray();
        }

    }
}
