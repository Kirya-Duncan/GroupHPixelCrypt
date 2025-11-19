using Windows.UI.Xaml;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace GroupHPixelCrypt.View
{
    /// <summary>
    ///     An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage
    {
        #region Constructors

        public MainPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        private async void openButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.OpenNewSourceFile();
        }

        private async void saveButton_Click(object sender, RoutedEventArgs e)
        {
            await this.xmlViewModel.SaveEmbeddedMessageFile();
        }

        #endregion
    }
}