using System;
using System.Runtime.InteropServices;

namespace GroupHPixelCrypt.Model
{
    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("5B0D3235-4DBA-4D44-865E-8F1D0E4FD04D")]
    internal interface IMemoryBufferByteAccess : IDisposable
    {
        void GetBuffer(out IntPtr buffer, out uint capacity);
    }
}