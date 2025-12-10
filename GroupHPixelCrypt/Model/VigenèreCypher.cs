using System;
using System.Linq;
using System.Text;

namespace GroupHPixelCrypt.Model
{
    /// <summary>
    ///     Static class for Vigenère cipher encryption and decryption.
    /// </summary>
    public static class VigenereCipher
    {
        #region Data members

        private const int CountEnglishLetters = 26;

        #endregion

        #region Methods

        /// <summary>
        ///     Encrypts the given plain text using the Vigenère cipher and keyword.
        ///     Only letters are included in the output; all other characters (including spaces) are skipped.
        /// </summary>
        public static string Encrypt(string plainText, string keyword)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                throw new ArgumentException("Plain text must not be empty.");
            }

            if (string.IsNullOrEmpty(keyword))
            {
                throw new ArgumentException("Keyword must not be empty.");
            }

            var keyLen = keyword.Count(char.IsLetter);
            if (keyLen == 0)
            {
                throw new ArgumentException("Keyword must contain at least one letter.");
            }

            var encrypted = new StringBuilder();
            var keyIndex = 0;
            var filteredKeyword = new string(keyword.Where(char.IsLetter).ToArray());

            foreach (var c in plainText)
            {
                if (char.IsLetter(c))
                {
                    var k = filteredKeyword[keyIndex % filteredKeyword.Length];
                    var shift = char.ToUpper(k) - 'A';

                    if (char.IsUpper(c))
                    {
                        encrypted.Append((char)((c - 'A' + shift) % CountEnglishLetters + 'A'));
                    }
                    else
                    {
                        encrypted.Append((char)((c - 'a' + shift) % CountEnglishLetters + 'a'));
                    }

                    keyIndex++;
                }
            }

            return encrypted.ToString();
        }

        /// <summary>
        ///     Decrypts the given cipher text using the Vigenère cipher and keyword.
        ///     Only letters are included in the output; all other characters (including spaces) are skipped.
        /// </summary>
        public static string Decrypt(string cipherText, string keyword)
        {
            if (string.IsNullOrEmpty(cipherText))
            {
                throw new ArgumentException("Cipher text must not be empty.");
            }

            if (string.IsNullOrEmpty(keyword))
            {
                throw new ArgumentException("Keyword must not be empty.");
            }

            var keyLen = keyword.Count(char.IsLetter);
            if (keyLen == 0)
            {
                throw new ArgumentException("Keyword must contain at least one letter.");
            }

            var decrypted = new StringBuilder();
            var keyIndex = 0;
            var filteredKeyword = new string(keyword.Where(char.IsLetter).ToArray());

            foreach (var c in cipherText)
            {
                if (char.IsLetter(c))
                {
                    var k = filteredKeyword[keyIndex % filteredKeyword.Length];
                    var shift = char.ToUpper(k) - 'A';

                    if (char.IsUpper(c))
                    {
                        decrypted.Append((char)((c - 'A' - shift + CountEnglishLetters) % CountEnglishLetters + 'A'));
                    }
                    else
                    {
                        decrypted.Append((char)((c - 'a' - shift + CountEnglishLetters) % CountEnglishLetters + 'a'));
                    }

                    keyIndex++;
                }
            }

            return decrypted.ToString();
        }

        #endregion
    }
}