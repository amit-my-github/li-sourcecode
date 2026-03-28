using System.IO;
using System.Linq;

namespace LI.Core.IO
{
    /// <summary>
    /// Path formatter class
    /// </summary>
    public static class PathFormatter
    {
        #region Methods
        /// <summary>
        /// Removes the invalid chars from path.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>Returns path after removing invalid chars from path</returns>
        public static string RemoveInvalidCharsFromPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }
            var invalidPathChars = Path.GetInvalidPathChars();
            return invalidPathChars.Aggregate(path, (current, ch) => current.Replace(ch.ToString(), string.Empty));
        }

        /// <summary>
        /// Removes the the invalid chars from file name.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>Returns file name after removing invalid chars from file name</returns>
        public static string RemoveInvalidCharsFromFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return string.Empty;
            }
            var invalidFileNameChars = Path.GetInvalidFileNameChars();
            return invalidFileNameChars.Aggregate(fileName, (current, ch) => current.Replace(ch.ToString(), string.Empty));
        }

        #endregion
    }
}
