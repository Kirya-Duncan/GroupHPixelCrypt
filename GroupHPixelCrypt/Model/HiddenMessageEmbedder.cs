using System.Runtime.InteropServices;
using Windows.Graphics.Imaging;

namespace GroupHPixelCrypt.Model
{
    public class HiddenMessageEmbedder
    {
        #region Data members

        private readonly FileReader fileReader = new FileReader();
        private readonly FileWriter fileWriter = new FileWriter();

        #endregion

        #region Methods

        public void GiveImageRedTint(SoftwareBitmap softwareBitmap)
        {
            if (softwareBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8)
            {
                softwareBitmap = SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8);
            }

            var width = (uint)softwareBitmap.PixelWidth;
            var height = (uint)softwareBitmap.PixelHeight;

            using (var buffer = softwareBitmap.LockBuffer(BitmapBufferAccessMode.ReadWrite))
            using (var reference = buffer.CreateReference())
            {
                if (reference is IMemoryBufferByteAccess memoryBuffer)
                {
                    memoryBuffer.GetBuffer(out var data, out var capacity);

                    var pixels = new byte[capacity];
                    Marshal.Copy(data, pixels, 0, (int)capacity);

                    for (var y = 0; y < height; y++)
                    {
                        for (var x = 0; x < width; x++)
                        {
                            var pixelColor = this.fileReader.GetPixelBgra8(pixels, x, y, width, height);

                            pixelColor.R = 255;

                            this.fileWriter.SetPixelBgra8(pixels, x, y, pixelColor, width, height);
                        }
                    }

                    //// Modify red color channel by looping through all the pixels in the image without nested for loop
                    //int bytesPerPixel = 4;
                    //for (int i = 0; i < pixels.Length; i += bytesPerPixel)
                    //{
                    //    byte red = 255;
                    //    // Blue pixels[i + 0]
                    //    // Green pixels[i + 1]
                    //    pixels[i + 2] = red; // Red
                    //    // Alpha pixels[i + 3] 
                    //}

                    // Copy modified data back
                    Marshal.Copy(pixels, 0, data, (int)capacity);
                }
            }
        }

        #endregion
    }
}