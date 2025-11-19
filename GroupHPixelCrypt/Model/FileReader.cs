using System;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;

namespace GroupHPixelCrypt.Model
{
    public class FileReader
    {
        #region Methods

        public async Task<StorageFile> SelectSourceImageFile()
        {
            var openPicker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.Thumbnail,
                SuggestedStartLocation = PickerLocationId.PicturesLibrary
            };
            openPicker.FileTypeFilter.Add(".png");
            openPicker.FileTypeFilter.Add(".bmp");

            var file = await openPicker.PickSingleFileAsync();
            return file;
        }

        public Color GetPixelBgra8(byte[] pixels, int x, int y, uint width, uint height)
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

        #endregion
    }
}