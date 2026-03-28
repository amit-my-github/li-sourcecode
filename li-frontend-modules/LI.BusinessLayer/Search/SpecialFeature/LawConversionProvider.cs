using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILawConversionProvider" />
    public class LawConversionProvider : BusinessBase, ILawConversionProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The law conversion service client
        /// </summary>
        private readonly ILawConversionServiceClient _lawConversionServiceClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="lawConversionServiceClient">The law conversion service client.</param>
        public LawConversionProvider(string subSiteCode, ISolrSearcher solrSearcher, ILawConversionServiceClient lawConversionServiceClient)
        {
            _solrSearcher = solrSearcher;
            _lawConversionServiceClient = lawConversionServiceClient;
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
            _lawConversionServiceClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _lawConversionServiceClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law conversion response
        /// </returns>
        public LawConversionResponse GetLawConversionTable(LawConversionRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new List<string> { SearchIndex.SearchNumbers, SearchIndex.LawName}
                };
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    var document = result.Documents[0];
                    var searchNumber = document.GetValue<string[]>(SearchIndex.SearchNumbers).FirstOrDefault();
                    var fromLawName = document.GetValue<string>(SearchIndex.LawName);
                    if (!string.IsNullOrWhiteSpace(searchNumber))
                    {
                        return GetData(searchNumber, fromLawName);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        public Model.BusinessModel.Settings.LawConversionResponse GetLawConversions(int pageNumber, string searchText)
        {
            var data = _lawConversionServiceClient.GetLawConversions(pageNumber, searchText);
            var response = new Model.BusinessModel.Settings.LawConversionResponse();
            if (data != null && data.Results.HasItem())
            {
                foreach (var result in data.Results)
                {
                    var lawConversion = new Model.BusinessModel.Settings.LawConversion
                    {
                        FromSearchNumber = result.FromSearchNumber,
                        ToSearchNumber = result.ToSearchNumber,
                        FromLabel = result.FromLabel,
                        ToLabel = result.ToLabel,
                        FromLawName = result.FromLawName,
                        ToLawName = result.ToLawName,
                        Id = result.Id ?? 0
                    };
                    response.LawConversions.Add(lawConversion);
                }
                response.TotalCount = data.NumberOfResults;
            }
            return response;
        }

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the law conversion by identifier.
        /// </returns>
        public Model.BusinessModel.Settings.LawConversion GetLawConversionById(int id)
        {
            var data = _lawConversionServiceClient.GetLawConversionById(id);
            var lawConversion = new Model.BusinessModel.Settings.LawConversion();
            if (data != null && data.Results.HasItem())
            {
                var result = data.Results.First();
                if (!string.IsNullOrWhiteSpace(result.FromSearchNumber))
                {
                    var fromSearchNumber = result.FromSearchNumber.Split(new[] {'/'}, StringSplitOptions.RemoveEmptyEntries);
                    result.FromSearchNumber = fromSearchNumber[0];
                }
                if (!string.IsNullOrWhiteSpace(result.ToSearchNumber))
                {
                    var toSearchNumber = result.ToSearchNumber.Split(new[] {'/'}, StringSplitOptions.RemoveEmptyEntries);
                    result.ToSearchNumber = toSearchNumber[0];
                }
                lawConversion.FromSearchNumber = result.FromSearchNumber;
                lawConversion.ToSearchNumber = result.ToSearchNumber;
                lawConversion.FromLabel = result.FromLabel;
                lawConversion.ToLabel = result.ToLabel;
                lawConversion.FromLawName = result.FromLawName;
                lawConversion.ToLawName = result.ToLawName;
                lawConversion.Id = result.Id ?? 0;
                lawConversion.FromType = result.FromType;
                lawConversion.ToType = result.ToType;
                lawConversion.Comment = result.Comment;
                lawConversion.Subject = result.Subject;
                return lawConversion;
            }
            return null;
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <param name="fromLawName">Name of from law.</param>
        /// <returns>
        /// Returns Law conversion response
        /// </returns>
        private LawConversionResponse GetData(string searchNumber, string fromLawName)
        {
            var response = new LawConversionResponse
            {
                LawConversionText = fromLawName
            };
            var data = _lawConversionServiceClient.GetDataBySearchNumber(searchNumber);
            if (data != null && data.NumberOfResults > 0 && data.Results != null && data.Results.Count > 0)
            {
                fromLawName = data.Results.Select(x => x.FromLawName).First();
                response.ToLawName = data.Results.Select(x => x.ToLawName).First();
                response.LawConversionText = !string.IsNullOrWhiteSpace(response.ToLawName)
                    ? string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.LawConversionHeader, UiCultureCode), fromLawName, response.ToLawName)
                    : string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResourceManager.GetResource(TextResourceKeys.LawConversionHeader, UiCultureCode), fromLawName);
                var searchNumbers = new List<string>();
                searchNumbers.AddRange(data.Results.Select(x => x.FromSearchNumber).Distinct().ToList());
                searchNumbers.AddRange(data.Results.Select(x => x.ToSearchNumber).Distinct().ToList());
                var documents = GetDocuments(searchNumbers.Distinct().ToList());
                foreach (var item in data.Results)
                {
                    var lawConversion = new LawConversion
                    {
                        Subject = item.Subject,
                        FromLabel = item.FromLabel,
                        Comment = item.Comment,
                        CreationDate = CultureHelper.GetShortDate(UiCultureCode, item.CreationDate)
                    };
                    if (string.Equals(item.ToType, LawConversionType.Law, StringComparison.OrdinalIgnoreCase))
                    {
                        lawConversion.ToLabel = item.ToLabel;
                    }
                    else if (string.Equals(item.ToType, LawConversionType.Decree, StringComparison.OrdinalIgnoreCase))
                    {
                        lawConversion.ArticleAMvb = item.ToLabel;
                    }

                    var fromId = !string.IsNullOrWhiteSpace(item.FromSearchNumber) && documents != null ? documents.Find(SearchIndex.SearchNumbers, item.FromSearchNumber).FirstOrDefault() : null;
                    var toId = !string.IsNullOrWhiteSpace(item.ToSearchNumber) && documents != null ? documents.Find(SearchIndex.SearchNumbers, item.ToSearchNumber).FirstOrDefault() : null;
                    if (fromId != null)
                    {
                        lawConversion.FromUrl = DocumentUtility.GetDocumentUrl(fromId.GetValue<string>(SearchIndex.Id));
                    }
                    if (toId != null)
                    {
                        lawConversion.ToUrl = DocumentUtility.GetDocumentUrl(toId.GetValue<string>(SearchIndex.Id));
                    }
                    response.LawConversions.Add(lawConversion);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="searchNumbers">The search numbers.</param>
        /// <returns>
        /// Returns documents
        /// </returns>
        private IList<SolrDocument> GetDocuments(ICollection<string> searchNumbers)
        {
            var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.SearchNumbers, searchNumbers))
            {
                Start = 0,
                Rows = searchNumbers.Count,
                Fields = new List<string> { SearchIndex.Id, SearchIndex.SearchNumbers }
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents;
        }

        #endregion
    }
}
