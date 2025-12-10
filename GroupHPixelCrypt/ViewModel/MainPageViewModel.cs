using GroupHPixelCrypt.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using GroupHPixelCrypt.ViewModel.Commands;

namespace GroupHPixelCrypt.ViewModel

{
    /// <summary>
    ///     The viewmodel for the main page
    /// </summary>
    public class MainPageViewModel : INotifyPropertyChanged

    {
        #region Data members

        private Visibility embedItemsVisibility;
        private bool encryptMessage;
        private SoftwareBitmap sourceBitmap;

        private SoftwareBitmap messageBitmap;
        private SoftwareBitmap embeddedSourceBitmap;

        private SoftwareBitmap extractedMessageBitmap;
        private SoftwareBitmap modifiedSourceBitmap;
        private ImageSource sourceImage;

        private ImageSource messageImage;
        private ImageSource encryptedMessageImage;
        private ImageSource modifiedImage;

        private ImageSource embeddedSourceImage;

        private ImageSource extractedMessageImage;

        private readonly FileReader fileReader;
        private readonly FileWriter fileWriter;
        private readonly HiddenMessageEmbedder hiddenMessageEmbedder;
        private readonly HiddenMessageExtractor hiddenMessageExtractor;

        private string loadedText;

        //private string extractedText;

        #endregion

        #region Properties

        /// <summary>
        ///     loaded text from file to be embedded
        /// </summary>
        public string LoadedText

        {
            get => this.loadedText;
            set
            {
                this.loadedText = value;
                this.OnPropertyChanged();
            }
        }

        private string keyword;
        /// <summary>
        /// the keyword used for encrypting and decrypting text messages
        /// </summary>
        public string Keyword
        {
            get => this.keyword;
            set
            {
                // Only allow A-Z and a-z
                var filtered = value == null ? "" : new string(value.Where(char.IsLetter).ToArray());
                if (filtered != value)
                {
                    value = filtered;
                }

                this.keyword = value;
                this.OnPropertyChanged();
            }
        }

        private string extractedText;

        /// <summary>
        /// 
        /// </summary>
        public string ExtractedText

        {
            get => this.extractedText;
            set
            {
                this.extractedText = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The visibility of elements pertaining to embedding a new message
        /// </summary>
        public Visibility EmbedItemsVisibility
        {
            get => this.embedItemsVisibility;
            private set
            {
                this.embedItemsVisibility = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     If the message will be encrypted in the modified image
        /// </summary>
        public bool EncryptMessage
        {
            get => this.encryptMessage;
            set
            {
                this.encryptMessage = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The command to execute when an option is clicked
        /// </summary>
        public ICommand OptionClickedCommand { get; }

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
        ///     The source for the encrypted version of the message image
        /// </summary>
        public ImageSource EncryptedMessageImage
        {
            get => this.encryptedMessageImage;
            private set
            {
                this.encryptedMessageImage = value;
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

        /// <summary>
        ///     The source for an image loaded in with a hidden message already in it
        /// </summary>

        public ImageSource EmbeddedSourceImage

        {
            get => this.embeddedSourceImage;

            private set

            {
                this.embeddedSourceImage = value;

                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The source for the message extracted from another image
        /// </summary>

        public ImageSource ExtractedMessageImage

        {
            get => this.extractedMessageImage;

            private set

            {
                this.extractedMessageImage = value;

                this.OnPropertyChanged();
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// the view model for the main page
        /// </summary>
        public MainPageViewModel()
        {
            this.fileReader = new FileReader();
            this.fileWriter = new FileWriter();
            this.hiddenMessageEmbedder = new HiddenMessageEmbedder();
            this.hiddenMessageExtractor = new HiddenMessageExtractor();

            this.EmbedItemsVisibility = Visibility.Visible;
            this.OptionClickedCommand = new OptionCommand(this.OnOptionClicked);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Fired when a property is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnOptionClicked()
        {
            if (this.OptionClickedCommand is OptionCommand optionCommand && optionCommand.EmbedShouldBeVisible)
            {
                this.EmbedItemsVisibility = Visibility.Visible;
            }
            else
            {
                this.EmbedItemsVisibility = Visibility.Collapsed;
            }
        }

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
                this.sourceBitmap = await obtainSoftwareBitmap(imageFile);

                this.SourceImage = await updateImageSource(imageFile);

                await this.attemptEmbedMessageIntoSource();
            }
        }

        /// <summary>
        ///     Opens an image file and uses its contents for message image
        /// </summary>
        /// <returns>A Task</returns>
        public async Task OpenNewMessageFile()

        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)

            {
                this.messageBitmap = await obtainSoftwareBitmap(imageFile);

                this.MessageImage = await updateImageSource(imageFile);

                await this.attemptEmbedMessageIntoSource();
            }
        }

        /// <summary>
        ///     Opens an image file and uses its contents for embedded source image
        /// </summary>
        /// <returns>A Task</returns>
        public async Task OpenNewEmbeddedSourceFile()

        {
            var imageFile = await this.fileReader.SelectSourceImageFile();

            if (imageFile != null)

            {
                this.embeddedSourceBitmap = await obtainSoftwareBitmap(imageFile);

                this.EmbeddedSourceImage = await updateImageSource(imageFile);

                var messageType = this.hiddenMessageExtractor.DetectMessageType(this.embeddedSourceBitmap);
                Debug.WriteLine("Message type to extract is " + messageType);
                switch (messageType)
                {
                    case MessageType.Image:
                        await this.attemptExtractMessageFromSource();
                        break;
                    case MessageType.Text:
                        this.ExtractedText = this.hiddenMessageExtractor.ExtractHiddenText(this.embeddedSourceBitmap);

                        this.ExtractedText = VigenereCipher.Decrypt(this.ExtractedText, this.Keyword);

                        this.ExtractedMessageImage = null;
                        break;
                }
            }
        }

        private static async Task<SoftwareBitmap> obtainSoftwareBitmap(StorageFile imageFile)

        {
            SoftwareBitmap softwareBitmap;

            using (var stream = await imageFile.OpenAsync(FileAccessMode.Read))

            {
                var decoder = await BitmapDecoder.CreateAsync(stream);

                softwareBitmap = await decoder.GetSoftwareBitmapAsync();
            }

            return softwareBitmap;
        }

        private static async Task<ImageSource> updateImageSource(StorageFile imageFile)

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

                if (!this.hiddenMessageEmbedder.EmbedHiddenMessage(this.sourceBitmap, this.messageBitmap,
                        bitsPerColorChannel, this.EncryptMessage, MessageType.Image))
                {
                    this.MessageImage = null;

                    throw new InvalidOperationException("Message image is too large to be embedded in source image.");

                }

                

                this.hiddenMessageEmbedder.EmbedHiddenMessage(this.sourceBitmap, this.messageBitmap,

                    bitsPerColorChannel, false, MessageType.Image);

                this.modifiedSourceBitmap = this.sourceBitmap;

                this.ModifiedImage = await updateImageSource(this.modifiedSourceBitmap);



            }
        }

        private async Task attemptExtractMessageFromSource()

        {
            if (this.embeddedSourceImage != null)

            {
                this.hiddenMessageExtractor.ExtractHiddenMessage(this.embeddedSourceBitmap);
                this.extractedMessageBitmap = this.embeddedSourceBitmap;
                this.ExtractedMessageImage = await updateImageSource(this.extractedMessageBitmap);
            }
            else

            {
                this.hiddenMessageExtractor.ExtractHiddenText(this.embeddedSourceBitmap);
            }
        }

        private static async Task<ImageSource> updateImageSource(SoftwareBitmap softwareBitmap)
        {
            if (softwareBitmap.BitmapPixelFormat != BitmapPixelFormat.Bgra8 ||
                softwareBitmap.BitmapAlphaMode == BitmapAlphaMode.Straight)

            {
                softwareBitmap = SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8,
                    BitmapAlphaMode.Premultiplied);
            }

            var bitmapSource = new SoftwareBitmapSource();

            await bitmapSource.SetBitmapAsync(softwareBitmap);

            return bitmapSource;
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
                await this.fileWriter.SaveSoftwareBitmapToFile(this.modifiedSourceBitmap, savefile);
            }
        }

        /// <summary>

        ///     Saves the contents of the extracted message image to a file of the user's choice

        /// </summary>

        /// <returns>A Task</returns>

        public async Task SaveExtractedMessage()
        {
            var fileSavePicker = new FileSavePicker

            {
                SuggestedStartLocation = PickerLocationId.PicturesLibrary,

                SuggestedFileName = "message"
            };

            fileSavePicker.FileTypeChoices.Add("PNG files", new List<string> { ".png" });

            fileSavePicker.FileTypeChoices.Add("BMP files", new List<string> { ".bmp" });

            var savefile = await fileSavePicker.PickSaveFileAsync();

            if (savefile != null)

            {
                await this.fileWriter.SaveSoftwareBitmapToFile(this.extractedMessageBitmap, savefile);
            }
        }

        /// <summary>
        ///     embeds text loaded from a file into the source image
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<bool> EmbedTextFromFileAsync(int bitsPerColorChannel)
        {
            var picker = new FileOpenPicker();

            picker.FileTypeFilter.Add(".txt");

            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;

            var file = await picker.PickSingleFileAsync();
            if (file == null)

            {
                return false; // User cancelled
            }

            string text = await FileIO.ReadTextAsync(file);

            this.LoadedText = text; // Display in the view

            text =  VigenereCipher.Encrypt((this.Keyword) + this.LoadedText, this.Keyword);

            Debug.WriteLine("encrytped text =" + text);
            // Clear the message image so only text is shown

            this.MessageImage = null;



            if (this.sourceBitmap == null)

            {
                return false;
            }

            var encrypt = !string.IsNullOrWhiteSpace(this.Keyword);
            Debug.WriteLine("encrypt is " + encrypt);



            var success = this.hiddenMessageEmbedder.EmbedHiddenMessage(this.sourceBitmap, text, (byte)bitsPerColorChannel, encrypt, MessageType.Text);

            if (success)
            {
                this.modifiedSourceBitmap = this.sourceBitmap;
                this.ModifiedImage = await updateImageSource(this.modifiedSourceBitmap);
            }

           
            this.LoadedText = text;

            this.MessageImage = null;

            return false;
        }

        #endregion
    }
}