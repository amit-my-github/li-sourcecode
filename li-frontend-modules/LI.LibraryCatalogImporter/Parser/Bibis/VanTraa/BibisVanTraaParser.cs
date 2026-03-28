using LI.LibraryCatalogImporter.Mapping;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.LibraryCatalogImporter.Parser.Bibis.VanTraa
{
    /// <summary>
    /// Bibis van traa parser class. 
    /// </summary>
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
    [ExcludeFromCodeCoverage]
    [CLSCompliant(false)]
    public class BibisVanTraaParser : ICatalogParser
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
        public BibisVanTraaParser(IWorksheetScanner excelWorksheetWrapper)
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
            return new List<LibraryCatalog>();
        }

        /// <summary>
        /// Fills the custom mapping.
        /// </summary>
        private void FillCustomMapping()
        {
            _worksheetScanner.CustomMappings = CustomMappingReader.ReadFromJson<CustomMapping>(AppDomain.CurrentDomain.BaseDirectory + @"\CustomJsonMapping\BibisVanTraaCustomMapping.json");
        }

        #endregion
    }
}