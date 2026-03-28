using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Language;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Source;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using PublicationTitle = LI.Model.BusinessModel.Source.PublicationTitle;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Public source management class.
    /// </summary>
    public class PublicSourceManagement : BusinessBase, IPublicSourceManagement
    {
        #region Member variables

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        /// <summary>
        /// The public sources access repository
        /// </summary>
        private readonly IPublicSourcesAccessRepository _publicSourcesAccessRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The language list provider
        /// </summary>
        private readonly ILanguageListProvider _languageListProvider;

        /// <summary>
        /// The public sources language access repository
        /// </summary>
        private readonly IPublicSourcesLanguageAccessRepository _publicSourcesLanguageAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSourceManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="publicSourcesAccessRepository">The public sources access repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="languageListProvider">The language list provider.</param>
        /// <param name="publicSourcesLanguageAccessRepository">The public sources language access repository.</param>
        public PublicSourceManagement(string subSiteCode, IPublicationTitleRepository publicationTitleRepository, IPublicSourcesAccessRepository publicSourcesAccessRepository, ISubSiteInformation subSiteInformation, ILanguageListProvider languageListProvider, IPublicSourcesLanguageAccessRepository publicSourcesLanguageAccessRepository)
        {

            _publicSourcesAccessRepository = publicSourcesAccessRepository;
            _publicationTitleRepository = publicationTitleRepository;
            _subSiteInformation = subSiteInformation;
            _languageListProvider = languageListProvider;
            _publicSourcesLanguageAccessRepository = publicSourcesLanguageAccessRepository;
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
            _languageListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _languageListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <returns>
        /// Returns public source details.
        /// </returns>
        public ICollection<PublicSourceDetails> GetPublicSourceDetails()
        {
            List<PublicSourceDetails> publicationSources = null;
            _publicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var publicationSourceData = _publicationTitleRepository.GetAllPublicSourcesData();
            if (publicationSourceData.HasData())
            {
                publicationSources = new List<PublicSourceDetails>();
                var distinctRows = publicationSourceData.Tables[0].AsEnumerable()
                                                                  .Select(row => new
                                                                  {
                                                                      PublisherId = row.Field<int>("PublisherId"),
                                                                      PublisherName = row.Field<string>("PublisherName")
                                                                  })
                                                                  .Distinct().ToList();
                publicationSources.AddRange(from distinctRow in distinctRows
                                            select new PublicSourceDetails
                                            {
                                                PublisherId = distinctRow.PublisherId,
                                                PublisherName = distinctRow.PublisherName,
                                                PublicationTitles = publicationSourceData.Tables[0].AsEnumerable().Where(dr => dr.Field<int>("PublisherId") == distinctRow.PublisherId).Select(dr => new PublicationTitle
                                                {
                                                    Id = dr.Field<int>("Id"),
                                                    Name = !string.IsNullOrWhiteSpace(dr.Field<string>("Name")) && !string.IsNullOrWhiteSpace(dr.Field<string>("DisplayCode")) ? string.Equals(dr.Field<string>("Name"), dr.Field<string>("DisplayCode"), StringComparison.OrdinalIgnoreCase) ? dr.Field<string>("DisplayCode") : dr.Field<string>("DisplayCode") + " - " + dr.Field<string>("Name")
                                                        : !string.IsNullOrWhiteSpace(dr.Field<string>("DisplayCode")) ? dr.Field<string>("DisplayCode") : !string.IsNullOrWhiteSpace(dr.Field<string>("Name")) ? dr.Field<string>("Name") : string.Empty,
                                                    SubSites = GetMappedSubSitesDetail(dr),
                                                    Languages = GetMappedLanguagesDetail(dr)
                                                }).ToList()
                                            });
            }
            return publicationSources;
        }

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string SavePublicSourceMapping(ICollection<PublicSourceDetails> publicSourceDetails)
        {
            if (publicSourceDetails.HasItem())
            {
                if (!IsAuthorizedUpdateWithPublicationIds(publicSourceDetails) || !IsAuthorizedUpdateWithSubSiteIds(publicSourceDetails))
                {
                    return ResponseStatus.NoAccess;
                }
                var mappedPublicSourcesAccesses = PublicSourcesAccesses(publicSourceDetails, true);
                var unMappedPublicSourcesAccesses = PublicSourcesAccesses(publicSourceDetails, false);
                var publicSourcesMappingData = _publicSourcesAccessRepository.GetPublicSourcesMappingData();
                if (publicSourcesMappingData.HasItem())
                {
                    var mappedPublicSources = mappedPublicSourcesAccesses.Where(p => !publicSourcesMappingData.Any(p2 => p2.SiteID == p.SiteID && p2.PubTitleID == p.PubTitleID)).ToList();
                    if (mappedPublicSources.Any()) _publicSourcesAccessRepository.Add(mappedPublicSources);
                    var unMappedPublicSources = unMappedPublicSourcesAccesses.Where(p => publicSourcesMappingData.Any(p2 => p2.SiteID == p.SiteID && p2.PubTitleID == p.PubTitleID)).ToList();
                    if (unMappedPublicSources.Any()) _publicSourcesAccessRepository.Delete(unMappedPublicSources);
                }
                else
                {
                    if (mappedPublicSourcesAccesses.Any()) _publicSourcesAccessRepository.Add(mappedPublicSourcesAccesses);
                }

                var mappedPublicSourcesLanguageAccess = GetPublicSourceLanguageAccess(publicSourceDetails, true);
                var unmappedPublicSourcesLanguageAccess = GetPublicSourceLanguageAccess(publicSourceDetails, false);
                var publicSourceLanguageMappingData = _publicSourcesLanguageAccessRepository.GetPublicSourcesLanguagesMappingData();
                if (publicSourceLanguageMappingData.HasItem())
                {
                    var mappedLanguagePublicSources = mappedPublicSourcesLanguageAccess.Where(item => !publicSourceLanguageMappingData.Any(l => l.LanguageId == item.LanguageId && l.PublicationTitleId == item.PublicationTitleId)).ToList();
                    if (mappedLanguagePublicSources.Any()) _publicSourcesLanguageAccessRepository.Add(mappedLanguagePublicSources);
                    var unMappedLanguagePublicSources = unmappedPublicSourcesLanguageAccess.Where(item => publicSourceLanguageMappingData.Any(l => l.LanguageId == item.LanguageId && l.PublicationTitleId == item.PublicationTitleId)).ToList();
                    if (unMappedLanguagePublicSources.Any()) _publicSourcesLanguageAccessRepository.Delete(unMappedLanguagePublicSources);
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Public sources accesses.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <param name="isMapped">if set to <c>true</c> is mapped.</param>
        /// <returns>Returns mapped/unmapped public source accesses.</returns>
        private static ICollection<PublicSourcesAccess> PublicSourcesAccesses(IEnumerable<PublicSourceDetails> publicSourceDetails, bool isMapped)
        {
            var publicSourcesAccesses = (from publicSourceDetail in publicSourceDetails
                                         from publicationTitle in publicSourceDetail.PublicationTitles
                                         from subSite in publicationTitle.SubSites
                                         where subSite.IsMapped == isMapped
                                         select new PublicSourcesAccess
                                         {
                                             PubTitleID = publicationTitle.Id,
                                             SiteID = subSite.SubSiteId
                                         }).ToList();
            return publicSourcesAccesses;
        }
        /// <summary>
        /// Determines whether is authorized update with publication ids the specified public source details.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>Returns true is authorized publication ids else false.</returns>
        private bool IsAuthorizedUpdateWithPublicationIds(IEnumerable<PublicSourceDetails> publicSourceDetails)
        {
            _publicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var publicationSourceData = _publicationTitleRepository.GetAllPublicSourcesData();
            if (publicationSourceData != null && publicationSourceData.Tables.Count > 0 && publicationSourceData.Tables[0].Rows.Count > 0)
            {
                var publicationTitleIds = publicSourceDetails.Select(p => p.PublicationTitles.Select(p1 => p1.Id)).SelectMany(p3 => p3).ToList();
                if (publicationTitleIds.Exists(id => publicationSourceData.Tables[0].AsEnumerable().All(dr => dr.Field<int>("Id") != id)))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Determines whether is authorized update with sub site ids the specified public source details.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <returns>Returns true is authorized subsite ids else false.</returns>
        private bool IsAuthorizedUpdateWithSubSiteIds(IEnumerable<PublicSourceDetails> publicSourceDetails)
        {

            var subSiteInformation = _subSiteInformation.GetAllSubSites();
            var subSiteIds = publicSourceDetails.Select(s => s.PublicationTitles.Select(s1 => s1).SelectMany(s2 => s2.SubSites.Select(s3 => s3.SubSiteId))).SelectMany(s4 => s4).ToList();
            return !subSiteIds.Exists(id => subSiteInformation.All(dr => dr.Id != id));
        }

        /// <summary>
        /// Gets the Public source language access.
        /// </summary>
        /// <param name="publicSourceDetails">The public source details.</param>
        /// <param name="isMapped">if set to <c>true</c> it is mapped.</param>
        /// <returns>
        /// Returns the data of public source language access.
        /// </returns>
        private static ICollection<PublicSourcesLanguageAccess> GetPublicSourceLanguageAccess(IEnumerable<PublicSourceDetails> publicSourceDetails, bool isMapped)
        {
            var publicSourcesLanguageAccesses = (from publicSourceDetail in publicSourceDetails
                                                 from publicationTitle in publicSourceDetail.PublicationTitles
                                                 from language in publicationTitle.Languages
                                                 where language.IsMapped == isMapped
                                                 select new PublicSourcesLanguageAccess
                                                 {
                                                     PublicationTitleId = publicationTitle.Id,
                                                     LanguageId = language.LanguageId
                                                 }).ToList();
            return publicSourcesLanguageAccesses;
        }

        /// <summary>
        /// Gets the mapped languages detail.
        /// </summary>
        /// <param name="dr">The dr.</param>
        /// <returns>
        /// Returns the detail of mapped languages.
        /// </returns>
        private List<LanguageMapping> GetMappedLanguagesDetail(DataRow dr)
        {
            var languages = _languageListProvider.GetLanguageList();
            var publicationSourceLanguageAccess = _publicSourcesLanguageAccessRepository.GetPublicSourcesLanguagesMappingData();
            return languages.Select(l => new LanguageMapping
            {
                LanguageId = l.Id,
                LanguageCode = l.CultureCode,
                IsMapped = publicationSourceLanguageAccess.HasItem() && publicationSourceLanguageAccess.Any(x => x.LanguageId == l.Id && x.PublicationTitleId == dr.Field<int>("Id"))
            }).ToList();
        }

        /// <summary>
        /// Gets the mapped sub sites detail.
        /// </summary>
        /// <param name="dr">The dr.</param>
        /// <returns>
        /// Returns the detail of mapped sub sites.
        /// </returns>
        private List<SubSiteMapper> GetMappedSubSitesDetail(DataRow dr)
        {
            var subSiteInformation = _subSiteInformation.GetAllSubSites();
            var publicationSourceAccess = _publicSourcesAccessRepository.GetPublicSourcesMappingData();
            return subSiteInformation.Select(s => new SubSiteMapper
            {
                SubSiteId = s.Id,
                SubSiteCode = s.Code,
                IsMapped = publicationSourceAccess.HasItem() && publicationSourceAccess.Any(p => p.SiteID == s.Id && p.PubTitleID == dr.Field<int>("Id"))
            }).ToList();
        }

        #endregion
    }
}
