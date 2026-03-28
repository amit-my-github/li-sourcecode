using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Law browser special feature provider
    /// </summary>
    /// <seealso cref="ILawBrowserSpecialFeatureProvider" />
    public class LawBrowserSpecialFeatureProvider : BusinessBase, ILawBrowserSpecialFeatureProvider
    {
        #region Member variables

        /// <summary>
        /// The special feature document information provider
        /// </summary>
        private readonly ISpecialFeatureDocumentInformationProvider _specialFeatureDocumentInformationProvider;

        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawBrowserSpecialFeatureProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureDocumentInformationProvider">The special feature document information provider.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public LawBrowserSpecialFeatureProvider(string subSiteCode, ISpecialFeatureDocumentInformationProvider specialFeatureDocumentInformationProvider, ISpecialFeatureProvider specialFeatureProvider, IAppUserRepository appUserRepository)
        {
            _specialFeatureDocumentInformationProvider = specialFeatureDocumentInformationProvider;
            _specialFeatureProvider = specialFeatureProvider;
            _appUserRepository = appUserRepository;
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
            _specialFeatureDocumentInformationProvider.SubSiteCode = subSiteCode;
            _specialFeatureProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureDocumentInformationProvider.UiCultureCode = uiCultureCode;
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns law browser special features with some other details.
        /// </returns>
        public LawBrowserSpecialFeatureResponse GetSpecialFeatures(LawBrowserSpecialFeatureRequest request)
        {
            LawBrowserSpecialFeatureResponse response = null;
            if (request?.UserId > 0)
            {
                var companyId = _appUserRepository.GetCompanyId(request.UserId);
                if (companyId.HasValue && companyId.Value > 0)
                {
                    var document = GetDocument(request, companyId.Value);
                    if (document != null)
                    {
                        response = new LawBrowserSpecialFeatureResponse
                        {
                            SearchNumber = document.GetValue<string>(SearchIndex.SearchNumber),
                            ArticleNumber = GetArticleNumber(document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)))
                        };
                        response.SpecialFeatureLinks.AddRange(GetSpecialFeatureLinks(document, request.UserId));
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return solr document.</returns>
        private SolrDocument GetDocument(LawBrowserSpecialFeatureRequest request, int companyId)
        {
            SolrDocument document = null;
            if (!string.IsNullOrWhiteSpace(request.DocumentId))
            {
                _specialFeatureDocumentInformationProvider.Reset();
                _specialFeatureDocumentInformationProvider.UserId = request.UserId;
                _specialFeatureDocumentInformationProvider.CompanyId = companyId;
                document = _specialFeatureDocumentInformationProvider.GetDocumentInformation(request.DocumentId);
            }
            return document;
        }
        
        /// <summary>
        /// Gets the article number.
        /// </summary>
        /// <param name="documentTitle">The document title.</param>
        /// <returns>Returns article number exist in document title.</returns>
        private static string GetArticleNumber(string documentTitle)
        {
            var articlNumberText = documentTitle;
            const string regexString = "(?<![\"\"\"“])(Art|Artikel|Art.)\\s+(?<ArtNumber>[0-9a-zA-Z.:/]+)(?![\"\"\"”])";
            var regexExp = new Regex(regexString, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            var regexMatch = regexExp.Match(documentTitle);
            if (regexMatch.Success)
            {
                var regexMatchingGroups = regexMatch.Groups["ArtNumber"];
                if (!string.IsNullOrWhiteSpace(regexMatchingGroups?.Value))
                {
                    articlNumberText = regexMatchingGroups.Value;
                }
            }
            return articlNumberText;
        }

        /// <summary>
        /// Gets the special feature links.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns special feature links of document
        /// </returns>
        private ICollection<SpecialFeatureLink> GetSpecialFeatureLinks(SolrDocument document, int userId)
        {
            _specialFeatureProvider.Reset();
            _specialFeatureProvider.SolrDocuments.Add(document);
            _specialFeatureProvider.LinkDisplayType = DocumentLinkDisplayType.All;
            _specialFeatureProvider.UserId = userId;
            var specialFeatures = _specialFeatureProvider.GetSpecialFeatures();
            var documentSpecialFeature = specialFeatures.HasItem() ? specialFeatures?.FirstOrDefault(x => string.Equals(document.GetValue<string>(SearchIndex.Id), x.Key, StringComparison.Ordinal) && x.Value.HasItem()).Value : null;
            return Mapper.Map<List<Data.SpecialFeatureLink>, List<SpecialFeatureLink>>(documentSpecialFeature?.ToList());
        }

        #endregion
    }
}
