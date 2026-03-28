namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for nps feedback campaign report uploader class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignReportUploader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether batch job is active or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if batch job is active; otherwise, <c>false</c>.
        /// </returns>
        bool IsBatchJobActive();

        /// <summary>
        /// Uploads Nps feedback campaign data.
        /// </summary>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "To")]
        string Upload(string from, string to);

        #endregion
    }
}
