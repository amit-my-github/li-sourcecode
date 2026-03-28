using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the automatic complete report exporter.
    /// </summary>
    public interface IAutoCompleteReportExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Totals the clicks export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] TotalClicksExport(AutoCompleteReportRequest request);

        /// <summary>
        /// Positions the clicked histogram export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] PositionClickedHistogramExport(AutoCompleteReportRequest request);

        /// <summary>
        /// Exports the unique users.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] ExportUniqueUsers(AutoCompleteReportRequest request);

        /// <summary>
        /// Exports the total keystrokes saved.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return export data
        /// </returns>
        byte[] ExportTotalKeystrokesSaved(AutoCompleteReportRequest request);

        #endregion
    }
}
