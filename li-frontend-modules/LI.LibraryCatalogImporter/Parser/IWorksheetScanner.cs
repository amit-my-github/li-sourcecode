using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;

namespace LI.LibraryCatalogImporter.Parser
{
    /// <summary>
    /// Excel WorkSheet Wrapper Interface.
    /// </summary>
    [CLSCompliant(false)]
    public interface IWorksheetScanner
    {
        #region Properties

        /// <summary>
        /// Gets or sets the custom mappings.
        /// </summary>
        /// <value>
        /// The custom mappings.
        /// </value>
        CustomMapping CustomMappings { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        string FileName { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Excel Row Scanner.
        /// </summary>
        /// <param name="worksheets">The worksheets.</param>
        /// <returns>
        /// Returns LibraryCatalog objects list based of excel.
        /// </returns>
        ICollection<LibraryCatalog> RowScanner(ExcelWorksheets worksheets);

        #endregion
    }
}