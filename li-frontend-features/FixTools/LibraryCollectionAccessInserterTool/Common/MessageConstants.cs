namespace LibraryCollectionAccessInserterTool.Common
{
    /// <summary>
    /// Message constants class
    /// </summary>
    public class MessageConstants
    {
        #region Constants

        /// <summary>
        /// The invalid argument
        /// </summary>
        public const string InvalidArgument = "Error: Argument supplied by the user is unrecognized or invalid or incomplete command line.";

        /// <summary>
        /// The general message
        /// </summary>
        public const string GeneralMessage = @"Following argument is mandatory.";

        /// <summary>
        /// The mandatory argument
        /// </summary>
        public const string MandatoryArgument = @"[filePath]";

        /// <summary>
        /// The supported file
        /// </summary>
        public const string SupportedFile = @"Supported file format:xlsx";

        /// <summary>
        /// The message to show the usage argument
        /// </summary>
        public const string ArgumentUsage = @"Usage: LibraryCollectionAccessInserterTool filePath=C:\LibraryCollectionAccessCodes.xlsx";

        #endregion
    }
}