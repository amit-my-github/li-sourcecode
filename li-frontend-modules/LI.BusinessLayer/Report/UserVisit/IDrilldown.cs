using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Interface for the drill down.
    /// </summary>
    public interface IDrilldown : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the drill down data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns application usage drilldown data
        /// </returns>
        VisitUsageReportData GetDrilldownData(UserVisitReportRequest requestData);

        #endregion
    }
}