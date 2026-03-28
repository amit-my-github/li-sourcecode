using LI.Model.BusinessModel.Source;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Source access right change report service proxy class
    /// </summary>
    public class SourceAccessRightChangeReportServiceProxy : ServiceProxyBase, ISourceAccessRightChangeReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightChangeReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SourceAccessRightChangeReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/SourceAccessRightChangeReport";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company wise source access rights change.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company wise source access rights change.
        /// </returns>
        public ICollection<SourceAccessRightsChange> GetSourceAccessRightsChangeReport(long runId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"runId", runId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SourceAccessRightsChange>>("GetSourceAccessRightsChangeReport", queryParam);
        }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        public ICollection<SourceAccessRightsChange> GetReportPeriods(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SourceAccessRightsChange>>("GetReportPeriods", queryParam);
        }

        #endregion
    }
}
