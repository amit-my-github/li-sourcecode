using LI.LibraryCatalogImporter.Mapping;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace LI.LibraryCatalogImporter.Parser.Bibis.Cxtb
{
    /// <summary>
    /// Bibis Cxtb Parser Class. 
    /// </summary>
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cxtb")]
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    [ExcludeFromCodeCoverage]
    [CLSCompliant(false)]
    public class BibisCxtbParser : ICatalogParser
    {

        #region Member variables

        /// <summary>
        /// The excel work sheet wrapper
        /// </summary>
        private readonly IWorksheetScanner _worksheetScanner;

        #endregion

        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="BibisParser" /> class.
        /// </summary>
        /// <param name="excelWorksheetWrapper">The excel work sheet wrapper.</param>
        public BibisCxtbParser(IWorksheetScanner excelWorksheetWrapper)
        {
            _worksheetScanner = excelWorksheetWrapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified mode.
        /// </summary>
        /// <param name="importFilePath">The filepath.</param>
        /// <returns>
        /// Returns LibraryCatalog objects list based of excel.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        public ICollection<LibraryCatalog> Parse(string importFilePath)
        {
            var file = new System.IO.FileInfo(importFilePath);
            using (var package = new ExcelPackage(file))
            {
                if (package.Workbook.Worksheets.Count > 0)
                {
                    var workbook = package.Workbook;
                    FillCustomMapping();
                    _worksheetScanner.FileName = file.Name;
                    return _worksheetScanner.RowScanner(workbook.Worksheets);
                }
            }
            return Enumerable.Empty<LibraryCatalog>().ToList();
        }

        /// <summary>
        /// Fills the custom mapping.
        /// </summary>
        private void FillCustomMapping()
        {
            _worksheetScanner.CustomMappings = CustomMappingReader.ReadFromJson<CustomMapping>(AppDomain.CurrentDomain.BaseDirectory + @"\CustomJsonMapping\BibisCxtbCustomMapping.json");
        }

        #endregion
    }

}