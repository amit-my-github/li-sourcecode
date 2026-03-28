using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace LI.Core.Security.Cryptography
{
    /// <summary>
    /// Crypto service provider class
    /// </summary>
    public static class CryptoServiceProvider
    {
        #region Member variables
        
        /// <summary>
        /// The aes key
        /// </summary>
        private const string AESKey = "this@is@k!y%indiA#tip$giv@&132ss";
        
        /// <summary>
        /// The aes initialization vector
        /// </summary>
        private static readonly byte[] AESInitializationVector = { 0x11, 0x34, 0x56, 0x75, 0x90, 0xab, 0xcd, 0xef, 0x12, 0x34, 0x36, 0x55, 0x90, 0xcc, 0xcd, 0xef };
        
        /// <summary>
        /// The PBKDF hash separator
        /// </summary>
        private const char PbkdfHashSeparator = ':';

        /// <summary>
        /// The SHA512 key
        /// </summary>
        public const string SHA512Key = "Ffsgf#632JzXI@6f9DkvQ#ShJ";

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the SHA1 hash.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns hash.
        /// </returns>
        public static string GetSHA1Hash(string text)
        {
            //NOTE: This method is deprecated and will be removed in future. Don't use this method.
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            var bytes = Encoding.UTF8.GetBytes(text);
            byte[] hash;
            using (var sha = new SHA1Managed())
            {
                hash = sha.ComputeHash(bytes);
            }
            var result = new StringBuilder();
            int index;
            for (index = 0; index <= hash.Length - 1; index++)
            {
                var part = hash[index].ToString("X2", CultureInfo.InvariantCulture).PadLeft(2, Convert.ToChar("0", CultureInfo.InvariantCulture));
                result.Append(part);
            }
            return result.ToString();
        }

        /// <summary>
        /// Gets the SHA512 hash.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns SHA512 hash
        /// </returns>
        public static string GetSHA512Hash(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            var bytes = Encoding.UTF8.GetBytes(text);
            byte[] hash;
            using (var sha = new SHA512Managed())
            {
                hash = sha.ComputeHash(bytes);
            }
            var result = new StringBuilder();
            foreach (var x in hash)
            {
                result.Append(string.Format(CultureInfo.InvariantCulture, "{0:x2}", x));
            }
            return result.ToString();
        }

        /// <summary>
        /// Gets the salted SHA512 hash.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns SHA512 hash with salt
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ShJ")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Ffsgf")]
        public static string GetSaltedSHA512Hash(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? string.Empty : GetSHA512Hash(string.Concat(SHA512Key, text, SHA512Key));
        }

        /// <summary>
        /// Encrypt text using AES algorithm.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns encrypted text
        /// </returns>
        public static string EncryptAES(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            byte[] encrypted;
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(AESKey);
                aes.IV = AESInitializationVector;
                aes.Mode = CipherMode.CBC;
                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var memoryStream = new MemoryStream())
                {
                    var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
                    var streamWriter = new StreamWriter(cryptoStream);
                    streamWriter.Write(text);
                    streamWriter.Flush();
                    cryptoStream.FlushFinalBlock();
                    encrypted = memoryStream.ToArray();
                }
            }
            return Convert.ToBase64String(encrypted.ToArray());
        }

        /// <summary>
        /// Decrypts text using AES algorithm.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns decrypted text
        /// </returns>
        public static string DecryptAES(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            string decryptText;
            var input = Convert.FromBase64String(text);
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(AESKey);
                aes.IV = AESInitializationVector;
                aes.Mode = CipherMode.CBC;
                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var memoryStream = new MemoryStream(input))
                {
                    var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
                    var streamReader = new StreamReader(cryptoStream);
                    decryptText = streamReader.ReadToEnd();
                }
            }
            return decryptText;
        }

        /// <summary>
        /// Creates the PBKDF2 hash.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns PBKDF2 hash
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        public static string CreatePbkdf2Hash(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var salt = GetRandomSalt();
            var hash = GetPbkdf2V2(value, salt);
            return string.Format(CultureInfo.InvariantCulture, "v2{0}{1}{2}{3}", PbkdfHashSeparator, Convert.ToBase64String(salt), PbkdfHashSeparator, Convert.ToBase64String(hash));
        }

        /// <summary>
        /// Verifies the PBKDF2 hash.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns true if verified successfully; otherwise false;
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbkdf")]
        public static bool VerifyPbkdf2Hash(string value, string hash)
        {
            if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(hash)) return false;
            var status = false;
            var split = hash.Split(PbkdfHashSeparator);
            if (split.Length == 3)
            {
                var oldKey = Convert.FromBase64String(split[2]);
                var salt = Convert.FromBase64String(split[1]);
                var newKey = new byte[0];
                switch (split[0])
                {
                    case "v1":
                        newKey = GetPbkdf2(value, salt);
                        break;
                    case "v2":
                        newKey = GetPbkdf2V2(value, salt);
                        break;
                }
                status = newKey.Length > 0 && oldKey.Length == newKey.Length && newKey.SequenceEqual(oldKey);
            }
            return status;
        }

        /// <summary>
        /// Gets the random salt.
        /// </summary>
        /// <returns>
        /// Returns salt bytes
        /// </returns>
        private static byte[] GetRandomSalt()
        {
            var salt = new byte[32];
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                rngCsp.GetBytes(salt);
            }
            return salt;
        }

        /// <summary>
        /// Gets the PBKDF2.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="salt">The salt.</param>
        /// <returns>
        /// Returns bytes
        /// </returns>
        private static byte[] GetPbkdf2(string value, byte[] salt)
        {
            //Don't change IterationCount. Change will affect existing hash.
            using (var pbkdf2 = new Rfc2898DeriveBytes(value, salt))
            {
                pbkdf2.IterationCount = 3764;
                return pbkdf2.GetBytes(32);
            }
        }

        /// <summary>
        /// Gets the PBKDF2 v2.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="salt">The salt.</param>
        /// <returns>Returns bytes</returns>
        private static byte[] GetPbkdf2V2(string value, byte[] salt)
        {
            //Don't change IterationCount. Change will affect existing hash.
            using (var pbkdf2 = new Rfc2898DeriveBytes(value, salt, 12854, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }

        #endregion
    }
}
