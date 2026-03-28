using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source manager class
    /// </summary>
    public class HomepageTemplateSourceManager : BusinessBase, IHomepageTemplateSourceManager
    {
        #region Member variables

        /// <summary>
        /// Homepage template source repository
        /// </summary>
        private readonly IHomepageTemplateSourceRepository _homepageTemplateSourceRepository;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateSourceManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateSourceRepository">The homepage template source repository.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        public HomepageTemplateSourceManager(string subSiteCode, IHomepageTemplateSourceRepository homepageTemplateSourceRepository, ISourceInformationProvider sourceInformationProvider)
        {
            _homepageTemplateSourceRepository = homepageTemplateSourceRepository;
            _sourceInformationProvider = sourceInformationProvider;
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
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template source
        /// </returns>
        public string AddHomepageTemplateSource(AddHomepageTemplateSourceRequest requestData)
        {
            string status;
            if (requestData == null)
            {
                return null;
            }
            var isMaxLimitToAddSourceReached = IsMaxLimitToAddSourceOnHomepageTemplateReached(requestData.HomepageTemplateId);
            if (!isMaxLimitToAddSourceReached)
            {
                var homepageTemplateSourceRequest = new HomepageTemplateSource { HomepageTemplateId = requestData.HomepageTemplateId, TitleId = requestData.TitleId, SiteId = requestData.SiteId };
                var isSourceAlreadyExist = _homepageTemplateSourceRepository.IsSourceAlreadyExist(homepageTemplateSourceRequest);
                if (isSourceAlreadyExist)
                {
                    status = ResponseStatus.SourceAlreadyExist;
                }
                else
                {
                    _homepageTemplateSourceRepository.AddHomepageTemplateSource(homepageTemplateSourceRequest);
                    status = ResponseStatus.Success;
                }
            }
            else
            {
                status = ResponseStatus.MaxLimitReached;
            }
            return status;
        }

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void DeleteHomepageTemplateSource(DeleteHomepageTemplateSourceRequest requestData)
        {
            if (requestData == null)
            {
                return;
            }
            _homepageTemplateSourceRepository.DeleteHomepageTemplateSource(requestData.TitleId, requestData.HomepageTemplateId, requestData.SiteId, requestData.CompanyId);
        }

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return list of Homepage template source 
        /// </returns>
        public ICollection<HomepageTemplateSourceListResponse> GetHomepageTemplateSourceList(HomepageTemplateSourceRequest requestData)
        {
            var response = new List<HomepageTemplateSourceListResponse>();
            if (requestData == null)
            {
                return response;
            }
            var titlesInformation = _homepageTemplateSourceRepository.GetTitlesInformation(requestData.HomepageTemplateId, requestData.CompanyId);
            var titleIds = titlesInformation.Select(t => t.TitleId).ToList();
            if (titleIds.Count > 0)
            {
                _sourceInformationProvider.PublicationTitleIds.Clear();
                _sourceInformationProvider.PublicationTitleIds.AddRange(titleIds);
                _sourceInformationProvider.UserId = requestData.LoggedInUserId;
                var sourceItems = _sourceInformationProvider.GetSourceInformation();
                if (sourceItems != null)
                {
                    response = titlesInformation.Select(title => new HomepageTemplateSourceListResponse { HomepageTemplateSourceId = title.Id, TitleId = title.TitleId, SiteId = title.SiteId, SiteCode = title.SiteCode, SourceName = sourceItems.Where(source => source.Id == title.TitleId).Select(source => source.Title).FirstOrDefault() }).ToList();
                }
            }
            return response;
        }

        /// <summary>
        /// Determines whether maximum limit to add source on homepage template reached.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if max limit to add source reached else false 
        /// </returns>
        public bool IsMaxLimitToAddSourceOnHomepageTemplateReached(int homepageTemplateId)
        {
            var status = false;
            var addedSourceCount = _homepageTemplateSourceRepository.GetSourceCountAddedOnHomepageTemplate(homepageTemplateId);
            if (addedSourceCount >= ConfigurationParameter.MaxPinnedSourcesOnHomepage)
            {
                status = true;
            }
            return status;
        }

        #endregion
    }
}
