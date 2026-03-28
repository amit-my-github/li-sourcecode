using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Homepage awareness preview provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IHomepageAwarenessPreviewProvider" />
    public class HomepageAwarenessPreviewProvider : BusinessBase, IHomepageAwarenessPreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private readonly IAlertSearchInformationParser _alertSearchInformationParser;

        /// <summary>
        /// The awareness last send date provider
        /// </summary>
        private readonly IAwarenessLastSendDateProvider _awarenessLastSendDateProvider;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessWidgetManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="alertSearchInformationParser">The alert search information parser.</param>
        /// <param name="awarenessLastSendDateProvider">The awareness last send date provider.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        public HomepageAwarenessPreviewProvider(string subSiteCode, IAlertRepository alertRepository, ISubSiteInformation subSiteInformation, IAlertSearchInformationParser alertSearchInformationParser, IAwarenessLastSendDateProvider awarenessLastSendDateProvider, IBreadcrumbTextGenerator breadcrumbTextGenerator)
        {
            _alertRepository = alertRepository;
            _subSiteInformation = subSiteInformation;
            _alertSearchInformationParser = alertSearchInformationParser;
            _awarenessLastSendDateProvider = awarenessLastSendDateProvider;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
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
            _alertSearchInformationParser.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
            _awarenessLastSendDateProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertSearchInformationParser.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
            _awarenessLastSendDateProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns homepage awareness preview
        /// </returns>
        public HomepageAwarenessPreview GetPreview(int alertId, int userId)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var homepageAlerts = _alertRepository.GetAwarenessDataForHomepagePreview(alertId, userId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (homepageAlerts.HasData())
            {
                var dataRow = homepageAlerts.Tables[0].Rows[0];
                var homepageAwareness = new HomepageAwarenessPreview
                {
                    AwarenessId = dataRow.Field<int>("AwarenessId"),
                    SharingType = dataRow.Field<int>("Type"),
                    Description = dataRow.Field<string>("Remarks"),
                    Frequency = dataRow.Field<string>("Frequency"),
                    SearchType = dataRow.Field<string>("SearchType")
                };
                var awarenessLastSendDateRequest = new AwarenessLastSendDateRequest { UserId = userId };
                awarenessLastSendDateRequest.AwarenessIds.Add(alertId);
                var lastSendDates = _awarenessLastSendDateProvider.GetDates(awarenessLastSendDateRequest);
                if (lastSendDates.HasItem())
                {
                    homepageAwareness.LastAlertSentDate = lastSendDates.First().LastSendDate;
                }
                var searchInformation = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(dataRow.Field<string>("SearchInfo")));
                if (searchInformation != null && !string.IsNullOrWhiteSpace(searchInformation.ComprehensiveSearchBreadcrumb))
                {
                    homepageAwareness.Filters.AddRange(GetFilters(searchInformation.ComprehensiveSearchBreadcrumb, userId));
                }
                homepageAwareness.AlertSearchInformation.AddRange(_alertSearchInformationParser.Parse(dataRow.Field<string>("SearchInfo"), homepageAwareness.SearchType));
                return homepageAwareness;
            }
            return null;
        }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns filters
        /// </returns>
        private ICollection<string> GetFilters(string searchInformation, int userId)
        {
            var filters = new List<string>();
            var advanceFilters = JsonConvert.DeserializeObject<List<AdvanceFilter>>(searchInformation);
            _breadcrumbTextGenerator.UserId = userId;
            foreach (var advanceFilter in advanceFilters)
            {
                _breadcrumbTextGenerator.Filters.AddRange(advanceFilter.Filters);
                filters.Add(_breadcrumbTextGenerator.GetBreadcrumbText());
                _breadcrumbTextGenerator.Filters.Clear();
            }
            return filters;
        }

        #endregion
    }
}
