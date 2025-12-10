using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     shuffles image pixels
    /// </summary>
    public class ImageShuffler
    {
        #region Methods

        /// <summary>
        ///     shuffles the image pixels
        /// </summary>
        /// <param name="toShuffle">bitmap to shuffle</param>
        /// <param name="length">length of the shuffle</param>
        /// <param name="width">width to shuffle</param>
        /// <param name="height">height to shuffle</param>
        public void ShuffleImage(SoftwareBitmap toShuffle, int length, uint width, uint height)
        {
            var shuffleWidth = (uint)toShuffle.PixelWidth;
            var shuffleHeight = (uint)toShuffle.PixelHeight;

            ByteMemoryManager.CopyPixelData(toShuffle, out var messagePtr, out var messagePixels);

            var encryptedMessagePixels = new byte[length];
            messagePixels.CopyTo(encryptedMessagePixels, 0);

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var encryptedPos = getShuffledPosition(x, y, width, height);
                    var encryptedColor = HiddenMessageValues.White;
                    if (encryptedPos.X < shuffleWidth && encryptedPos.Y < shuffleHeight)
                    {
                        encryptedColor = ByteMemoryManager.GetPixelBgra8(messagePixels, encryptedPos.X, encryptedPos.Y,
                            shuffleWidth,
                            shuffleHeight);
                    }

                    ByteMemoryManager.SetPixelBgra8(encryptedMessagePixels, x, y, encryptedColor, width, height);
                }
            }

            Marshal.Copy(encryptedMessagePixels, 0, messagePtr, encryptedMessagePixels.Length);
        }

        private static Point getShuffledPosition(int x, int y, uint width, uint height)
        {
            var halfWidth = width / 2 - 1;
            var halfHeight = height / 2 - 1;
            var isInLeftHalf = x <= halfWidth;
            var isInTopHalf = y <= halfHeight;

            var encryptedX =
                isInLeftHalf ? Math.Clamp(x + halfWidth, 0, width) : Math.Clamp(x - halfWidth, 0, width);
            var encryptedY = isInTopHalf
                ? Math.Clamp(y + halfHeight, 0, height)
                : Math.Clamp(y - halfHeight, 0, height);

            return new Point((int)encryptedX, (int)encryptedY);
        }

        #endregion
    }
}