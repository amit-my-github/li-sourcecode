using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Book metadata provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookMetadataProvider" />
    /// <seealso cref="BusinessBase" />
    public class BookMetadataProvider : BusinessBase, IBookMetadataProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        #endregion

        #region region Properties 

        /// <summary>
        /// Gets or sets a value indicating whether this instance is open access book.
        /// </summary>
        /// <value>
        /// true instance indicate that this is open access book; otherwise not.
        /// </value>
        public bool IsOpenAccessBook { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookMetadataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        public BookMetadataProvider(string subSiteCode, ISolrSearcher solrSearcher, IPublisherRepository publisherRepository)
        {
            _solrSearcher = solrSearcher;
            _publisherRepository = publisherRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        

        /// <summary>
        /// Gets the books information.
        /// </summary>
        /// <param name="productIds">The product ids.</param>
        /// <returns></returns>
        public ICollection<BasketProductMetadata> GetBooksInformation(ICollection<string> productIds)
        {
            var booksInformation = new List<BasketProductMetadata>();
            if (productIds != null && productIds.Count > 0)
            {
                var publishers = _publisherRepository.GetPublishersForAcademicBookshop();
                if (publishers != null && publishers.Count > 0)
                {
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Start = 0,
                        Rows = productIds.Count,
                        Fields = new[] { SearchIndex.Id, SearchIndex.PrimaryTitle, SearchIndex.IsbnIssn, SearchIndex.BookPrice, SearchIndex.Publisher, SearchIndex.Authors },
                        FilterQueries = new List<ISolrQuery>
                        {
                            new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, productIds) {Operator = QueryOperator.Or},
                            new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                            new SolrRangeQuery<float?>(SearchIndex.BookPrice, IsOpenAccessBook ? BookPrice.MinimumAcademicBookshopPrice : BookPrice.MinimumPrice, null),
                            new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                            new SolrMultipleValueFieldQuery(SearchIndex.Publisher, publishers) {Operator = QueryOperator.Or}
                        }
                    };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
                    {
                        foreach (var sourceDocument in result.Documents)
                        {
                            var basketProductMetadata = new BasketProductMetadata
                            {
                                DocumentId = sourceDocument.GetValue<string>(SearchIndex.Id),
                                PrimaryTitle = sourceDocument.GetValue<string>(SearchIndex.PrimaryTitle),
                                Publisher = sourceDocument.GetValue<string>(SearchIndex.Publisher),
                                Isbn = sourceDocument.GetValue<string>(SearchIndex.IsbnIssn),
                                Price = Convert.ToDecimal(sourceDocument.GetValue<float?>(SearchIndex.BookPrice), CultureInfo.InvariantCulture)
                            };
                            var authors = sourceDocument.GetValue<string[]>(SearchIndex.Authors);
                            if (authors.HasItem())
                            {
                                basketProductMetadata.Authors = string.Join(", ", authors);
                            }
                            booksInformation.Add(basketProductMetadata);
                        }
                    }
                }
            }
            return booksInformation;
        }

        #endregion
    }
}
