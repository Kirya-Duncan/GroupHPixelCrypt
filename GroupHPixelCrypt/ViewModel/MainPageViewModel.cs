using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using GroupHPixelCrypt.Model;

namespace GroupHPixelCrypt.ViewModel
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        #region Data members

        private SoftwareBitmap sourceBitmap;
        private SoftwareBitmap messageBitmap;
        private ImageSource sourceImage;
        private ImageSource messageImage;
        private ImageSource modifiedImage;
        private SoftwareBitmap modifiedSourceSoftwareBitmap;

        private readonly FileReader fileReader = new FileReader();
        private readonly FileWriter fileWriter = new FileWriter();
        private readonly HiddenMessageEmbedder hiddenMessageEmbedder = new HiddenMessageEmbedder();

        #endregion

        #region Properties

        /// <summary>
        ///     The source for the image that will store embedded contents
        /// </summary>
        public ImageSource SourceImage
        {
            get => this.sourceImage;
            private set
            {
                this.sourceImage = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The source for the image that will be embedded in another
        /// </summary>
        public ImageSource MessageImage
        {
            get => this.messageImage;
            private set
            {
                this.messageImage = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The source for the combination of the sourceImage and messageImage
        /// </summary>
        public ImageSource ModifiedImage
        {
            get => this.modifiedImage;
            private set
            {
                this.modifiedImage = value;
                this.OnPropertyChanged();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Fired when a property is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        ///     Opens an image file and uses its contents for source image
        /// </summary>
        /// <returns>A Task</returns>
        public async Task OpenNewSourceFile()
        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)
            {
                this.sourceBitmap = await this.ObtainSoftwareBitmap(imageFile);
                this.SourceImage = await this.updateImageSource(imageFile);
                await this.attemptEmbedMessageIntoSource();
            }
        }

        /// <summary>
        ///     Opens an image file and uses its contents for embedded image
        /// </summary>
        /// <returns>A Task</returns>
        public async Task OpenNewMessageFile()
        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)
            {
                this.messageBitmap = await this.ObtainSoftwareBitmap(imageFile);
                this.MessageImage = await this.updateImageSource(imageFile);
                await this.attemptEmbedMessageIntoSource();
            }
        }

        private async Task<ImageSource> updateImageSource(StorageFile imageFile)
        {
            if (imageFile != null)
            {
                var bitmapImage = await obtainBitmapImage(imageFile);
                return bitmapImage;
            }

            return null;
        }

        private static async Task<BitmapImage> obtainBitmapImage(StorageFile imageFile)
        {
            var inputStream = await imageFile.OpenReadAsync();
            var newImage = new BitmapImage();
            newImage.SetSource(inputStream);
            return newImage;
        }

        private async Task attemptEmbedMessageIntoSource()
        {
            if (this.SourceImage != null && this.MessageImage != null)
            {
                var bitsPerColorChannel = (byte)8;
                var encrypt = false;

                this.hiddenMessageEmbedder.EmbedHiddenMessage(this.sourceBitmap, this.messageBitmap, bitsPerColorChannel, false, MessageType.Image);
                this.modifiedSourceSoftwareBitmap = this.sourceBitmap;
                await this.updateModifiedImageSource(this.modifiedSourceSoftwareBitmap);
            }
        }

        public async Task<SoftwareBitmap> ObtainSoftwareBitmap(StorageFile imageFile)
        {
            SoftwareBitmap softwareBitmap;

            using (var stream = await imageFile.OpenAsync(FileAccessMode.Read))
            {
                var decoder = await BitmapDecoder.CreateAsync(stream);

                softwareBitmap = await decoder.GetSoftwareBitmapAsync();
            }

            return softwareBitmap;
        }

        private async Task updateModifiedImageSource(SoftwareBitmap softwareBitmap)
        {
            if (softwareBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8 ||
                softwareBitmap.BitmapAlphaMode == BitmapAlphaMode.Straight)
            {
                softwareBitmap = SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8,
                    BitmapAlphaMode.Premultiplied);
            }

            var bitmapSource = new SoftwareBitmapSource();
            await bitmapSource.SetBitmapAsync(softwareBitmap);
            this.ModifiedImage = bitmapSource;
        }

        /// <summary>
        ///     Saves the contents of the modified image source to a file of the user's choice
        /// </summary>
        /// <returns>A Task</returns>
        public async Task SaveModifiedImage()
        {
            var fileSavePicker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.PicturesLibrary,
                SuggestedFileName = "image"
            };
            fileSavePicker.FileTypeChoices.Add("PNG files", new List<string> { ".png" });
            var savefile = await fileSavePicker.PickSaveFileAsync();

            if (savefile != null)
            {
                await this.fileWriter.SaveSoftwareBitmapToFile(this.modifiedSourceSoftwareBitmap, savefile);
            }
        }

        #endregion
    }
}