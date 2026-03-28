using System.Data;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the user activity metrics provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IUserActivityMetricsProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <param name="perCompany">if set to true, it is per company.</param>
        /// <returns>
        /// Returns user activity metrics data
        /// </returns>
        DataSet GetUserActivityMetrics(bool perCompany);

        #endregion
    }
}
