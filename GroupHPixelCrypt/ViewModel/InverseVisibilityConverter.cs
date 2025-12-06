using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

namespace GroupHPixelCrypt.ViewModel
{
    /// <summary>
    /// converts a Visibility value to its inverse
    /// 
    /// </summary>
    public class InverseVisibilityConverter : IValueConverter
    {
        #region Methods

        /// <summary>
        /// converts a Visibility value to its inverse
        /// </summary>
        /// <param name="value">value to convert to </param>
        /// <param name="targetType">type it will convert to</param>
        /// <param name="parameter">param to go in to convert</param>
        /// <param name="language">what language it will confert</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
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