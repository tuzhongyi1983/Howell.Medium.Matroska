using Howell.Medium.Matroska.Ebmls;
using NUnit.Framework;
using System;
using System.Text;

namespace MatroskaTest
{
    public class VIntTest
    {

        [Test]
        public void EncodeInt()
        {
            var int1 = VInt.FromEncoded(0x81);
            Assert.AreEqual(new VInt(1), int1);
            var int173 = VInt.FromEncoded(0x40AD);
            Assert.AreEqual(new VInt(173),int173);
            var int57163 = VInt.FromEncoded(0x20DF4B);
            Assert.AreEqual(new VInt(57163), int57163);
            var int105203743 = VInt.FromEncoded(0x010000000645481F);
            Assert.AreNotEqual(new VInt(105203743),int105203743);
            Assert.AreEqual(new VInt(0x645481F, 8),int105203743);
            Assert.IsTrue(new VInt(0x645481F, 8).GetEncodedValue() == int105203743.GetEncodedValue());
        }
        [Test]
        public void DecodeInt()
        {
            var int1 = new VInt(1);
            Assert.AreEqual(0x81, int1.GetEncodedValue());
            var int173 = new VInt(173);
            Assert.AreEqual(0x40AD, int173.GetEncodedValue());
            var int57163 = new VInt(57163);
            Assert.AreEqual(0x20DF4B, int57163.GetEncodedValue());
            var int105203743 = new VInt(105203743,8);
            Assert.AreEqual(0x010000000645481F, int105203743.GetEncodedValue());
        }

        [Test] 
        public void UTF8Decode()
        {
            byte[] utf8 = new byte[] { 0xE5, 0x88, 0x9B, 0xE7, 0xBA, 0xBF, 0xE4,
                0xBC, 0x81, 0xE5, 0x88, 0xAB, 0xE6, 0x97, 0xA0, 0xE9, 0x80, 0x89, 0xE6,
                0x8B, 0xA9, 0x0D, 0x0A, 0xE5, 0x85, 0xB3, 0xE9, 0x97, 0xAD, 0xE4, 0xBA,
                0x86, 0xE6, 0x89, 0x80, 0xE6, 0x9C, 0x89, 0xE4, 0xB8, 0xAD, 0xE5, 0xBF,
                0x83 };

            var str = Encoding.UTF8.GetString(utf8);
            Console.WriteLine(str);
        }
    }
}