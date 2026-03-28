using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company statistic repository.
    /// </summary>
    public interface ICompanyStatisticsRepository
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
        /// Gets the company statistics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="contractStartDate">The contract start date.</param>
        /// <param name="contractEndDate">The contract end date.</param>
        /// <returns>
        /// Returns company statistics.
        /// </returns>
        List<CompanyStatisticsDTO> GetCompanyStatistics(int companyId, DateTime contractStartDate, DateTime? contractEndDate);

        /// <summary>
        /// Gets the company statistics.
        /// </summary>
        /// <returns>Returns company statistics.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetStatistics();

        /// <summary>
        /// Save the company statistics.
        /// </summary>
        /// <param name="companyStatistic">The company identifier.</param>
        void Save(CompanyStatistic companyStatistic);

        #endregion
    }
}
