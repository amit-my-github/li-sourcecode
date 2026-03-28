using System.Text;

namespace LI.Core.IO
{
    /// <summary>
    /// Compress file encoding class
    /// </summary>
    public class CompressFileEncoding : UTF8Encoding
    {
        /// <summary>
        /// When overridden in a derived class, encodes all the characters in the specified string into a sequence of bytes.
        /// </summary>
        /// <param name="s">The string containing the characters to encode.</param>
        /// <returns>
        /// A byte array containing the results of encoding the specified set of characters.
        /// </returns>
        public override byte[] GetBytes(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return new byte[] {};
            s = s.Replace("\\", "/");
            return base.GetBytes(s);
        }
    }
}
