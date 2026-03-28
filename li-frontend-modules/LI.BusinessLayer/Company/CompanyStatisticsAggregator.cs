using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company statistics aggregator class.
    /// </summary>
    public class CompanyStatisticsAggregator : BusinessBase, ICompanyStatisticsAggregator
    {
        #region Member variables

        /// <summary>
        /// The company statistics aggregator repository
        /// </summary>
        private readonly ICompanyStatisticsRepository _companyStatisticRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the statistics aggregator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyStatisticRepository">The company statistic repository.</param>

        public CompanyStatisticsAggregator(string subSiteCode, ICompanyStatisticsRepository companyStatisticRepository)
        {
            _companyStatisticRepository = companyStatisticRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company statistics.
        /// </summary>
        /// <returns>
        /// Returns company statistics list.
        /// </returns>
        public ICollection<CompanyStatistic> GetStatistics()
        {
            _companyStatisticRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var companyStatstic = _companyStatisticRepository.GetStatistics();
            List<CompanyStatistic> companyStatistics = null;
            if (companyStatstic.HasData())
            {
                companyStatistics = companyStatstic.Tables[0].AsEnumerable().Select(dr => new CompanyStatistic { CompanyId= dr.Field<int>("CompID"), MaximumUsers= dr.Field<int>("MaxUsers"),TotalFreeUsers = dr.Field<int>("TotalFreeUsers"), TotalPaidUsers=dr.Field<int>("TotalPaidUsers") }).ToList();
            }
            return companyStatistics;
        }

        /// <summary>
        /// Save the company statistics.
        /// </summary>
        /// <param name="companyStatistic">The company statistic.</param>
        public void Save(CompanyStatistic companyStatistic)
        {
            var companyStatisticDetail = Mapper.Map<CompanyStatistic, Data.Entity.CompanyStatistic> (companyStatistic);
            _companyStatisticRepository.Save(companyStatisticDetail);
        }

        #endregion
    }
}
