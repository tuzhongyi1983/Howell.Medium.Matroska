using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Howell.Medium.Matroska.Ebmls
{
    /// <summary>
    /// 
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    internal struct Union
    {
        [FieldOffset(0)]
        public UInt32 uival;
        [FieldOffset(0)]
        public float fval;

        [FieldOffset(0)]
        public UInt64 ulval;
        [FieldOffset(0)]
        public double dval;
    }
}
