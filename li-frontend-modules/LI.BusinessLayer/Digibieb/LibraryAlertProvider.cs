using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using System;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Library alert provider class
    /// </summary>
    public class LibraryAlertProvider : BusinessBase, ILibraryAlertProvider
    {
        #region Member variables

        /// <summary>
        /// The awareness last send date provider
        /// </summary>
        private readonly IAwarenessLastSendDateProvider _awarenessLastSendDateProvider;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The alert provider
        /// </summary>
        private readonly IAlertProvider _alertProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAlertProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessLastSendDateProvider">The awareness last send date provider.</param>
        /// <param name="alertProvider">The alert provider.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="alertRepository">The alert repository.</param>
        public LibraryAlertProvider(string subSiteCode, IAwarenessLastSendDateProvider awarenessLastSendDateProvider, IAlertProvider alertProvider, IAwarenessSentProvider awarenessSentProvider, IAlertRepository alertRepository)
        {
            _awarenessLastSendDateProvider = awarenessLastSendDateProvider;
            _alertProvider = alertProvider;
            _awarenessSentProvider = awarenessSentProvider;
            _alertRepository = alertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _alertProvider.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _awarenessLastSendDateProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertProvider.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _awarenessLastSendDateProvider.UiCultureCode = uiCultureCode;
        }


        /// <summary>
        /// Gets the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return library alerts
        /// </returns>
        public AlertResponse GetLibraryAlerts(DigibiebAlertListRequest request)
        {
            var response = new AlertResponse();
            if (request != null)
            {
                AlertResponse alertResponse = _alertProvider.GetLibraryAlert(request.UserId, request.SearchText, GetOffset(request.PageNumber), GetEndRow(request.PageNumber), request.SortBy);
                if (alertResponse?.Alerts != null)
                {
                    var lastSendDateRequest = new AwarenessLastSendDateRequest { UserId = request.UserId };
                    lastSendDateRequest.AwarenessIds.AddRange(alertResponse.Alerts.Select(x => x.Id).ToList());
                    var lastSendDates = _awarenessLastSendDateProvider.GetDates(lastSendDateRequest);
                    foreach (var item in alertResponse.Alerts)
                    {
                        if (lastSendDates.HasItem())
                        {
                            var lastSentDate = lastSendDates.Where(x => x.AwarenessId.Equals(item.Id)).Select(x => x.LastSendDate).FirstOrDefault();
                            if (lastSentDate != DateTime.MinValue)
                            {
                                item.LastSendDate = lastSentDate;
                            }
                        }
                        response.Alerts.Add(item);
                    }
                    response.Count = alertResponse.Count;
                    response.TotalAlertCount = alertResponse.TotalAlertCount;
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the library alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns library alert information
        /// </returns>
        public AlertInformationResponse GetLibraryAlertInformation(int userId, int alertId)
        {
            AlertInformationResponse alertInformation = null;
            var info = _alertRepository.GetEditAlertInformation(userId, alertId);
            if (info != null)
            {
                alertInformation = new AlertInformationResponse
                {
                    Name = info.Name,
                    Remarks = info.Remarks,
                    IsEmail = info.SendAlertEmail
                };
                if (info.SendAlertEmail)
                {
                    alertInformation.Frequency = info.Frequency;
                    alertInformation.Day = info.Day;
                }
                alertInformation.Status = ResponseStatus.Success;
            }
            return alertInformation;
        }

        /// <summary>
        /// Gets the library alerts sent details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns list of library alerts sents
        /// </returns>
        public AwarenessSentResponse GetLibraryAlertsSentDetails(int awarenessId, int userId, int pageIndex, int pageSize)
        {
            var startRow = pageIndex > 0 ? ((pageIndex - 1) * pageIndex) + 1 : 1;
            return _awarenessSentProvider.GetAlertsSentDetails(awarenessId, userId, startRow, pageSize);
        }

        /// <summary>
        /// Gets the start offset.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns Offset
        /// </returns>
        private static int GetOffset(int currentPage)
        {
            return currentPage > 0 ? ((currentPage - 1) * ConfigurationParameter.PageSizeForAdminModule) + 1 : 1;
        }

        /// <summary>
        /// Gets the rows.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns next rows
        /// </returns>
        private static int GetEndRow(int currentPage)
        {
            return currentPage > 0 ? currentPage * ConfigurationParameter.PageSizeForAdminModule : ConfigurationParameter.PageSizeForAdminModule;
        }

        #endregion
    }
}


