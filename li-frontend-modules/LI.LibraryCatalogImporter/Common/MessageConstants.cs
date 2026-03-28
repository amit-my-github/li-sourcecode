namespace LI.LibraryCatalogImporter.Common
{
    /// <summary>
    /// Message Constant Class.
    /// </summary>
    public static class MessageConstants
    {

        #region Member variables

        /// <summary>
        /// The invalid argument
        /// </summary>
        public const string InvalidArgument = "Error: Argument supplied by the user is unrecognized or invalid or incomplete command line.";

        /// <summary>
        /// The general message
        /// </summary>
        public const string GeneralMessage = @"Following arguments are mandatory.";

        /// <summary>
        /// The mandatory arguments
        /// </summary>
        public const string MandatoryArguments = @"[companyId] [mode] [importType] [filePath] [imageLookupPath] [pdfLookupPath]";

        /// <summary>
        /// The supported file
        /// </summary>
        public const string SupportedFile = @"Supported file format:xlsx";

        /// <summary>
        /// The message to show the usage argument
        /// </summary>
        public const string ArgumentUsage = @"Usage: LI.LibraryCatalogImporter [companyId=1 mode=readonly|process importType=bibis filePath=C:\CatalogImporter.xlsx imageLookupPath=C:\LibraryCatalogCoverImageLookup pdfLookupPath=C:\LibraryCatalogPdfLookup]";
        
        /// <summary>
        /// The user confirmation
        /// </summary>
        public const string UserConfirmation = @"Do you want to process catalog import for '@_@' company? Press Y to process, N for skip>";
        

        #endregion

    }
}