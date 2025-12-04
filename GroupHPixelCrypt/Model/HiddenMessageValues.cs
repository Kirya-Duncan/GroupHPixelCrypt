using System;
using Windows.UI;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Values used when embedding and extracting hidden messages
    /// </summary>
    public class HiddenMessageValues
    {
        #region Data members

        /// <summary>
        ///     The color used to show if an image contains a hidden message
        /// </summary>
        public static readonly Color SecretMessageColor = Color.FromArgb(255, 123, 123, 123);

        /// <summary>
        ///     White color
        /// </summary>
        public static readonly Color White = Color.FromArgb(255, 255, 255, 255);

        /// <summary>
        ///     Black color
        /// </summary>
        public static readonly Color Black = Color.FromArgb(255, 0, 0, 0);

        /// <summary>
        /// the marker that indicates the start and end of a secret text message
        /// </summary>
        public static readonly String SecretTextMessageMarker = "#-.-#";

        #endregion
    }
}