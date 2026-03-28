using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Preview parser class
    /// </summary>
    public class PreviewParser : BusinessBase, IPreviewParser
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The dossier usage provider
        /// </summary>
        private readonly IDossierUsageProvider _dossierUsageProvider;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PreviewParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="dossierUsageProvider">The dossier usage provider.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        public PreviewParser(string subSiteCode, ICompanyRepository companyRepository, IDossierUsageProvider dossierUsageProvider, IFallbackStatusProvider fallbackStatusProvider)
        {
            _companyRepository = companyRepository;
            _dossierUsageProvider = dossierUsageProvider;
            _fallbackStatusProvider = fallbackStatusProvider;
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
            _dossierUsageProvider.SubSiteCode = subSiteCode;
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierUsageProvider.UiCultureCode = uiCultureCode;
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Source preview response
        /// </returns>
        public SourcePreviewResponse ParseResult(SolrDocument document, long? dossierId, int? userId, int? companyId)
        {
            var sourceId = document.GetValue<int?>(SearchIndex.SourceId);
            var displayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
            var sourceType = document.GetValue<string>(SearchIndex.SourceType);
            var resultDocumentType = string.Equals(document.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault(), DocumentVisibility.Catalog, StringComparison.OrdinalIgnoreCase) ? ResultDocumentType.Catalog : ResultDocumentType.Source;
            var response = new SourcePreviewResponse
            {
                Id = sourceId ?? 0,
                Title = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)).Trim(),
                DisplayCode = displayCode,
                Publisher = document.GetValue<string>(SearchIndex.Publisher),
                Summary = document.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)),
                IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn),
                Authors = document.GetValue<string[]>(SearchIndex.Authors)
            };
            if (string.Equals(sourceType, SourceType.Journal, StringComparison.Ordinal))
            {
                var issueNumber = document.GetValue<string>(SearchIndex.IssueNumber);
                var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
                if (!string.IsNullOrWhiteSpace(issueNumber) && datePublication.HasValue)
                {
                    response.FormattedIssueNumber = IssueNumber.Format(issueNumber);
                    response.FormattedPublicationDate = CultureHelper.GetShortDate(UiCultureCode, datePublication.Value.ToUniversalTime());
                }
            }
            var sourceHf = document.GetValue<string[]>(LanguageField.GetSourceHfField(UiCultureCode));
            response.HierarchyBreadcrumb = SourceUtility.GetHierarchyBreadcrumb(sourceHf);
            var lawAreas = document.GetValue<string[]>(LanguageField.GetLawAreaField(UiCultureCode));
            if (lawAreas != null)
            {
                response.LawAreas = lawAreas.ToList();
            }
            var dateCommencement = document.GetValue<DateTime?>(SearchIndex.DateCommencement);
            if (dateCommencement.HasValue)
            {
                response.PublicationStart = dateCommencement.Value.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
            }
            var dateWithdrawal = document.GetValue<DateTime?>(SearchIndex.DateWithdrawal);
            if (dateWithdrawal.HasValue)
            {
                response.PublicationEnd = dateWithdrawal.Value.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
            }
            if (!string.Equals(resultDocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase))
            {
                var url = document.GetValue<string>(SearchIndex.Url);
                response.ShowAllResultsLink = SourceUtility.IsSearchableSource(url) || SourceUtility.IsDigibiebSource(url);
                response.ShowAlertLink = response.ShowAllResultsLink.Value;
                var documentId = document.GetValue<string>(SearchIndex.Id);
                SetRelatedDossiers(dossierId, userId, documentId, response);
                SetFallbackStatus(displayCode, response, document, companyId);
            }
            else
            {
                SetRelatedDossiers(dossierId, userId, document.GetValue<string>(SearchIndex.Id), response);
            }
            return response;
        }

        /// <summary>
        /// Sets the related dossiers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="response">The response.</param>
        private void SetRelatedDossiers(long? dossierId, int? userId, string documentId, SourcePreviewResponse response)
        {
            if (userId.HasValue && !string.IsNullOrWhiteSpace(documentId))
            {
                response.RelatedCollections = _dossierUsageProvider.GetRelatedDossiers(userId.Value, documentId);
                if (response.RelatedCollections.HasItem() && dossierId.HasValue && dossierId.Value > 0)
                {
                    var currentDossierCollection = response.RelatedCollections.FirstOrDefault(x => x.Id == dossierId.Value);
                    if (currentDossierCollection != null)
                    {
                        response.RelatedCollections.Remove(currentDossierCollection);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the fallback status.
        /// </summary>
        /// <param name="displayCode">The display code.</param>
        /// <param name="response">The response.</param>
        /// <param name="document">The document.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetFallbackStatus(string displayCode, SourcePreviewResponse response, SolrDocument document, int? companyId)
        {
            _fallbackStatusProvider.Sources.Clear();
            _fallbackStatusProvider.Sources.Add(displayCode);
            _fallbackStatusProvider.Publisher = document.GetValue<string>(SearchIndex.Publisher);
            _fallbackStatusProvider.IsKluwerEipEnabledForCompany = companyId.HasValue ? _companyRepository.GetKluwerStatus(companyId.Value) : null;
            response.IsFallbackOn = _fallbackStatusProvider.GetStatus();
            response.IsBook = SourceUtility.IsBook(document.GetValue<string>(SearchIndex.SourceType));
        }

        #endregion

    }
}