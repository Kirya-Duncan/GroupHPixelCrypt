using System;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Handles writing to files
    /// </summary>
    public class FileWriter
    {
        #region Methods

        /// <summary>
        ///     Saves the given software bitmap to the given output file
        /// </summary>
        /// <param name="softwareBitmap">The content to write to file</param>
        /// <param name="outputFile">The file to write the content to</param>
        /// <returns>An async task</returns>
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

        #endregion
    }
}