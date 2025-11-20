using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Handles embedding hidden messages into image files
    /// </summary>
    public class HiddenMessageEmbedder
    {
        #region Data members

        private SoftwareBitmap source;
        private SoftwareBitmap message;
        private byte bitsPerColorChannel;
        private bool encryptMessage;
        private MessageType messageType;

        #endregion

        #region Methods

        /// <summary>
        ///     Embeds the contents of messageBitmap into sourceBitmap
        /// </summary>
        /// <param name="sourceBitmap">The source content to embed into</param>
        /// <param name="messageBitmap">The content to embed into source</param>
        /// <param name="bitsPerClrChannel">The bits per color channel</param>
        /// <param name="encrypt">Will the message be encrypted</param>
        /// <param name="messageT">The type of message to be embedded</param>
        /// <returns></returns>
        public bool EmbedHiddenMessage(SoftwareBitmap sourceBitmap, SoftwareBitmap messageBitmap,
            byte bitsPerClrChannel,
            bool encrypt, MessageType messageT)
        {
            if (sourceBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                sourceBitmap = SoftwareBitmap.Convert(sourceBitmap, BitmapPixelFormat.Bgra8);
            }

            if (messageBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                messageBitmap = SoftwareBitmap.Convert(messageBitmap, BitmapPixelFormat.Bgra8);
            }

            if (this.MessageTooLarge(sourceBitmap, messageBitmap))
            {
                return false;
            }

            this.source = sourceBitmap;
            this.message = messageBitmap;
            this.bitsPerColorChannel = bitsPerClrChannel;
            this.encryptMessage = encrypt;
            this.messageType = messageT;

            this.modifySourceBitmap();

            return true;
        }

        /// <summary>
        /// returns true if the hidden message is too large to be put into the source image bitmap
        /// </summary>
        /// <param name="sourceBitmap">the starting image bitmap</param>
        /// <param name="messageBitmap"> the message to be hidden bitMap</param>
        /// <returns></returns>
        public bool MessageTooLarge(SoftwareBitmap sourceBitmap, SoftwareBitmap messageBitmap)
        {
            var sourceWidth = (uint)sourceBitmap.PixelWidth;
            var sourceHeight = (uint)sourceBitmap.PixelHeight;

            var messageWidth = (uint)messageBitmap.PixelWidth;
            var messageHeight = (uint)messageBitmap.PixelHeight;

            var widthTooLarge = messageWidth > sourceWidth;
            var heightTooLarge = messageHeight > sourceHeight;

            return widthTooLarge || heightTooLarge;
        }

        private void modifySourceBitmap()
        {
            var sourceWidth = (uint)this.source.PixelWidth;
            var sourceHeight = (uint)this.source.PixelHeight;

            ByteMemoryManager.CopyPixelData(this.source, out var sourcePtr, out var sourcePixels);
            ByteMemoryManager.CopyPixelData(this.message, out _, out var messagePixels);

            for (var y = 0; y < sourceHeight; y++)
            {
                for (var x = 0; x < sourceWidth; x++)
                {
                    this.modifySourcePixel(x, y, sourceWidth, sourceHeight, sourcePixels, messagePixels);
                }
            }

            Marshal.Copy(sourcePixels, 0, sourcePtr, sourcePixels.Length);
        }

        private void modifySourcePixel(int x, int y, uint sourceWidth, uint sourceHeight, byte[] sourcePixels,
            byte[] messagePixels)
        {
            var messageWidth = (uint)this.message.PixelWidth;
            var messageHeight = (uint)this.message.PixelHeight;
            var encryptMask = this.encryptMessage ? (byte)0x01 : (byte)0x00;
            var imageMask = this.messageType == MessageType.Image ? (byte)0x00 : (byte)0x01;

            var isFirstPixel = x == 0 && y == 0;
            var isSecondPixel = x == 1 && y == 0;

            var sourcePixelColor = ByteMemoryManager.GetPixelBgra8(sourcePixels, x, y, sourceWidth, sourceHeight);
            var messagePixelColor = HiddenMessageValues.Black;
            if (x < messageWidth && y < messageHeight)
            {
                messagePixelColor = ByteMemoryManager.GetPixelBgra8(messagePixels, x, y, messageWidth, messageHeight);
            }

            if (isFirstPixel)
            {
                sourcePixelColor = HiddenMessageValues.SecretMessageColor;
            }
            else if (isSecondPixel)
            {
                sourcePixelColor.R |= encryptMask;
                sourcePixelColor.G = this.bitsPerColorChannel;
                sourcePixelColor.B |= imageMask;
            }
            else
            {
                var pixelIsWhite = messagePixelColor.Equals(HiddenMessageValues.White);
                var monochromeMask = pixelIsWhite ? (byte)0x01 : (byte)0x00;
                sourcePixelColor.B |= monochromeMask;
            }

            ByteMemoryManager.SetPixelBgra8(sourcePixels, x, y, sourcePixelColor, sourceWidth, sourceHeight);
        }

        #endregion
    }
}