using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the source access rights change repository.
    /// </summary>
    public interface ISourceAccessRightsChangeRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified source access rights changes.
        /// </summary>
        /// <param name="sourceAccessRightsChanges">The source access rights changes.</param>
        void Add(ICollection<Entity.SourceAccessRightsChange> sourceAccessRightsChanges);

        /// <summary>
        /// Gets the maximum run identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns maximum run identifier.
        /// </returns>
        long GetMaximumRunId(int companyId);

        /// <summary>
        /// Gets the company wise previous source access rights change.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company wise previous source access rights change.
        /// </returns>
        ICollection<SourceAccessRightsChangeDTO> GetSourceAccessRightsChange(long runId, int companyId);

        /// <summary>
        /// Gets the total run identifier count.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the total run identifier count.
        /// </returns>
        int GetTotalRunIdCount(int companyId);

        /// <summary>
        /// Gets the minimum run ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the minimum run ids.
        /// </returns>
        ICollection<long> GetMinimumRunIds(int companyId, int top);

        /// <summary>
        /// Deletes the source access rights change data.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void Delete(long runId, int companyId);

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        DataSet GetReportPeriods(int companyId, int top);

        /// <summary>
        /// Gets the previous run identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="runId">The run identifier.</param>
        /// <returns>
        /// Returns the previous run identifier.
        /// </returns>
        long GetPreviousRunId(int companyId, long runId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
