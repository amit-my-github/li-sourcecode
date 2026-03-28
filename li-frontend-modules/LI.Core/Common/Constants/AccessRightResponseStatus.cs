namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Access rights status class
    /// </summary>
    public static class AccessRightResponseStatus
    {
        /// <summary>
        /// The success
        /// </summary>
        public const string Success = "SUCCESS";

        /// <summary>
        /// The has deviation
        /// </summary>
        public const string AccessCodeDeviation = "ACCESS_CODE_DEVIATION";

        /// <summary>
        /// The no access
        /// </summary>
        public const string NoAccess = "NO_ACCESS";

        /// <summary>
        /// The error
        /// </summary>
        public const string Error = "ERROR";

        /// <summary>
        /// The invalid
        /// </summary>
        public const string Invalid = "INVALID";


        /// <summary>
        /// The import invalid isbn
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public const string ImportInvalidIsbn = "IMPORT_INVALID_ISBN";

        /// <summary>
        /// The invalid license
        /// </summary>
        public const string InvalidLicense = "INVALID_LICENSE";

        /// <summary>
        /// The un success
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un")]
        public const string UnSuccess = "UNSUCCESS";

    }
}