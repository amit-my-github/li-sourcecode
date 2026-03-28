using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Suggestion;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Suggestion
{
    /// <summary>
    /// Intersting term provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IInterestingTermProvider" />
    public class InterestingTermProvider : BusinessBase, IInterestingTermProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The maximum interesting term to show
        /// </summary>
        private const int MaxInterestingTermToShow = 8;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InterestingTermProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public InterestingTermProvider(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IDossierAuthorization dossierAuthorization, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _appUserRepository = appUserRepository;
            _dossierAuthorization = dossierAuthorization;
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
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the specified interesting term request.
        /// </summary>
        /// <param name="request">The interesting term request.</param>
        /// <returns>
        /// Returns interesting terms as response.
        /// </returns>
        public InterestingTermResponse GetTerms(InterestingTermRequest request)
        {
            InterestingTermResponse response = null;
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                response = new InterestingTermResponse { DocumentId = request.DocumentId };
                if (IsValidRequest(request))
                {
                    var companyId = _appUserRepository.GetCompanyId(request.UserId) ?? 0;
                    if (companyId > 0)
                    {
                        var queryConstructor = SearchConfigurationManager.GetMoreLikeThisQueryConstructor(SubSiteCode, UiCultureCode);
                        var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                        {
                            Handler = Handler.MoreLikeThis,
                            Fields = new List<string> { SearchIndex.Id },
                            Start = 0,
                            Rows = 0,
                            FilterQueries = GetFilterQueries(request, companyId),
                            ExtraParams = GetExtraParameters(queryConstructor)
                        };
                        var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                        var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                        response.Terms.AddRange(ParseResult(result));
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Validates the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns status of validating request.</returns>
        private bool IsValidRequest(InterestingTermRequest request)
        {
            if (request.UserId > 0)
            {
                if (request.DossierId == null)
                {
                    return true;
                }
                if (request.DossierId.Value > 0 && IsAuthorizeDossierAccess(request.UserId, request.DossierId.Value))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether is authorize dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// True, if is authorize dossier access; otherwise, false.
        /// </returns>
        private bool IsAuthorizeDossierAccess(int userId, long dossierId)
        {
            return _dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access);
        }

        /// <summary>
        /// Parses result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns intersting term list.
        /// </returns>
        private static ICollection<string> ParseResult(SolrResult result)
        {
            var interestingTerms = new List<string>();
            if (result != null && result.InterestingTerms.Count > 0)
            {
                interestingTerms.AddRange(GetFilteredInterestingTerm(result.InterestingTerms.Select(s => s.Term).ToList()));
            }
            return interestingTerms;
        }

        /// <summary>
        /// Filters the interesting term.
        /// </summary>
        /// <returns>Return filtered interesting term from result.</returns>
        private static ICollection<string> GetFilteredInterestingTerm(IEnumerable<string> terms)
        {
            var interestingTerms = new List<string>();
            var anyDigitOrSpecialCharacters = new Regex(TextAnalysisRegex.DigitOrSpecialCharacters, RegexOptions.Singleline, TimeSpan.FromSeconds(60));
            var filteredTerms = terms.Where(term => !anyDigitOrSpecialCharacters.IsMatch(term)).ToList();
            interestingTerms.AddRange(filteredTerms.Count > MaxInterestingTermToShow ? filteredTerms.Take(MaxInterestingTermToShow) : filteredTerms);
            return interestingTerms.OrderBy(s => s).ToList();
        }

        /// <summary>
        /// Gets the extra parameters.
        /// </summary>
        /// <returns>Returns extra parameters which has more like this parameters.</returns>
        private static ICollection<KeyValuePair<string, string>> GetExtraParameters(QueryConstructor queryConstructor)
        {
            var extraParameters = new List<KeyValuePair<string, string>>();
            if (queryConstructor.MoreLikeThisParameters.HasItem())
            {
                extraParameters.AddRange(queryConstructor.MoreLikeThisParameters);
            }
            return extraParameters;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access code filter query list based on request.
        /// </returns>
        private ICollection<ISolrQuery> GetFilterQueries(InterestingTermRequest request, int companyId)
        {
            var filterQueries = new List<ISolrQuery> { new SolrQuery(ConfigurationParameter.SearchVisibilityFilter) };
            if (request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                var dossierAccessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(request.UserId, companyId, request.DossierId.Value);
                if (!string.IsNullOrWhiteSpace(dossierAccessCodeFilter))
                {
                    filterQueries.Add(new SolrQuery(dossierAccessCodeFilter));
                }
            }
            else
            {
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId, companyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    filterQueries.Add(new SolrQuery(accessCodeFilter));
                }
            }
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
            {
                filterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
            }
            return filterQueries;
        }

        #endregion
    }
}
