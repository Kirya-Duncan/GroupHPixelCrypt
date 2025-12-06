using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

namespace GroupHPixelCrypt.ViewModel
{
    public class InverseVisibilityConverter : IValueConverter
    {
        #region Methods

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is Visibility visibilityValue)
            {
                var returnVal = Visibility.Visible;

                if (visibilityValue == Visibility.Visible)
                {
                    returnVal = Visibility.Collapsed;
                }

                return returnVal;
            }

            throw new ArgumentException("value must be a Visibility");
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return this.Convert(value, targetType, parameter, language);
        }

        #endregion
    }
}