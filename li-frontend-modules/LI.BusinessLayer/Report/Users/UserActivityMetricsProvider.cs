using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using System;
using System.Data;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// User activity metrics provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IUserActivityMetricsProvider" />
    public class UserActivityMetricsProvider : BusinessBase, IUserActivityMetricsProvider
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserActivityMetricsProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public UserActivityMetricsProvider(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <param name="perCompany">if set to true, it is per company.</param>
        /// <returns>
        /// Returns user activity metrics data
        /// </returns>
        public DataSet GetUserActivityMetrics(bool perCompany)
        {
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userActivityMetrics = _appUserRepository.GetUserActivityMetrics(perCompany);
            if (userActivityMetrics.HasData())
            {
                SetUserActivityMetrics(userActivityMetrics.Tables[0]);
            }
            return userActivityMetrics;
        }

        /// <summary>
        /// Sets the user activity metrics.
        /// </summary>
        /// <param name="userActivityMetrics">The user activity metrics.</param>
        private static void SetUserActivityMetrics(DataTable userActivityMetrics)
        {
            userActivityMetrics.Columns.Add("NonusersPercentage", typeof(double));
            userActivityMetrics.Columns.Add("NonusersBetweenSixToTwelveMonthsPercentage", typeof(double));
            userActivityMetrics.Columns.Add("NonusersBetweenThreeToSixMonthsPercentage", typeof(double));
            userActivityMetrics.Columns.Add("NonusersMoreThanTwelveMonthsPercentage", typeof(double));
            userActivityMetrics.Columns.Add("FirstThreeMonthsUsagePercentage", typeof(double));
            foreach (DataRow row in userActivityMetrics.Rows)
            {
                row["NonusersPercentage"] = GetPercentage(row.Field<int>("Nonusers"), row.Field<int>("TotalUsers"));
                row["NonusersBetweenSixToTwelveMonthsPercentage"] = GetPercentage(row.Field<int>("NonusersBetweenSixToTwelveMonths"), row.Field<int>("TotalUsers"));
                row["NonusersBetweenThreeToSixMonthsPercentage"] = GetPercentage(row.Field<int>("NonusersBetweenThreeToSixMonths"), row.Field<int>("TotalUsers"));
                row["NonusersMoreThanTwelveMonthsPercentage"] = GetPercentage(row.Field<int>("NonusersMoreThanTwelveMonths"), row.Field<int>("TotalUsers"));
                row["FirstThreeMonthsUsagePercentage"] = GetPercentage(row.Field<int>("FirstThreeMonthsUsage"), row.Field<int>("TotalUsers"));
            }
        }

        /// <summary>
        /// Gets the percentage.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="totalUsers">The total users.</param>
        /// <returns>
        /// Returns the percentage
        /// </returns>
        private static double GetPercentage(int count, int totalUsers)
        {
            return Math.Round((double)count * 100 / totalUsers);
        }

        #endregion
    }
}
