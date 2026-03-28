using AutoMapper;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness.SourceSearch
{
    /// <summary>
    /// Alert data provider class
    /// </summary>
    public class AlertDataProvider : BusinessBase, IAlertDataProvider
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        public AlertDataProvider(string subSiteCode, IAlertRepository alertRepository, ISourceInformationProvider sourceInformationProvider, IAlertAuthorization alertAuthorization, IAwarenessWidgetManager awarenessWidgetManager)
        {
            _alertRepository = alertRepository;
            _sourceInformationProvider = sourceInformationProvider;
            _alertAuthorization = alertAuthorization;
            _awarenessWidgetManager = awarenessWidgetManager;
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
            _sourceInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the sources by alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources by alert
        /// </returns>
        public SourcesByAlertResponse GetSourcesByAlert(SourcesByAlertRequest request)
        {
            var response = new SourcesByAlertResponse();
            if (request != null && _alertAuthorization.AuthorizeAlertAccess(request.UserId, new List<int> { request.AlertId }, AlertAuthorizationMode.WriteAccess))
            {
                var alert = _alertRepository.GetAlertDetails(request.AlertId);
                if (alert != null && (string.Equals(alert.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(alert.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase)))
                {
                    _sourceInformationProvider.Sources.Clear();
                    _sourceInformationProvider.PublicationTitleIds.Clear();
                    var searchInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alert.SearchInfo));
                    if (string.Equals(alert.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
                    {
                        var sources = searchInfo.Sources.Split(TextSymbol.StringSeparatorSpecialSmallN.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (sources.Length > 0)
                        {
                            _sourceInformationProvider.Sources.AddRange(sources.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList());
                        }
                    }
                    else if (string.Equals(alert.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
                    {
                        var publicationIds = searchInfo.PublicationId.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        if (publicationIds.Length > 0)
                        {
                            _sourceInformationProvider.PublicationTitleIds.AddRange(publicationIds.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => Convert.ToInt32(s, CultureInfo.InvariantCulture)).ToList());
                        }
                    }
                    _sourceInformationProvider.UserId = request.UserId;
                    response.Status = ResponseStatus.Success;
                    response.Sources = _sourceInformationProvider.GetSourceInformation();
                }
                else
                {
                    response.Status = ResponseStatus.NoAccess;
                }
            }
            else
            {
                response.Status = ResponseStatus.NoAccess;
            }
            return response;
        }

        /// <summary>
        /// Gets the last view identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public LastViewIdResponse GetLastViewId(int alertId, int userId)
        {
            var response = new LastViewIdResponse();
            if (!_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Access))
            {
                response.Status = ResponseStatus.NoAccess;
                return response;
            }
            response.Status = ResponseStatus.Success;
            response.ViewId = _awarenessWidgetManager.GetLatestViewIdForAlert(alertId, userId);
            return response;
        }

        #endregion

    }
}
