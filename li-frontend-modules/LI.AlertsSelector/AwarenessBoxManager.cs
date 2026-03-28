using LI.AlertsSelector.Log;
using LI.BusinessLayer.Awareness;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Awareness box manager class
    /// </summary>
    public class AwarenessBoxManager : IAwarenessBoxManager
    {
        #region Member variables

        /// <summary>
        /// The read only log manager
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The news letter processing lock
        /// </summary>
        private static readonly System.Threading.ReaderWriterLockSlim NewsLetterProcessingLock = new System.Threading.ReaderWriterLockSlim();

        /// <summary>
        /// The alert selector user provider
        /// </summary>
        private IAlertSelectorUserProvider _alertSelectorUserProvider;

        /// <summary>
        /// The alert selector document provider
        /// </summary>
        private IAlertSelectorDocumentProvider _alertSelectorDocumentProvider;

        /// <summary>
        /// The awareness box manager
        /// </summary>
        private BusinessLayer.Awareness.IAwarenessBoxManager _awarenessBoxManager;

        /// <summary>
        /// The alert selector dossier manager
        /// </summary>
        private IAlertSelectorDossierManager _alertSelectorDossierManager;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private IAwarenessSentProvider _awarenessSentProvider;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the alert selector user provider.
        /// </summary>
        /// <value>
        /// The alert selector user provider.
        /// </value>
        public IAlertSelectorUserProvider AlertSelectorUserProvider
        {
            get { return _alertSelectorUserProvider ?? (_alertSelectorUserProvider = ObjectFactory.GetInstance<IAlertSelectorUserProvider>()); }
            set { _alertSelectorUserProvider = value; }
        }

        /// <summary>
        /// Gets or sets the alert selector document provider.
        /// </summary>
        /// <value>
        /// The alert selector document provider.
        /// </value>
        public IAlertSelectorDocumentProvider AlertSelectorDocumentProvider
        {
            get { return _alertSelectorDocumentProvider ?? (_alertSelectorDocumentProvider = ObjectFactory.GetInstance<IAlertSelectorDocumentProvider>()); }
            set { _alertSelectorDocumentProvider = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box manager.
        /// </summary>
        /// <value>
        /// The awareness box manager.
        /// </value>
        public BusinessLayer.Awareness.IAwarenessBoxManager Awareness
        {
            get { return _awarenessBoxManager ?? (_awarenessBoxManager = ObjectFactory.GetInstance<BusinessLayer.Awareness.IAwarenessBoxManager>()); }
            set { _awarenessBoxManager = value; }
        }

        /// <summary>
        /// Gets or sets the alert selector dossier manager.
        /// </summary>
        /// <value>
        /// The alert selector dossier manager.
        /// </value>
        public IAlertSelectorDossierManager AlertSelectorDossierManager
        {
            get { return _alertSelectorDossierManager ?? (_alertSelectorDossierManager = ObjectFactory.GetInstance<IAlertSelectorDossierManager>()); }
            set { _alertSelectorDossierManager = value; }
        }

        /// <summary>
        /// Gets or sets the awareness sent provider.
        /// </summary>
        /// <value>
        /// The awareness sent provider.
        /// </value>
        public IAwarenessSentProvider AwarenessSentProvider
        {
            get { return _awarenessSentProvider ?? (_awarenessSentProvider = ObjectFactory.GetInstance<IAwarenessSentProvider>()); }
            set { _awarenessSentProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified alert information.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="resultDocuments">The documents.</param>
        /// <param name="source">The source.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="isCollection">if set to <c>true</c> is collection.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        public void Update(Alert alertInfo, ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, string source, string siteCode, bool isCollection)
        {
            AlertSelectorUserProvider.SubSiteCode = siteCode;
            AlertSelectorDocumentProvider.SubSiteCode = siteCode;
            Awareness.SubSiteCode = siteCode;
            AlertSelectorDossierManager.SubSiteCode = siteCode;
            AwarenessSentProvider.SubSiteCode = siteCode;
            if (resultDocuments.HasItem())
            {
                var userList = AlertSelectorUserProvider.GetSubscribedSharedUsers(alertInfo.AlertId);
                if (!userList.Contains(alertInfo.UserId))
                {
                    userList.Add(alertInfo.UserId);
                }
                foreach (var userId in userList)
                {
                    if (userId == alertInfo.UserId && string.IsNullOrWhiteSpace(alertInfo.CopyTo) && alertInfo.NoAlertToOwner && !alertInfo.ConnectedWithNewsletter)
                    {
                        Logger.Info(new LogData { Message = "Alert processed for [USER ID]= " + userId.ToString(CultureInfo.InvariantCulture) + ". No alert to owner is set, so skipped mailbox entry.", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source });
                        continue;
                    }
                    var dtFinalResult = RemoveDuplicateDocuments(alertInfo, resultDocuments, source, userId);
                    if (dtFinalResult.HasItem())
                    {
                        ProcessDocuments(dtFinalResult, alertInfo, source, userId, isCollection);
                    }
                    else
                    {
                        Logger.Info(new LogData { Message = "Alert processed for [USER ID]= " + userId.ToString(CultureInfo.InvariantCulture) + ". New document not found for awareness box entry.", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source });
                    }
                }
            }
            else
            {
                Logger.Info(new LogData { Message = "Alert processed. New document not found.", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source });
            }
        }

        /// <summary>
        /// Removes the duplicate documents.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of final documents
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        private ICollection<Model.BusinessModel.SearchV2.Document> RemoveDuplicateDocuments(Alert alertInfo, ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, string source, int userId)
        {
            ICollection<Model.BusinessModel.SearchV2.Document> finalDocuments;
            var dsProcessed = AlertSelectorDocumentProvider.GetProcessedDocument(resultDocuments, alertInfo.AlertId, userId);
            if (dsProcessed.HasItem())
            {
                finalDocuments = Awareness.RemoveDuplicate(alertInfo.AlertId, resultDocuments, dsProcessed);
                if (resultDocuments.Count - finalDocuments.Count > 0)
                {
                    Logger.Info(new LogData { Message = (resultDocuments.Count - finalDocuments.Count).ToString(CultureInfo.InvariantCulture) + " duplicate document(s) found for [USER ID]= " + userId.ToString(CultureInfo.InvariantCulture) + ".", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source });
                }
            }
            else
            {
                finalDocuments = resultDocuments;
            }
            return finalDocuments;
        }

        /// <summary>
        /// Update awareness box in solr,and dossier and alert mapping in db.
        /// </summary>
        /// <param name="finalDocuments">The final documents.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isCollection">if set to <c>true</c> is collection.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        private void ProcessDocuments(ICollection<Model.BusinessModel.SearchV2.Document> finalDocuments, Alert alertInfo, string source, int userId, bool isCollection)
        {
            var viewId = GetViewId(alertInfo, userId, source, isCollection);
            var request = new AddAwarenessDocumentRequest { AlertId = alertInfo.AlertId, UserId = userId, Source = source, SearchType = alertInfo.SearchType, ViewId = viewId, IsCollection = isCollection };
            request.Documents.AddRange(finalDocuments);
            Awareness.UpdateAwarenessBox(request);

            //Create dossier doc entry if alert is attached to any dossier and if current user is owner.
            if (userId == alertInfo.UserId)
            {
                var lstHeader = AlertSelectorDossierManager.GetDossierAlertMapping(alertInfo.AlertId);
                if (lstHeader.HasItem())
                {
                    NewsLetterProcessingLock.EnterWriteLock();
                    try
                    {
                        Logger.Info(new LogData { Message = lstHeader.Count.ToString(CultureInfo.InvariantCulture) + " associated newsletter's dossier or sub-dossier found. [USER ID]= " + userId.ToString(CultureInfo.InvariantCulture), AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source });
                        AlertSelectorDossierManager.FillDossierDocumentWithAlertDocument(lstHeader, finalDocuments, finalDocuments.Count, alertInfo.SearchType);
                    }
                    finally
                    {
                        NewsLetterProcessingLock.ExitWriteLock();
                    }
                }
            }
            Logger.Info(new LogData { Message = "Alert processed for [USER ID]= " + userId.ToString(CultureInfo.InvariantCulture) + ". Total " + finalDocuments.Count.ToString(CultureInfo.InvariantCulture) + " document(s) added in awareness box", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, Source = source, ViewId = viewId });
        }

        /// <summary>
        /// Gets the view identifier.
        /// </summary>
        /// <param name="alertInformation">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="isCollection">if set to <c>true</c> [is collection].</param>
        /// <returns>
        /// Returns unsent view identifier
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        private string GetViewId(Alert alertInformation, int userId, string source, bool isCollection)
        {
            string publicationSource = null;
            var message = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "Alert processed for [USER ID]= {0}", userId));
            if (alertInformation.IsSeparateCc && !string.IsNullOrWhiteSpace(source) && (string.Equals(alertInformation.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(alertInformation.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || (string.Equals(alertInformation.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && isCollection)))
            {
                publicationSource = source;
                message.Append(string.Format(CultureInfo.InvariantCulture, " [SEPARATE CC] = {0} ", alertInformation.IsSeparateCc));
            }
            var viewId = AwarenessSentProvider.GetUnsentViewIdOfAlert(new AwarenessSentRequest { AlertId = alertInformation.AlertId, UserId = userId, Source = publicationSource, AllowAutoCreate = true, IsBookshelfAndDossierAlert = string.Equals(alertInformation.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && isCollection });
            Logger.Info(new LogData { Message = message.ToString(), AlertId = alertInformation.AlertId, AlertName = alertInformation.Name, Source = source, ViewId = viewId });
            return viewId;
        }

        #endregion

    }
}