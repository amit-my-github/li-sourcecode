using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for newsletter
    /// </summary>
    public interface INewsletter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the newsletter distribution details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return shared newsletter response model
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
