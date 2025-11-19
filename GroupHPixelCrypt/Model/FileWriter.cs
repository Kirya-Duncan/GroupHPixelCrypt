using System;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.UI;

namespace GroupHPixelCrypt.Model
{
    public class FileWriter
    {
        #region Methods

        public async Task SaveSoftwareBitmapToFile(SoftwareBitmap softwareBitmap, StorageFile outputFile)
        {
            using (var stream = await outputFile.OpenAsync(FileAccessMode.ReadWrite))
            {
                var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
                encoder.SetSoftwareBitmap(softwareBitmap);

                encoder.IsThumbnailGenerated = true;

                try
                {
                    await encoder.FlushAsync();
                }
                catch (Exception err)
                {
                    const int WINCODEC_ERR_UNSUPPORTEDOPERATION = unchecked((int)0x88982F81);
                    switch (err.HResult)
                    {
                        case WINCODEC_ERR_UNSUPPORTEDOPERATION:
                            // If the encoder does not support writing a thumbnail, then try again
                            // but disable thumbnail generation.
                            encoder.IsThumbnailGenerated = false;
                            break;
                        default:
                            throw;
                    }
                }

                if (!encoder.IsThumbnailGenerated)
                {
                    await encoder.FlushAsync();
                }
            }
        }

        public void SetPixelBgra8(byte[] pixels, int x, int y, Color color, uint width, uint height)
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