using System;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Handles extracting hidden messages from image files
    /// </summary>
    public class HiddenMessageExtractor
    {
        #region Data members

        private bool isEncrypted;
        private byte bitsPerColorChannel = 8;
        private bool isImage;

        #endregion

        #region Methods

        /// <summary>
        ///     Extracts the hidden message from source if source contains one
        /// </summary>
        /// <param name="source">The image to extract a message from</param>
        /// <returns>True if the image contains a message otherwise false</returns>
        public bool ExtractHiddenMessage(SoftwareBitmap source)
        {
            if (source.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                source = SoftwareBitmap.Convert(source, BitmapPixelFormat.Bgra8);
            }

            var pixelWidth = (uint)source.PixelWidth;
            var pixelHeight = (uint)source.PixelHeight;

            ByteMemoryManager.CopyPixelData(source, out var sourcePtr, out var pixels);

            for (var y = 0; y < pixelHeight; y++)
            {
                for (var x = 0; x < pixelWidth; x++)
                {
                    var firstPixel = x == 0 && y == 0;
                    var secondPixel = x == 1 && y == 0;
                    var pixelColor = ByteMemoryManager.GetPixelBgra8(pixels, x, y, pixelWidth, pixelHeight);

                    if (firstPixel && !pixelColor.Equals(HiddenMessageValues.SecretMessageColor))
                    {
                        return false;
                    }

                    if (secondPixel)
                    {
                        this.isEncrypted = Convert.ToBoolean(pixelColor.R & 0x01);
                        this.bitsPerColorChannel = pixelColor.G;
                        this.isImage = !Convert.ToBoolean(pixelColor.B & 0x01);
                    }
                    else
                    {
                        var leastSigBitIsSet = Convert.ToBoolean(pixelColor.B & 0x01);
                        pixelColor = leastSigBitIsSet ? HiddenMessageValues.White : HiddenMessageValues.Black;
                    }

                    ByteMemoryManager.SetPixelBgra8(pixels, x, y, pixelColor, pixelWidth, pixelHeight);
                }
            }

            Marshal.Copy(pixels, 0, sourcePtr, pixels.Length);

            return true;
        }

        #endregion
    }
}