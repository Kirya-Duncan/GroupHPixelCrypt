using System;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Handles reading files
    /// </summary>
    public class FileReader
    {
        #region Methods

        /// <summary>
        ///     Opens a file picker to select an image file to load
        /// </summary>
        /// <returns>The selected file</returns>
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

        #endregion
    }
}