using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for the source access right change report service proxy.
    /// </summary>
    public interface ISourceAccessRightChangeReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the company wise source access rights change.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company wise source access rights change.
        /// </returns>
        ICollection<SourceAccessRightsChange> GetSourceAccessRightsChangeReport(long runId, int companyId);

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        ICollection<SourceAccessRightsChange> GetReportPeriods(int companyId);

        #endregion
    }
}
