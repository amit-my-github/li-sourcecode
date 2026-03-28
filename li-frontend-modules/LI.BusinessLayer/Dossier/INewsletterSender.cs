using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for newsletter sender.
    /// </summary>
    public interface INewsletterSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dossier subscription.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dossier subscription detail.</returns>
        ICollection<DossierSubscriptionResponse> GetDossierSubscription(ICollection<long> dossierIds);

        /// <summary>
        /// Sends the newsletter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the response.
        /// </returns>
        string SendNewsletter(SendNewsletterRequest request);

        #endregion
    }
}