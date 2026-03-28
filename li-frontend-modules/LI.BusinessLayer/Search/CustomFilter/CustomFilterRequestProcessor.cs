using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Custom filter request processor class
    /// </summary>
    public class CustomFilterRequestProcessor : BusinessBase, ICustomFilterRequestProcessor
    {
        #region Member variables

        /// <summary>
        /// The preselection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The advance filter parser
        /// </summary>
        private readonly IAdvanceFilterParser _advanceFilterParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterRequestProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="advanceFilterParser">The advance filter parser.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public CustomFilterRequestProcessor(string subSiteCode, IAdvanceFilterParser advanceFilterParser, IPreSelectionProfilesRepository preSelectionProfilesRepository, ICompanyRepository companyRepository, ISubSiteInformation subSiteInformation)
        {
            AppliedCustomFilters = new List<CustomFilterDetail>();
            QueryFields = new List<string>();
            QueryParameters = new List<KeyValuePair<string, string>>();
            _advanceFilterParser = advanceFilterParser;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _companyRepository = companyRepository;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the key prefix.
        /// </summary>
        /// <value>
        /// The key prefix.
        /// </value>
        public string KeyPrefix { get; set; }

        /// <summary>
        /// Gets or sets the filter query.
        /// </summary>
        /// <value>
        /// The filter query.
        /// </value>
        public ISolrQuery FilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        public ICollection<CustomFilterDetail> AppliedCustomFilters { get; }

        /// <summary>
        /// Gets or sets the query fields.
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        public ICollection<string> QueryFields { get; }

        /// <summary>
        /// Gets the query parameters.
        /// </summary>
        /// <value>
        /// The query parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> QueryParameters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _advanceFilterParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _advanceFilterParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        public void Process(ICollection<int> customFilterIds)
        {
            AppliedCustomFilters.Clear();
            QueryParameters.Clear();
            FilterQuery = null;
            QueryFields.Clear();
            var filterQueries = new List<ISolrQuery>();
            if (customFilterIds.HasItem())
            {
                _preSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var customfilters = _preSelectionProfilesRepository.GetUserCustomFilters(UserId, customFilterIds, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
                if (customfilters.HasData())
                {
                    foreach (DataRow customfilter in customfilters.Tables[0].Rows)
                    {
                        var filter = new CustomFilterDetail
                        {
                            Id = customfilter.Field<int>("ID"),
                            Name = customfilter.Field<string>("Name")
                        };
                        AppliedCustomFilters.Add(filter);
                        var query = GenerateCustomFilterQuery(customfilter.Field<string>("ProfileData"), customfilter.Field<string>("TextFilterData"), customfilter.Field<int>("ID").ToString(CultureInfo.InvariantCulture));
                        if (query != null)
                        {
                            filterQueries.Add(query);
                        }
                    }
                }
            }
            FilterQuery = filterQueries.HasItem() ? new SolrMultipleCriteriaQuery(filterQueries, QueryOperator.Or) : null;
        }

        /// <summary>
        /// Processes the specified past profile data.
        /// </summary>
        /// <param name="pastProfileData">The past profile data.</param>
        /// <param name="isExternalCustomFilterUsed">if set to <c>true</c> if external custom filter used.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public void Process(string pastProfileData, bool isExternalCustomFilterUsed)
        {
            AppliedCustomFilters.Clear();
            QueryParameters.Clear();
            FilterQuery = null;
            QueryFields.Clear();
            var filterQueries = new List<ISolrQuery>();
            if (!string.IsNullOrWhiteSpace(pastProfileData))
            {
                using (var data = new DataSet {Locale = CultureInfo.InvariantCulture})
                {
                    var xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(pastProfileData);
                    using (var reader = new XmlNodeReader(xmlDocument))
                    {
                        data.ReadXml(reader);
                    }
                    if (data.HasData())
                    {
                        var query = GenerateCustomFilterQuery(data.Tables[0].Columns.Contains("MetaFilterData") ? data.Tables[0].Rows[0].Field<string>("MetaFilterData") : null, data.Tables[0].Columns.Contains("TextFilterData") ? data.Tables[0].Rows[0].Field<string>("TextFilterData") : null, "X");
                        if (query != null)
                        {
                            filterQueries.Add(query);
                        }
                        var isAllowInternalContent = _companyRepository.GetAccessCodeRelatedSettings(CompanyId).IsAllowInternalContent;
                        if (isAllowInternalContent && isExternalCustomFilterUsed && filterQueries.HasItem())
                        {
                            filterQueries.Add(new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeProvider.GetInternalContentAccessCode(CompanyId, SubSiteCode)));
                        }
                    }
                }
            }
            FilterQuery = filterQueries.HasItem() ? new SolrMultipleCriteriaQuery(filterQueries, QueryOperator.Or) : null;
        }

        /// <summary>
        /// Gets the advance filter query.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        public ISolrQuery GetAdvanceFilterQuery(ICollection<AdvanceFilter> advanceFilters)
        {
            return advanceFilters != null ? _advanceFilterParser.GetQuery(advanceFilters) : null;
        }

        /// <summary>
        /// Generates the custom filter query.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <param name="textFilterData">The text filter data.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private ISolrQuery GenerateCustomFilterQuery(string profileData, string textFilterData, string uniqueId)
        {
            var filterQueries = new List<ISolrQuery>();
            if (!string.IsNullOrWhiteSpace(profileData))
            {
                var navigationQuery = GetNavigationFilterQuery(profileData);
                if (navigationQuery != null)
                {
                    filterQueries.Add(navigationQuery);
                }
            }
            if (!string.IsNullOrWhiteSpace(textFilterData))
            {
                var textFilterQuery = GetTextFilterQuery(textFilterData, uniqueId);
                if (textFilterQuery != null)
                {
                    filterQueries.Add(textFilterQuery);
                }
            }
            return filterQueries.Count > 0 ? new SolrMultipleCriteriaQuery(filterQueries, QueryOperator.And) : null;
        }

        /// <summary>
        /// Gets the navigation filter query.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetNavigationFilterQuery(string profileData)
        {
            var filters = JsonConvert.DeserializeObject<List<AdvanceFilter>>(profileData);
            if (filters != null)
            {
                QueryFields.AddRange(filters.SelectMany(x => x.Filters).ToList());
            }
            return GetAdvanceFilterQuery(filters);
        }

        /// <summary>
        /// Gets the text filter query.
        /// </summary>
        /// <param name="textFilterData">The text filter data.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetTextFilterQuery(string textFilterData, string uniqueId)
        {
            var filterQueries = new List<ISolrQuery>();
            var textFilters = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(textFilterData);
            if (textFilters != null && textFilters.Count > 0)
            {
                foreach (var textFilter in textFilters)
                {
                    if (textFilter.Value != null)
                    {
                        var queryConstructor = SearchConfigurationManager.GetPersonalFilterQuery(new ApplicationParameter { UserQuery = textFilter.Value.SearchText, NotQuery = textFilter.Value.NotText, QueryOperator = textFilter.Value.IsExtendedSearch ? QueryOperator.Or : string.Empty, BooleanWildcardSearch = string.Equals(textFilter.Value.ThesaurusOption, ThesaurusOption.BooleanWildcard, StringComparison.OrdinalIgnoreCase), Language = UiCultureCode }, GetKeySuffix(textFilter.Key, uniqueId), SubSiteCode);
                        if (!string.IsNullOrWhiteSpace(queryConstructor?.Query))
                        {
                            filterQueries.Add(new SolrQuery(queryConstructor.Query));
                            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                            {
                                QueryParameters.AddRange(queryConstructor.QueryParameters);
                            }
                        }
                    }
                }
            }
            return filterQueries.Count > 0 ? new SolrMultipleCriteriaQuery(filterQueries, QueryOperator.Or) : null;
        }
        
        /// <summary>
        /// Gets the key suffix.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns key suffix
        /// </returns>
        private string GetKeySuffix(int key, string uniqueId)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2}", KeyPrefix ?? string.Empty, uniqueId, key.ToString(CultureInfo.InvariantCulture));
        }

        #endregion

    }
}