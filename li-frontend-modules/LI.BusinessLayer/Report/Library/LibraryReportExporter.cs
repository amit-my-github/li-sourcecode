using LI.Model.BusinessModel.Reports.Library;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report exporter class
    /// </summary>
    public class LibraryReportExporter : BusinessBase, ILibraryReportExporter
    {
        #region Member variables

        /// <summary>
        /// The library report provider
        /// </summary>
        private readonly ILibraryReportProvider _libraryReportProvider;

        /// <summary>
        /// The Library report excel generator
        /// </summary>
        private readonly ILibraryReportExcelGenerator _libraryReportExcelGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportExporter"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryReportProvider">The library report provider.</param>
        /// <param name="libraryReportExcelGenerator">The library report excel generator.</param>
        public LibraryReportExporter(string subSiteCode, ILibraryReportProvider libraryReportProvider, ILibraryReportExcelGenerator libraryReportExcelGenerator)
        {
            _libraryReportExcelGenerator = libraryReportExcelGenerator;
            _libraryReportProvider = libraryReportProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _libraryReportExcelGenerator.SubSiteCode = subSiteCode;
            _libraryReportProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryReportExcelGenerator.UiCultureCode = uiCultureCode;
            _libraryReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the total usage of library books data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the total usage of library books data to export.
        /// </returns>
        public byte[] GetTotalUsageOfLibraryBooksDataToExport(LibraryReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            var response = _libraryReportProvider.GetChart(request);
            return _libraryReportExcelGenerator.ExportTotalUsage(request, response);
        }

        #endregion
    }
}
