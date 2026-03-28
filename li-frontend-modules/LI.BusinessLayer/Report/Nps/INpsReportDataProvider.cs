using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the i NPS report data provider.
    /// </summary>
    public interface INpsReportDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the NPS monthly report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns nps monthly data
        /// </returns>
        ICollection<NpsMonthlyReportData> GetNpsMonthlyReportData(NpsReportRequest request);

        /// <summary>
        /// Gets the NPS responses report data.
        /// </summary>
        /// <param name="npsReportRequest">The NPS report request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        NpsReportResponse GetNpsResponsesReportData(NpsReportRequest npsReportRequest);

        /// <summary>
        /// Gets the NPS response user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns NPS user details
        /// </returns>
        NpsUserMetadata GetNpsResponseUserDetails(int userId);

        #endregion
    }
}
