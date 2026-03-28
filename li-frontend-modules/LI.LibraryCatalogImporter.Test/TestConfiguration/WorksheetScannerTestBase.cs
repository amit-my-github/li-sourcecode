using OfficeOpenXml;
using System;
using System.Reflection;

namespace LI.LibraryCatalogImporter.Test.TestConfiguration
{
    /// <summary>
    /// Worksheet Scanner Test Base Class
    /// </summary>
    [CLSCompliant(false)]
    public abstract class WorksheetScannerTestBase
    {
        #region Properties

        /// <summary>
        /// The package
        /// </summary>
        [CLSCompliant(false)]
        protected ExcelPackage Package { get; set; }


        /// <summary>
        /// Gets or sets the worksheets.
        /// </summary>
        /// <value>
        /// The worksheets.
        /// </value>
        [CLSCompliant(false)]
        protected ExcelWorksheets Worksheets { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Bases the initialize.
        /// </summary>
        public void BaseInitialize(string fileName)
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.LibraryCatalogImporter.Test.TestResources." + fileName);
            Package = new ExcelPackage(stream);
            if (Package.Workbook.Worksheets.Count > 0)
            {
                Worksheets = Package.Workbook.Worksheets;
            }
        }

        /// <summary>
        /// Bases the cleanup.
        /// </summary>
        public void BaseCleanup()
        {
            Package.Dispose();
        }

        #endregion
    }
}
