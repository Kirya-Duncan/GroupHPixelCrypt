using System;

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

using System.Text;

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
        private readonly ImageShuffler decrypter = new ImageShuffler();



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

            if (this.isEncrypted)
            {
                this.decrypter.shuffleImage(source, pixels.Length, pixelWidth, pixelHeight);
            }

            return true;

        }



        /// <summary>

        /// Extracts a hidden text message from the image using LSB of blue channel.

        /// </summary>

        /// <param name="source">The image to extract text from</param>

        /// <returns>The extracted text message</returns>

        public string ExtractHiddenText(SoftwareBitmap source)

        {

            if (source.BitmapPixelFormat != BitmapPixelFormat.Bgra8)

            {

                source = SoftwareBitmap.Convert(source, BitmapPixelFormat.Bgra8);

            }



            int width = source.PixelWidth;

            int height = source.PixelHeight;

            int totalPixels = width * height;



            ByteMemoryManager.CopyPixelData(source, out var sourcePtr, out var pixels);



            StringBuilder sb = new StringBuilder();

            int pixelIndex = 0;

            string marker = HiddenMessageValues.SecretTextMessageMarker;

            Queue<char> lastChars = new Queue<char>(marker.Length);



            while (pixelIndex + 8 <= totalPixels)

            {

                byte ascii = 0;

                for (int bit = 7; bit >= 0; bit--)

                {

                    int x = pixelIndex % width;

                    int y = pixelIndex / width;

                    var color = ByteMemoryManager.GetPixelBgra8(pixels, x, y, (uint)width, (uint)height);

                    byte bitValue = (byte)(color.B & 0x01);
                    ascii |= (byte)(bitValue << bit);
                    pixelIndex++;
                }

                char c = (char)ascii;
                sb.Append(c);


                // Track last N chars for marker detection
                lastChars.Enqueue(c);
                if (lastChars.Count > marker.Length)
                    lastChars.Dequeue();



                if (new string(lastChars.ToArray()) == marker)

                {

                    // Remove marker from result

                    return sb.ToString(0, sb.Length - marker.Length);

                }

            }

            // Marker not found, return what was extracted

            return sb.ToString();

        }

        /// <summary>
        ///     gets the message type hidden in the image
        /// </summary>
        /// <param name="source">the source image that you are trying to find the message type</param>
        /// <returns>the message type or null if message type is not hidden</returns>
        public MessageType? DetectMessageType(SoftwareBitmap source)

        {

            if (source.BitmapPixelFormat != BitmapPixelFormat.Bgra8)

                source = SoftwareBitmap.Convert(source, BitmapPixelFormat.Bgra8);



            if (source.PixelWidth < 2 || source.PixelHeight < 1)

                return null; // Not enough pixels for metadata



            ByteMemoryManager.CopyPixelData(source, out _, out var pixels);



            // Get the second pixel (x=1, y=0)

            var pixelColor = ByteMemoryManager.GetPixelBgra8(pixels, 1, 0, (uint)source.PixelWidth, (uint)source.PixelHeight);



            bool isText = (pixelColor.B & 0x01) == 1;

            Debug.WriteLine(pixelColor.ToString());
            var isText = (pixelColor.B & 0x01) == 1;
            return isText ? MessageType.Text : MessageType.Image;

        }

        #endregion

    }

}