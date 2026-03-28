using LI.Core.Extensions;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser;
using System.Globalization;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Library Catalog Import Processor Class.
    /// </summary>
    public class LibraryCatalogImportProcessor : ILibraryCatalogImportProcessor
    {
        #region Member variables

        /// <summary>
        /// The catalog parser factory
        /// </summary>
        private readonly ICatalogParserFactory _catalogParserFactory;

        /// <summary>
        /// The catalog importer
        /// </summary>
        private readonly ICatalogImporter _catalogImporter;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogImportProcessor" /> class.
        /// </summary>
        /// <param name="catalogParserFactory">The catalog parser factory.</param>
        /// <param name="catalogImporter">The catalog importer.</param>
        /// <param name="logger">The logger.</param>
        public LibraryCatalogImportProcessor(ICatalogParserFactory catalogParserFactory, ICatalogImporter catalogImporter, ILogger logger)
        {
            _catalogParserFactory = catalogParserFactory;
            _catalogImporter = catalogImporter;
            _logger = logger;
        }

        #endregion

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="filePath">The file path.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        public void Process(string mode, string filePath, string imageLookupPath, string importType, string pdfLookupPath)
        {
            var parser = _catalogParserFactory.GetCatalogParser(importType);
            if (parser != null)
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Tool is running in {0} mode", mode) });
                var libraryCatalogs = parser.Parse(filePath);
                if (libraryCatalogs.HasItem() && !string.Equals(mode, ExecutionModeType.ReadOnly))
                {
                    var file = new System.IO.FileInfo(filePath);
                    _catalogImporter.Import(libraryCatalogs, imageLookupPath, file.Name, pdfLookupPath, importType);
                }
            }
        }
    }
}