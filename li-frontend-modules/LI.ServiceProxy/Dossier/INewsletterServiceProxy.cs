using LI.Model.BusinessModel.Dossier;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Interface for newsletter service proxy
    /// </summary>
    public interface INewsletterServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the newsletter distribution details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter distribution response class
        /// </returns>
        NewsletterDistributionResponse GetNewsletterDistributionDetails(long newsletterId);

        /// <summary>
        /// Saves the newsletter distribution.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return status
        /// </returns>
        string SaveNewsletterDistribution(NewsletterDistributionRequest requestData);

        #endregion
    }
}
