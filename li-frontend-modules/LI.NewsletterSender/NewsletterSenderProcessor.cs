using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using LI.NewsletterSender.BusinessLogicWrapper;
using LI.NewsletterSender.Constants;
using LI.NewsletterSender.Log;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Newsletter sender processor class
    /// </summary>
    public class NewsletterSenderProcessor : INewsletterSenderProcessor
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The dossier
        /// </summary>
        private IDossier _dossier;

        /// <summary>
        /// The dossier provider
        /// </summary>
        private IDossierProvider _dossierProvider;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private IUserDetailProvider _userDetailProvider;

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
        /// Gets or sets the dossier.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        public IDossier Dossier
        {
            get { return _dossier ?? ObjectFactory.GetInstance<IDossier>(); }
            set { _dossier = value; }
        }

        /// <summary>
        /// Gets or sets the dossier provider.
        /// </summary>
        /// <value>
        /// The dossier provider.
        /// </value>
        public IDossierProvider DossierProvider
        {
            get { return _dossierProvider ?? (_dossierProvider = ObjectFactory.GetInstance<IDossierProvider>()); }
            set { _dossierProvider = value; }
        }

        /// <summary>
        /// Gets or sets the user detail provider.
        /// </summary>
        /// <value>
        /// The user detail provider.
        /// </value>
        public IUserDetailProvider UserDetailProvider
        {
            get { return _userDetailProvider ?? (_userDetailProvider = ObjectFactory.GetInstance<IUserDetailProvider>()); }
            set { _userDetailProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sends the specified dossier identifier.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        public void Send(ICollection<long> dossierIds)
        {
            var response = DossierProvider.GetDossierForNewsletter(dossierIds);
            if (response != null && response.Count > 0)
            {
                Logger.Info(new LogData { OtherDetails = response.Count.ToString(CultureInfo.InvariantCulture) + @" Dossier(s) found for sending newsletter" });
                Parallel.ForEach(response, new ParallelOptions { MaxDegreeOfParallelism = NewsletterSenderConfiguration.MaxDegreeOfParallelism }, Send);
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = @"No dossier(s) found" });
            }
        }

        /// <summary>
        /// Sends the specified user identifier.
        /// </summary>
        /// <param name="dossierSubscriptionResponse">The dossier subscription response.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void Send(DossierSubscriptionResponse dossierSubscriptionResponse)
        {
            try
            {
                var requestData = new SendNewsletterRequest
                {
                    IsPreview = false,
                    EmailTemplateData = new Model.BusinessModel.General.EmailTemplate
                    {
                        GlobalPlaceholders = GetGlobalPlaceholder(dossierSubscriptionResponse.SubSiteCode)
                    },
                    SearchRequest = new SearchRequest
                    {
                        UserId = dossierSubscriptionResponse.OwnerId,
                        DossierId = dossierSubscriptionResponse.DossierId,
                        SearchType = SearchType.Dossier,
                        Sort = TextSearchSortOrder.RelevanceDesc,
                        SearchOption = new SearchOption
                        {
                            IsExportDossierCall = true,
                            PreventLogging = false
                        }
                    },
                    NewsletterDistributionRequest = new NewsletterDistributionRequest
                    {
                        SubscriptionType = dossierSubscriptionResponse.SubscriptionType
                    }
                };
                var uiCultureCode = UserDetailProvider.GetLanguage(dossierSubscriptionResponse.OwnerId);
                var status = Dossier.SendNewsletter(requestData, dossierSubscriptionResponse.SubSiteCode, uiCultureCode);
                LogNewsletterSendStatus(status, dossierSubscriptionResponse);
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Gets the global placeholder.
        /// </summary>
        /// <returns>Global placeholder list</returns>
        private static Dictionary<string, string> GetGlobalPlaceholder(string subsiteCode)
        {
            return new Dictionary<string, string>
            {
                {
                    Placeholder.GlobalBasicImagePath,
                    ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, subsiteCode).Trim().TrimEnd("/".ToCharArray()) + NewsletterSenderConfiguration.BasicImagePath
                }
            };
        }

        /// <summary>
        /// Logs the newsletter send status.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="dossierSubscriptionResponse">The dossier subscription response.</param>
        private void LogNewsletterSendStatus(string status, DossierSubscriptionResponse dossierSubscriptionResponse)
        {
            if (status != null)
            {
                string message;
                if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    message = "No access to dossier";
                }
                else if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    message = "Newsletter sent successfully";
                }
                else if (string.Equals(status, ResponseStatus.DocumentNotFound, StringComparison.OrdinalIgnoreCase))
                {
                    message = "No document in dossier";
                }
                else
                {
                    message = "Failed to send newsletter";
                }
                Logger.Info(new LogData { OtherDetails = string.Format(CultureInfo.InvariantCulture, LogMessage.LogMessageFormat, dossierSubscriptionResponse.DossierId, dossierSubscriptionResponse.DossierName, dossierSubscriptionResponse.OwnerId, dossierSubscriptionResponse.OwnerEmail, message) });
            }
            else
            {
                Logger.Warning(new LogData { OtherDetails = string.Format(CultureInfo.InvariantCulture, LogMessage.LogMessageFormat, dossierSubscriptionResponse.DossierId, dossierSubscriptionResponse.DossierName, dossierSubscriptionResponse.OwnerId, dossierSubscriptionResponse.OwnerEmail, "Site code or SendNewsletterRequest could not be null") });
            }
        }

        #endregion
    }
}