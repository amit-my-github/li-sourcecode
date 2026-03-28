using LI.LibraryCatalogImporter.Common;
using System;
using System.Globalization;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Command Line Parser Class.
    /// </summary>
    public class CommandLineParser : ICommandLineParser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        public string ImportFilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of the import.
        /// </summary>
        /// <value>
        /// The type of the import.
        /// </value>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the image lookup path.
        /// </summary>
        /// <value>
        /// The image lookup path.
        /// </value>
        public string ImageLookupPath { get; set; }

        /// <summary>
        /// Gets or sets the PDF lookup path.
        /// </summary>
        /// <value>
        /// The PDF lookup path.
        /// </value>
        public string PdfLookupPath { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true if all mandatory command line parameters are valid, otherwise show message.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        public bool Parse(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                Console.WriteLine(MessageConstants.InvalidArgument);
                return false;
            }
            foreach (var arg in args)
            {
                if (arg.StartsWith(CommandLineArguments.CompanyId, StringComparison.OrdinalIgnoreCase))
                {
                    CompanyId = GetCompanyId(arg);
                }
                else if (arg.StartsWith(CommandLineArguments.ImportFilePath, StringComparison.OrdinalIgnoreCase))
                {
                    ImportFilePath = GetFilePath(arg);
                }
                else if (arg.StartsWith(CommandLineArguments.Mode, StringComparison.OrdinalIgnoreCase))
                {
                    Mode = GetCommandArgument(arg);
                }
                else if (arg.StartsWith(CommandLineArguments.ImportType, StringComparison.OrdinalIgnoreCase))
                {
                    ImportType = GetCommandArgument(arg);
                }
                else if (arg.StartsWith(CommandLineArguments.ImageLookupPath, StringComparison.OrdinalIgnoreCase))
                {
                   var  lookupPath = GetFilePath(arg);
                   ImageLookupPath = lookupPath.Trim().TrimEnd( '\\' ) + @"\";
                }
                else if (arg.StartsWith(CommandLineArguments.PdfLookupPath, StringComparison.OrdinalIgnoreCase))
                {
                    var lookupPath = GetFilePath(arg);
                    PdfLookupPath = lookupPath.Trim().TrimEnd( '\\' ) + @"\";
                }
                else
                {
                    ShowMessage();
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private static int GetCompanyId(string arg)
        {
            var cmdPart = arg.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return cmdPart.Length > 1 ? Convert.ToInt32(cmdPart[1], CultureInfo.InvariantCulture) : 0;
        }

        /// <summary>
        /// Gets the file path.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private static string GetCommandArgument(string arg)
        {
            var cmdPart = arg.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return cmdPart.Length > 1 ? cmdPart[1] : string.Empty;
        }

        /// <summary>
        /// Gets the file path.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>
        /// Returns catalog importer file path.
        /// </returns>
        private static string GetFilePath(string arg)
        {
            var cmdPart = arg.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return cmdPart.Length > 0 ? cmdPart[1] : string.Empty;
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LibraryCatalogCoverImageLookup")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "imageLookupPath")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "importType")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "filePath")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "pdfLookupPath")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LibraryCatalogPdfLookup")]
        private static void ShowMessage()
        {
            Console.WriteLine(MessageConstants.InvalidArgument);
            Console.WriteLine(MessageConstants.GeneralMessage);
            Console.WriteLine(MessageConstants.MandatoryArguments);
            Console.WriteLine(MessageConstants.SupportedFile);
            Console.WriteLine(MessageConstants.ArgumentUsage);
        }

        #endregion

    }
}