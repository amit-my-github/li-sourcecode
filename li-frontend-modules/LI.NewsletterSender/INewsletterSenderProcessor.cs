using System.Collections.Generic;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Interface for newsletter sender processor.
    /// </summary>
    public interface INewsletterSenderProcessor
    {
        #region Methods

        /// <summary>
        /// Sends the specified dossier ids.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        void Send(ICollection<long> dossierIds);

        #endregion
    }
}