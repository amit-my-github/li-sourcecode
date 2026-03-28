using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company statistics aggregator class.
    /// </summary>
    public interface ICompanyStatisticsAggregator: IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the company statistics.
        /// </summary>
        /// <returns>
        /// Returns company statistics
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyStatistic> GetStatistics();

        /// <summary>
        /// Save the company statistics.
        /// </summary>
        /// <param name="companyStatistic">The company statistic.</param>
        void Save(CompanyStatistic companyStatistic);

        #endregion
    }
}
