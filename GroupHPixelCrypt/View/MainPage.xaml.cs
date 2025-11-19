using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Imaging;
using GroupHPixelCrypt.Model;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace GroupHPixelCrypt.View
{
    /// <summary>
    ///     An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        #region Data members

        private SoftwareBitmap modifiedSoftwareBitmap;

        #endregion

        #region Constructors

        public MainPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        private async void openButton_Click(object sender, RoutedEventArgs e)
        {
            var imageFile = await this.selectSourceImageFile();

            if (imageFile != null)
            {
                var bitmapImage = await this.obtainBitmapImage(imageFile);
                this.setImageControl(this.sourceImage, bitmapImage);

                var softwareBitmap = await this.obtainSoftwareBitmap(imageFile);
                this.giveImageRedTint(softwareBitmap);
                this.modifiedSoftwareBitmap = softwareBitmap;
                await this.setImageControl(this.targetImage, softwareBitmap);
            }
        }

        private void giveImageRedTint(SoftwareBitmap softwareBitmap)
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
                            var pixelColor = this.getPixelBgra8(pixels, x, y, width, height);

                            pixelColor.R = 255;

                            this.setPixelBgra8(pixels, x, y, pixelColor, width, height);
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

        private Color getPixelBgra8(byte[] pixels, int x, int y, uint width, uint height)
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

        private void setPixelBgra8(byte[] pixels, int x, int y, Color color, uint width, uint height)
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

        private async Task<SoftwareBitmap> obtainSoftwareBitmap(StorageFile imageFile)
        {
            SoftwareBitmap softwareBitmap;

            using (var stream = await imageFile.OpenAsync(FileAccessMode.Read))
            {
                var decoder = await BitmapDecoder.CreateAsync(stream);

                softwareBitmap = await decoder.GetSoftwareBitmapAsync();
            }

            return softwareBitmap;
        }

        private async Task<BitmapImage> obtainBitmapImage(StorageFile imageFile)
        {
            var inputstream = await imageFile.OpenReadAsync();
            var newImage = new BitmapImage();
            newImage.SetSource(inputstream);
            return newImage;
        }

        private async Task setImageControl(Image imageControl, SoftwareBitmap softwareBitmap)
        {
            if (softwareBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8 ||
                softwareBitmap.BitmapAlphaMode == BitmapAlphaMode.Straight)
            {
                softwareBitmap = SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8,
                    BitmapAlphaMode.Premultiplied);
            }

            var bitmapSource = new SoftwareBitmapSource();
            await bitmapSource.SetBitmapAsync(softwareBitmap);
            imageControl.Source = bitmapSource;
        }

        private void setImageControl(Image imageControl, BitmapImage bitmapImage)
        {
            imageControl.Source = bitmapImage;
        }

        private async Task<StorageFile> selectSourceImageFile()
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

        private async void saveButton_Click(object sender, RoutedEventArgs e)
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
                await this.saveSoftwareBitmapToFile(this.modifiedSoftwareBitmap, savefile);
            }
        }

        private async Task saveSoftwareBitmapToFile(SoftwareBitmap softwareBitmap, StorageFile outputFile)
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