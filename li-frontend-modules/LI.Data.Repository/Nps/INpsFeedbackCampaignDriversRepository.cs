using LI.Data.Entity;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Interface for nps feedback campaign drivers repository.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignDriversRepository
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
        /// Adds the feedback campaign drivers.
        /// </summary>
        /// <param name="npsFeedbackCampaignDrivers">The NPS feedback campaign drivers.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        void AddFeedbackCampaignDrivers(ICollection<NpsFeedbackCampaignDriver> npsFeedbackCampaignDrivers);

        /// <summary>
        /// Gets the feedback campaign drivers by NPS feedback campaign ids.
        /// </summary>
        /// <param name="npsFeedbackCampaignIds">The NPS feedback campaign ids.</param>
        /// <returns>
        /// Returns list of NPS feedback campaign drivers.
        /// </returns>
        ICollection<NpsFeedbackCampaignDriver> GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(ICollection<long> npsFeedbackCampaignIds);

        /// <summary>
        /// Gets the Nps driver chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="usageType">Type of the usage.</param>
        /// <param name="userType">Type of the user.</param>
        /// <returns>
        /// Returns Data set for nps driver chart
        /// </returns>
        DataSet GetNpsDriversChart(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string usageType, string userType);

        /// <summary>
        /// Gets the NPS drivers export.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns Data set for nps driver export
        /// </returns>
        DataSet GetNpsDriversExport(DateTime startDate, DateTime endDate, ICollection<int> companyIds);

        #endregion
    }
}
