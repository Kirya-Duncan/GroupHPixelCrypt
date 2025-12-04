using System;
using Windows.UI.Xaml;
using GroupHPixelCrypt.ViewModel;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace GroupHPixelCrypt.View
{
    /// <summary>
    ///     An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage
    {
        #region Constructors

        /// <summary>
        ///     The main page
        /// </summary>
        public MainPage()
        {
            this.InitializeComponent();
            
        }

        #endregion

        #region Methods

        private async void openSourceButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.OpenNewSourceFile();
        }

        private async void openMessageButton_Click(object ender, RoutedEventArgs e)
        {
            try
            {
                await this.xmlViewModel.OpenNewMessageFile();
            }
            catch (Exception exception)
            {
                this.ErrorPopup(exception.Message);
            }
            
        }

        private async void saveModifiedButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.SaveModifiedImage();
        }

        private async void openModifiedSourceButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.OpenNewEmbeddedSourceFile();
        }

        private async void saveMessageButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.SaveExtractedMessage();
        }

        private async void openTextMessageButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await this.xmlViewModel.EmbedTextFromFileAsync();
            }
            catch (Exception exception)
            {
                this.ErrorPopup(exception.Message);
            }

        }

        private async void ErrorPopup(string message)
        {
            var dialog = new Windows.UI.Xaml.Controls.ContentDialog
            {
                Title = "Error",
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }

        #endregion
    }
}