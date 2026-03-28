using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the source access right change report provider.
    /// </summary>
    public interface ISourceAccessRightChangeReportProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Source access right change report file.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns byte array of source access right change report.
        /// </returns>
        byte[] SourceAccessRightChangeReportFile(ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string fileName, string cultureCode);

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        ICollection<SourceAccessRightsChange> GetReportPeriods(int companyId);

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
        /// Gets the source access rights change report export data.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the byte array of source access rights change report.
        /// </returns>
        byte[] GetSourceAccessRightsChangeReportExportData(long runId, int companyId);

        /// <summary>
        /// Sets the solr data.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <returns>Return the source access right data from solr </returns>
        ICollection<SourceAccessRightsChangeDTO> SetSolrData(ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData);

        #endregion
    }
}
