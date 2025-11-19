using System;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;
using Windows.UI;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Byte Memory Manager class
    /// </summary>
    public class ByteMemoryManager
    {
        #region Methods

        /// <summary>
        ///     Copies the pixel data of the given source
        /// </summary>
        /// <param name="source">The source to retrieve pixel data for</param>
        /// <param name="dataPtr">The pointer to the data</param>
        /// <param name="pixels">The pixel collection</param>
        public static void CopyPixelData(SoftwareBitmap source, out IntPtr dataPtr, out byte[] pixels)
        {
            dataPtr = IntPtr.Zero;
            pixels = Array.Empty<byte>();

            using (var buffer = source.LockBuffer(BitmapBufferAccessMode.ReadWrite))
            using (var bufferReference = buffer.CreateReference() as IMemoryBufferByteAccess)
            {
                if (bufferReference != null)
                {
                    bufferReference.GetBuffer(out var data, out var capacity);

                    dataPtr = data;
                    pixels = new byte[capacity];
                    Marshal.Copy(data, pixels, 0, (int)capacity);
                }
            }
        }

        /// <summary>
        ///     Gets the color of the pixel at the given x and y
        /// </summary>
        /// <param name="pixels">The pixel collection</param>
        /// <param name="x">The x location</param>
        /// <param name="y">The y location</param>
        /// <param name="width">The maximum x value</param>
        /// <param name="height">The maximum y value</param>
        /// <returns>The color of the pixel at the given x and y in pixels</returns>
        /// <exception cref="ArgumentOutOfRangeException">Throws if x >= width or if y >= height</exception>
        public static Color GetPixelBgra8(byte[] pixels, int x, int y, uint width, uint height)
        {
            if (x >= width || y >= height)
            {
                throw new ArgumentOutOfRangeException();
            }

            var offset = (y * (int)width + x) * 4;
            var alpha = pixels[offset + 3];
            var r = pixels[offset + 2];
            var g = pixels[offset + 1];
            var b = pixels[offset];
            return Color.FromArgb(alpha, r, g, b);
        }

        /// <summary>
        ///     Sets the color of the pixel at the given x and y
        /// </summary>
        /// <param name="pixels">The pixel collection</param>
        /// <param name="x">The x location</param>
        /// <param name="y">The y location</param>
        /// <param name="color">The color to set the pixel to</param>
        /// <param name="width">The maximum x value</param>
        /// <param name="height">The maximum y value</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if x >= width or if y >= height</exception>
        public static void SetPixelBgra8(byte[] pixels, int x, int y, Color color, uint width, uint height)
        {
            if (x >= width || y >= height)
            {
                throw new ArgumentOutOfRangeException();
            }

            var offset = (y * (int)width + x) * 4;
            pixels[offset + 3] = color.A; // If not doing anything with alpha can skip this line
            pixels[offset + 2] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset] = color.B;
        }

        #endregion
    }
}