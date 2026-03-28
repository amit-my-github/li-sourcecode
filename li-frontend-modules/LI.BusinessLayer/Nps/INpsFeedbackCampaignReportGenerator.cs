using System.Data;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps feedback campaign data generator class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignReportGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="npsFeedbackCampaignDetails">The NPS feedback campaign details.</param>
        /// <returns>
        /// Returns file path.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        string GenerateReport(DataSet npsFeedbackCampaignDetails);

        #endregion

    }
}
