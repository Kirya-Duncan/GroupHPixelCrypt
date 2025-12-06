using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;
using Windows.UI;
using Color = Windows.UI.Color;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Handles embedding hidden messages into image files
    /// </summary>
    public class HiddenMessageEmbedder
    {
        #region Data members
        private const int BitsInByte = 8;

        private const int ColorChanels = 3;
        //todo could this be renamed?
        private const int LeastSignificantBit = 7;

        private SoftwareBitmap source;
        private SoftwareBitmap message;
        private byte bitsPerColorChannel;
        private bool messageEncrypted;
        private MessageType messageType;

        #endregion

        #region Methods

        /// <summary>
        ///     Embeds the contents of messageBitmap into sourceBitmap
        /// </summary>
        /// <param name="sourceBitmap">The source content to embed into</param>
        /// <param name="messageContent">the content of the message</param>
        /// <param name="bitsPerClrChannel">The bits per color channel</param>
        /// <param name="encrypt">Will the message be encrypted</param>
        /// <param name="hiddenMessageType">The type of message to be embedded</param>
        /// 
        public bool EmbedHiddenMessage(SoftwareBitmap sourceBitmap, object messageContent,
            byte bitsPerClrChannel, bool encrypt, MessageType hiddenMessageType)
        {
            if (sourceBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                sourceBitmap = SoftwareBitmap.Convert(sourceBitmap, BitmapPixelFormat.Bgra8);
            }

            this.source = sourceBitmap;
            this.bitsPerColorChannel = bitsPerClrChannel;
            this.messageEncrypted = encrypt;
            this.messageType = hiddenMessageType;

            if (hiddenMessageType == MessageType.Image)
            {
                if (!(messageContent is SoftwareBitmap messageBitmap))
                {
                    throw new ArgumentException("Message content must be a SoftwareBitmap for image embedding.");
                }

                if (messageBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
                {
                    messageBitmap = SoftwareBitmap.Convert(messageBitmap, BitmapPixelFormat.Bgra8);
                }

                if (this.messageTooLarge(sourceBitmap, messageBitmap))
                {
                    return false;
                }

                this.message = messageBitmap;
                if (this.messageEncrypted)
                {
                    this.encryptMessage();
                }
                this.modifySourceBitmap();
            }
            else if (hiddenMessageType == MessageType.Text)
            {
                var text = messageContent as string;
               
                if (string.IsNullOrEmpty(text))
                {
                    throw new ArgumentException("Text content must be a non-empty string for text embedding.");
                }

                string filteredText = string.Concat(text.Where(char.IsLetter));
                string marker = HiddenMessageValues.SecretTextMessageMarker;
                int totalMessageLength = filteredText.Length + marker.Length;
                int totalBitsNeeded = totalMessageLength * BitsInByte;
                
                int totalPixels = sourceBitmap.PixelWidth * sourceBitmap.PixelHeight;
                // Calculate minimum bits per color channel required
                int minBitsPerChannel = (int)Math.Ceiling((double)totalBitsNeeded / (totalPixels * ColorChanels));
                
                if (bitsPerClrChannel < minBitsPerChannel)
                {
                    throw new ArgumentException(
                        $"Text message is too large to be embedded in source image. " +
                        $"You need at least {minBitsPerChannel} bits per color channel in the source image to embed this message."
                    );
                }
    
                this.embedTextMessage(filteredText);
            }

            return true;
        }
                
        private bool messageTooLarge(SoftwareBitmap sourceBitmap, SoftwareBitmap messageBitmap)
        {
            var sourceWidth = (uint)sourceBitmap.PixelWidth;
            var sourceHeight = (uint)sourceBitmap.PixelHeight;

            var messageWidth = (uint)messageBitmap.PixelWidth;
            var messageHeight = (uint)messageBitmap.PixelHeight;

            var widthTooLarge = messageWidth > sourceWidth;
            var heightTooLarge = messageHeight > sourceHeight;

            return widthTooLarge || heightTooLarge;
        }

        private void encryptMessage()
        {
            var sourceWidth = (uint)this.source.PixelWidth;
            var sourceHeight = (uint)this.source.PixelHeight;
            var messageWidth = (uint)this.message.PixelWidth;
            var messageHeight = (uint)this.message.PixelHeight;

            ByteMemoryManager.CopyPixelData(this.source, out var _, out var sourcePixels);
            ByteMemoryManager.CopyPixelData(this.message, out var messagePtr, out var messagePixels);

            var encryptedMessagePixels = new byte[sourcePixels.Length];
            messagePixels.CopyTo(encryptedMessagePixels, 0);

            for (var y = 0; y < sourceHeight; y++)
            {
                for (var x = 0; x < sourceWidth; x++)
                {
                    var encryptedPos = this.getEncryptedPosition(x, y, sourceWidth, sourceHeight);
                    var encryptedColor = HiddenMessageValues.White;
                    if (encryptedPos.X < messageWidth && encryptedPos.Y < messageHeight)
                    {
                        encryptedColor = ByteMemoryManager.GetPixelBgra8(messagePixels, encryptedPos.X, encryptedPos.Y, messageWidth,
                            messageHeight);
                    }
                    ByteMemoryManager.SetPixelBgra8(encryptedMessagePixels, x, y, encryptedColor, sourceWidth, sourceHeight);
                }
            }

            Marshal.Copy(encryptedMessagePixels, 0, messagePtr, encryptedMessagePixels.Length);
        }

        private Point getEncryptedPosition(int x, int y, uint width, uint height)
        {
            var halfWidth = (width / 2) - 1;
            var halfHeight = (height / 2) - 1;
            var isInLeftHalf = x <= halfWidth;
            var isInTopHalf = y <= halfHeight;

            var encryptedX = isInLeftHalf ? Math.Clamp((x + halfWidth), 0, width) : Math.Clamp((x - halfWidth), 0, width);
            var encryptedY = isInTopHalf ? Math.Clamp((y + halfHeight), 0, height) : Math.Clamp((y - halfHeight), 0, height);

            return new Point((int)encryptedX, (int)encryptedY);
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
            var encryptMask = this.messageEncrypted ? (byte)0x01 : (byte)0x00;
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
                sourcePixelColor.R &= 0xFE;
                sourcePixelColor.R |= encryptMask;
                sourcePixelColor.G = this.bitsPerColorChannel;
                sourcePixelColor.B &= 0xFE;
                sourcePixelColor.B |= imageMask;
            }
            else
            {
                var pixelIsWhite = messagePixelColor.Equals(HiddenMessageValues.White);
                var monochromeMask = pixelIsWhite ? (byte)0x01 : (byte)0x00;
                sourcePixelColor.B = (byte)((sourcePixelColor.B & 0xFE) | monochromeMask);
            }
            ByteMemoryManager.SetPixelBgra8(sourcePixels, x, y, sourcePixelColor, sourceWidth, sourceHeight);
        }

        // Add this method to embed text using LSB
        private void embedTextMessage(string message)
        {
            string marker = HiddenMessageValues.SecretTextMessageMarker;
            string fullMessage = message + marker;
            int width = this.source.PixelWidth;
            int height = this.source.PixelHeight;
            int totalPixels = width * height;
            int bitsPerChannel = this.bitsPerColorChannel;
            int channels = ColorChanels; // R, G, B

            int totalAvailableBits = totalPixels * channels * bitsPerChannel;
            int totalBitsNeeded = fullMessage.Length * 8;
            if (totalBitsNeeded > totalAvailableBits)
            {
                throw new ArgumentException("Image does not contain enough capacity for the message and marker.");
            }

            ByteMemoryManager.CopyPixelData(this.source, out var sourcePtr, out var sourcePixels);

            int bitIndex = 0;
            for (int i = 0; i < fullMessage.Length; i++)
            {
                byte ascii = (byte)fullMessage[i];
                for (int bit = 7; bit >= 0; bit--)
                {
                    int pixelNum = bitIndex / (channels * bitsPerChannel);
                    int channelNum = (bitIndex / bitsPerChannel) % channels;
                    int bitInChannel = bitIndex % bitsPerChannel;

                    int x = pixelNum % width;
                    int y = pixelNum / width;
                    if (y >= height) break;

                    var color = ByteMemoryManager.GetPixelBgra8(sourcePixels, x, y, (uint)width, (uint)height);

                    byte bitValue = (byte)((ascii >> bit) & 0x01);

                    switch (channelNum)
                    {
                        case 0: // R
                            color.R = (byte)((color.R & ~(1 << bitInChannel)) | (bitValue << bitInChannel));
                            break;
                        case 1: // G
                            color.G = (byte)((color.G & ~(1 << bitInChannel)) | (bitValue << bitInChannel));
                            break;
                        case 2: // B
                            color.B = (byte)((color.B & ~(1 << bitInChannel)) | (bitValue << bitInChannel));
                            break;
                    }

                    ByteMemoryManager.SetPixelBgra8(sourcePixels, x, y, color, (uint)width, (uint)height);
                    bitIndex++;
                }
            }

            Marshal.Copy(sourcePixels, 0, sourcePtr, sourcePixels.Length);
        }

        #endregion
    }
}