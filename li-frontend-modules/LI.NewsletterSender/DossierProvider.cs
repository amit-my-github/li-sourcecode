using LI.BusinessLayer.Dossier;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Dossier;
using LI.NewsletterSender.Constants;
using LI.NewsletterSender.Log;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Dossier provider class.
    /// </summary>
    public class DossierProvider : IDossierProvider
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The newsletter sender
        /// </summary>
        private INewsletterSender _newsletterSender;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the newsletter sender.
        /// </summary>
        /// <value>
        /// The newsletter sender.
        /// </value>
        public INewsletterSender NewsletterSender
        {
            get { return _newsletterSender ?? (_newsletterSender = ObjectFactory.GetInstance<INewsletterSender>()); }
            set { _newsletterSender = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dossier for newsletter.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dossier for sending newsletter after validation.</returns>
        public ICollection<DossierSubscriptionResponse> GetDossierForNewsletter(ICollection<long> dossierIds)
        {
            Logger.Info(new LogData { OtherDetails = @"Checking for subscription..." });
            var dossierRecipient = NewsletterSender.GetDossierSubscription(dossierIds);
            if (dossierRecipient != null && dossierRecipient.Count > 0)
            {
                Logger.Info(new LogData { OtherDetails = dossierRecipient.Count.ToString(CultureInfo.InvariantCulture) + @" Total dossiers found for processing." });
                var dossierHavingRecipient = GetDossierHavingRecipient(dossierRecipient);
                if (dossierHavingRecipient != null && dossierHavingRecipient.Count > 0)
                {
                    return GetDossierToSendNewsletter(dossierHavingRecipient);
                }
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = @"Invalid data or dossier(s) not subscribed : " + dossierIds.ToSeparateString(", ") });
            }
            return new List<DossierSubscriptionResponse>();  
        }

        /// <summary>
        /// Gets the dossier having recipient.
        /// </summary>
        /// <param name="dossierRecipient">The dossier recipient.</param>
        /// <returns>Returns dossier having recipient.</returns>
        private ICollection<DossierSubscriptionResponse> GetDossierHavingRecipient(ICollection<DossierSubscriptionResponse> dossierRecipient)
        {
            var dossierHavingNoRecipient = dossierRecipient.Where(x => !x.IsDossierHasRecipient).Select(x => x).ToList();
            if (dossierHavingNoRecipient.Count > 0)
            {
                foreach (var item in dossierHavingNoRecipient)
                {
                    Logger.Info(new LogData { OtherDetails = string.Format(CultureInfo.InvariantCulture, LogMessage.LogMessageFormat, item.DossierId, item.DossierName, item.OwnerId, item.OwnerEmail, "Have no recipient") });
                }
            }
            return dossierRecipient.Where(x => x.IsDossierHasRecipient).Select(x => x).ToList();
        }

        /// <summary>
        /// Gets the dossier to send newsletter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns dossiers to send newsletter.</returns>
        private ICollection<DossierSubscriptionResponse> GetDossierToSendNewsletter(ICollection<DossierSubscriptionResponse> requestData)
        {
            var noNewsletterSend = requestData.Where(x => !x.IsSendNewsletter).Select(x => x).ToList();
            if (noNewsletterSend.Count > 0)
            {
                foreach (var item in noNewsletterSend)
                {
                    Logger.Info(new LogData { OtherDetails = string.Format(CultureInfo.InvariantCulture, LogMessage.LogMessageFormat, item.DossierId, item.DossierName, item.OwnerId, item.OwnerEmail, "Newsletter not eligible to send today") });
                }
            }
            return requestData.Where(x => x.IsSendNewsletter).Select(x => x).ToList();
        }

        #endregion
    }
}