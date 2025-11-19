using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;
using Windows.UI;

namespace GroupHPixelCrypt.Model
{
    public class HiddenMessageEmbedder
    {
        #region Data members

        private SoftwareBitmap source;
        private SoftwareBitmap message;
        private byte bitsPerColorChannel;
        private bool encryptMessage;
        private MessageType messageType;
        private readonly Color secretMessage = Color.FromArgb(255, 123, 123, 123);
        private readonly Color white = Color.FromArgb(255, 255, 255, 255);
        private readonly Color black = Color.FromArgb(255, 0, 0, 0);

        #endregion

        #region Methods

        public bool EmbedHiddenMessage(SoftwareBitmap source, SoftwareBitmap message, byte bitsPerColorChannel, bool encrypt, MessageType messageType)
        {
            if (source.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                source = SoftwareBitmap.Convert(source, BitmapPixelFormat.Bgra8);
            }

            if (message.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                message = SoftwareBitmap.Convert(message, BitmapPixelFormat.Bgra8);
            }

            if (this.messageTooLarge(source, message))
            {
                return false;
            }

            this.source = source;
            this.message = message;
            this.bitsPerColorChannel = bitsPerColorChannel;
            this.encryptMessage = encrypt;
            this.messageType = messageType;

            this.modifySourceBitmap();

            return true;
        }

        private bool messageTooLarge(SoftwareBitmap source, SoftwareBitmap message)
        {
            var sourceWidth = (uint)source.PixelWidth;
            var sourceHeight = (uint)source.PixelHeight;

            var messageWidth = (uint)message.PixelWidth;
            var messageHeight = (uint)message.PixelHeight;

            var widthTooLarge = messageWidth > sourceWidth;
            var heightTooLarge = messageHeight > sourceHeight;

            return widthTooLarge || heightTooLarge;
        }

        private void modifySourceBitmap()
        {
            var sourceWidth = (uint)this.source.PixelWidth;
            var sourceHeight = (uint)this.source.PixelHeight;

            this.copyPixelData(this.source, out var sourcePtr, out var sourcePixels);
            this.copyPixelData(this.message, out _, out var messagePixels);

            for (var y = 0; y < sourceHeight; y++)
            {
                for (var x = 0; x < sourceWidth; x++)
                {
                    this.modifySourcePixel(x, y, sourceWidth, sourceHeight, sourcePixels, messagePixels);
                }   
            }

            Marshal.Copy(sourcePixels, 0, sourcePtr, sourcePixels.Length);
        }

        private void modifySourcePixel(int x, int y, uint sourceWidth, uint sourceHeight, byte[] sourcePixels, byte[] messagePixels)
        {
            var messageWidth = (uint)this.message.PixelWidth;
            var messageHeight = (uint)this.message.PixelHeight;
            var encryptMask = this.encryptMessage ? (byte)0b_0000_0001 : (byte)0b_0000_0000;
            var imageMask = this.messageType == MessageType.Image ? (byte)0b_0000_0000 : (byte)0b_0000_0001;

            var isFirstPixel = x == 0 && y == 0;
            var isSecondPixel = x == 1 && y == 1;

            var sourcePixelColor = this.getPixelBgra8(sourcePixels, x, y, sourceWidth, sourceHeight);
            var messagePixelColor = this.black;
            if ((x < messageWidth) && (y < messageHeight))
            {
                messagePixelColor = this.getPixelBgra8(messagePixels, x, y, sourceWidth, sourceHeight);
            }

            if (isFirstPixel)
            {
                sourcePixelColor = this.secretMessage;
            }
            else if (isSecondPixel)
            {
                sourcePixelColor.R |= encryptMask;
                sourcePixelColor.G = this.bitsPerColorChannel;
                sourcePixelColor.B |= imageMask;
            }
            else
            {
                var pixelIsWhite = messagePixelColor.Equals(this.white);
                var monochromeMask = pixelIsWhite ? (byte)0b_1111_1111 : (byte)0b_1111_1110;
                sourcePixelColor.B &= monochromeMask;
            }

            this.setPixelBgra8(sourcePixels, x, y, sourcePixelColor, sourceWidth, sourceHeight);
        }

        private void copyPixelData(SoftwareBitmap source, out IntPtr dataPtr, out byte[] pixels)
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

        private Color getPixelBgra8(byte[] pixels, int x, int y, uint width, uint height)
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

        private void setPixelBgra8(byte[] pixels, int x, int y, Color color, uint width, uint height)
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