using Howell.Medium.Matroska;
using Howell.Medium.Matroska.Ebmls;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace MatroskaTest
{
    public class ReaderTest
    {

        [Test]
        public void Test()
        {
            var fileStream = System.IO.File.Open("E:\\MKV视频文件\\gps.mkv", System.IO.FileMode.Open, System.IO.FileAccess.Read);
            using(var reader = new MatroskaReader(new Howell.Medium.Matroska.Ebmls.EbmlStream(fileStream)))
            {
                EbmlElement element = null;
                while(reader.ReadSingleNext(out element) > 0)
                {
                    var type = DTDBase.GetEbmlType(element.ElementId);
                    for(int i=0;i < element.Level; ++i)
                    {
                        Console.Write("");
                        
                    }
                    Console.WriteLine($"{element.ElementId},{type.Name}");
                }
            }
        }
    }
}
