using Howell.Medium.Matroska.Ebmls;
using NUnit.Framework;
using System;
using System.IO;

namespace MatroskaTest
{
    internal class DTDTest
    {
        [Test]
        public void Test()
        {
            EbmlId id = new EbmlId(0xE0);
            if (DTDBase.EbmlTypes.ContainsKey(id))
            {
                var type = DTDBase.EbmlTypes[id];
                Console.WriteLine($"{type.Id.Value.ToString("X")},{type.Name}");
                Console.WriteLine(DTDBase.EbmlTypes.Count);
            }
        }
    }
}
