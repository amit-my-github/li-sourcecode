using System.IO;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Stream extensions class
    /// </summary>
    public static class StreamExtensions
    {
        #region Methods

        /// <summary>
        /// To the byte array.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>
        /// Returns Byte[]
        /// </returns>
        public static byte[] ToByteArray(this Stream input)
        {
            using (var ms = new MemoryStream())
            {
                if (input == null) return new byte[0];
                input.CopyTo(ms);
                return ms.ToArray();
            }
        }

        #endregion
    }
}
