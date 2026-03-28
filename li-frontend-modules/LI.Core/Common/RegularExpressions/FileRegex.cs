namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// File regex class
    /// </summary>
    public static class FileRegex
    {
        /// <summary>
        /// The image files
        /// </summary>
        public const string ImageFiles = @"([a-zA-Z0-9\s_\\.\-:])+(.png|.jpg|.gif)$";

        /// <summary>
        /// The allowed internal content files
        /// </summary>
        public const string AllowedInternalContentFiles = @"([a-zA-Z0-9\s_\\.\-:])+(\.pdf|\.docx)$";

        /// <summary>
        /// The valid file name
        /// </summary>
        public const string ValidFileName = @"[^\p{L}0-9\.\-\s]+";
    }
}
