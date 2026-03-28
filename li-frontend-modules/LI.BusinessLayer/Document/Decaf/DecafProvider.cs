using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using DecafData = LI.Model.BusinessModel.Documents.DecafData;
using DecafDetails = LI.Model.BusinessModel.Documents.DecafDetails;
using DocumentMetadata = LI.BusinessLayer.Document.Data.DocumentMetadata;

namespace LI.BusinessLayer.Document.Decaf
{
    /// <summary>
    /// Decisions, claims, arguments and facts related information provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDecafProvider" />
    public class DecafProvider : BusinessBase, IDecafProvider
    {
        #region Member variables

        /// <summary>
        /// The decaf client
        /// </summary>
        private readonly IDecafClient _decafClient;

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="decafClient">The decaf client.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public DecafProvider(string subSiteCode, IDecafClient decafClient, IPublicationTitlesRepository publicationTitlesRepository, ISolrSearcher solrSearcher, ISubSiteInformation subSiteInformation)
        {
            _decafClient = decafClient;
            _publicationTitlesRepository = publicationTitlesRepository;
            _solrSearcher = solrSearcher;
            _subSiteInformation = subSiteInformation;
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
            _decafClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _decafClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <param name="decafRequest">The decaf request.</param>
        /// <returns>
        /// Returns the decaf information.
        /// </returns>
        public DecafInformation GetDecafInformation(DecafRequest decafRequest)
        {
            var decafInformation = new DecafInformation();
            if (decafRequest != null && decafRequest.DocumentIds.HasItem() && decafRequest.UserId > 0 && decafRequest.CompanyId > 0)
            {
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                decafInformation.IsAccessible = _publicationTitlesRepository.GetDecafAccessCodeCount(decafRequest.CompanyId, decafRequest.UserId, siteId) > 0;
                if (decafInformation.IsAccessible)
                {
                    var documentDetails = GetDocumentDetails(decafRequest.DocumentIds);
                    if (documentDetails.HasItem())
                    {
                        var searchNumbers = documentDetails.Where(x => !string.IsNullOrWhiteSpace(x.SearchNumber)).Select(x => x.SearchNumber).ToList();
                        if (searchNumbers.HasItem())
                        {
                            var token = _decafClient.GetAccessToken();
                            if (!string.IsNullOrWhiteSpace(token))
                            {
                                var decafDetails = new List<DecafMetadata>();
                                var response = _decafClient.GetInformation(searchNumbers, token);
                                if (response != null && response.DecafData.HasItem())
                                {
                                    foreach (var data in response.DecafData)
                                    {
                                        var decafMetadata = new DecafMetadata();
                                        var documentData = documentDetails.FirstOrDefault(x => string.Equals(x.SearchNumber, data.Id, StringComparison.OrdinalIgnoreCase));
                                        if (documentData != null)
                                        {
                                            var baseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InViewRequestUrl, SubSiteCode);
                                            decafMetadata.DocumentId = documentData.DocumentId;
                                            decafMetadata.InViewRequestUrl = string.Format(CultureInfo.InvariantCulture, baseUrl, documentData.SearchNumber.ToUrlEncode());
                                            SetDecafData(data, decafMetadata);
                                        }
                                        decafDetails.Add(decafMetadata);
                                    }
                                    decafInformation.DecafMetadata.AddRange(decafDetails);
                                }
                            }
                        }
                    }
                }
            }
            return decafInformation;
        }

        /// <summary>
        /// Sets the decaf data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="decafMetadata">The decaf meta data.</param>
        private static void SetDecafData(DecafResponseMetadata data, DecafMetadata decafMetadata)
        {
            if (data.Claims.HasItem())
            {
                var decafClaims = data.Claims.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).ToList();
                decafMetadata.Claims.AddRange(ParseDecafData(decafClaims));
            }
            if (data.LegalGrounds.HasItem())
            {
                var decafLegalGrounds = data.LegalGrounds.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).ToList();
                decafMetadata.LegalGrounds.AddRange(ParseDecafData(decafLegalGrounds));
            }
            if (data.Particularities.HasItem())
            {
                var decafParticularities = data.Particularities.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).ToList();
                decafMetadata.Particularities.AddRange(ParseDecafData(decafParticularities));
            }
        }

        /// <summary>
        /// Parses the decaf data.
        /// </summary>
        /// <param name="decafResponse">The decaf response.</param>
        /// <returns>
        /// Returns collection of decaf data.
        /// </returns>
        private static ICollection<DecafData> ParseDecafData(ICollection<Data.DecafData> decafResponse)
        {
            var decafData = new List<DecafData>();
            if (decafResponse.Count > 0)
            {
                SetDecafInformation(decafResponse, decafData);
            }
            return decafData;
        }

        /// <summary>
        /// Sets the decaf information.
        /// </summary>
        /// <param name="decafResponse">The decaf response.</param>
        /// <param name="decafData">The decaf data.</param>
        private static void SetDecafInformation(ICollection<Data.DecafData> decafResponse, List<DecafData> decafData)
        {
            foreach (var decaf in decafResponse)
            {
                var decafDetail = new DecafData
                {
                    Label = decaf.CustomAttributes.FirstOrDefault(x => string.Equals(x.Key, "label", StringComparison.OrdinalIgnoreCase))?.Value,
                    Outcome = GetOutcome(decaf.CustomAttributes.FirstOrDefault(x => string.Equals(x.Key, "outcome", StringComparison.OrdinalIgnoreCase))?.Value)
                };
                var legalGrounds = decaf.LegalGrounds.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).Select(x => x.CustomAttributes).ToList();
                SetDecafDetails(decafDetail, legalGrounds);
                var claims = decaf.Claims.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).Select(x => x.CustomAttributes).ToList();
                SetDecafDetails(decafDetail, claims);
                var particularities = decaf.Particularities.Where(x => x.CustomAttributes != null && x.CustomAttributes.Count > 0).Select(x => x.CustomAttributes).ToList();
                SetDecafDetails(decafDetail, particularities);
                if (!string.IsNullOrWhiteSpace(decafDetail.Label))
                {
                    decafData.Add(decafDetail);
                }
            }
        }

        /// <summary>
        /// Sets the decaf details.
        /// </summary>
        /// <param name="decafDetail">The decaf detail.</param>
        /// <param name="decafMetadata">The decaf metadata.</param>
        private static void SetDecafDetails(DecafData decafDetail, List<ICollection<CustomMetadata>> decafMetadata)
        {
            if (decafMetadata.HasItem())
            {
                foreach (var customAttributes in decafMetadata)
                {
                    var details = new DecafDetails
                    {
                        Label = customAttributes.FirstOrDefault(x => string.Equals(x.Key, "label", StringComparison.OrdinalIgnoreCase))?.Value,
                        Outcome = GetOutcome(customAttributes.FirstOrDefault(x => string.Equals(x.Key, "outcome", StringComparison.OrdinalIgnoreCase))?.Value)
                    };
                    if (!string.IsNullOrWhiteSpace(details.Label))
                    {
                        decafDetail.DecafDetails.Add(details);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the outcome.
        /// </summary>
        /// <param name="outcome">The outcome.</param>
        /// <returns>Return outcome value</returns>
        private static string GetOutcome(string outcome)
        {
            var finalOutcome = string.Empty;
            if (string.Equals(outcome, DecafOutcome.Positive, StringComparison.OrdinalIgnoreCase))
            {
                finalOutcome = DecafOutcome.Positive;
            }

            if (string.Equals(outcome, DecafOutcome.Negative, StringComparison.OrdinalIgnoreCase))
            {
                finalOutcome = DecafOutcome.Negative;
            }

            if (string.Equals(outcome, DecafOutcome.Neutral, StringComparison.OrdinalIgnoreCase))
            {
                finalOutcome = DecafOutcome.Neutral;
            }

            return finalOutcome;
        }

        /// <summary>
        /// Gets the document details.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns document details.
        /// </returns>
        private ICollection<DocumentMetadata> GetDocumentDetails(ICollection<string> documentIds)
        {
            var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds))
            {
                Start = 0,
                Rows = documentIds.Count,
                Fields = new[] { SearchIndex.SearchNumbers, SearchIndex.Id }
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var decafDetails = new List<DocumentMetadata>();
            if (result != null && result.Documents.HasItem())
            {
                foreach (var document in result.Documents)
                {
                    var searchNumber = Array.Find(document.GetValue<string[]>(SearchIndex.SearchNumbers), x => !string.IsNullOrWhiteSpace(x) && x.StartsWith($"{DocumentGroupType.Ecli}:", StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrWhiteSpace(searchNumber))
                    {
                        var documentMetadata = new DocumentMetadata
                        {
                            DocumentId = document.GetValue<string>(SearchIndex.Id),
                            SearchNumber = searchNumber
                        };
                        decafDetails.Add(documentMetadata);
                    }
                }
            }
            return decafDetails;
        }

        #endregion
    }
}