using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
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

        private ImageSource sourceImage;
        private ImageSource embeddedImage;
        private ImageSource modifiedImage;

        private SoftwareBitmap modifiedSourceSoftwareBitmap;
        private readonly FileReader fileReader = new FileReader();
        private readonly FileWriter fileWriter = new FileWriter();
        private readonly HiddenMessageEmbedder hiddenMessageEmbedder = new HiddenMessageEmbedder();

        #endregion

        #region Properties

        public ImageSource SourceImage
        {
            get => this.sourceImage;
            private set
            {
                this.sourceImage = value;
                this.OnPropertyChanged();
            }
        }

        public ImageSource EmbeddedImage
        {
            get => this.embeddedImage;
            private set
            {
                this.embeddedImage = value;
                this.OnPropertyChanged();
            }
        }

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

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            Debug.WriteLine($"{propertyName} has been changed");
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task OpenNewSourceFile()
        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)
            {
                var bitmapImage = await this.ObtainBitmapImage(imageFile);
                this.SourceImage = bitmapImage;

                //var softwareBitmap = await this.ObtainSoftwareBitmap(imageFile);
                //this.hiddenMessageEmbedder.GiveImageRedTint(softwareBitmap);
                //this.modifiedSourceSoftwareBitmap = softwareBitmap;
                //await this.updateEmbeddedImageSource(softwareBitmap);
            }
        }

        public async Task OpenNewMessageFile()
        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)
            {
                var bitmapImage = await this.ObtainBitmapImage(imageFile);
                this.EmbeddedImage = bitmapImage;
            }
        }

        public async Task<BitmapImage> ObtainBitmapImage(StorageFile imageFile)
        {
            var inputStream = await imageFile.OpenReadAsync();
            var newImage = new BitmapImage();
            newImage.SetSource(inputStream);
            return newImage;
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

        private async Task updateEmbeddedImageSource(SoftwareBitmap softwareBitmap)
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