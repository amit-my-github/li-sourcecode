using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Interface for dossier provider.
    /// </summary>
    public interface IDossierProvider
    {
        #region Methods

        /// <summary>
        /// Gets the dossier for newsletter.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dossier(s) for sending newsletter.</returns>
        ICollection<DossierSubscriptionResponse> GetDossierForNewsletter(ICollection<long> dossierIds);

        #endregion
    }
}
