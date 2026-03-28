using LI.SolrClient.Query;
using LI.SolrClient.Schema;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Query builder class
    /// </summary>
    public class QueryBuilder
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBuilder"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <exception cref="ArgumentNullException">query</exception>
        public QueryBuilder(ISolrQuery query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }
            Handler = Search.Handler.Select;
            Query = query;
            SolrCustomFields = new List<SolrField>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the handler (default=select).
        /// </summary>
        /// <value>
        /// The handler.
        /// </value>
        public string Handler { get; set; }

        /// <summary>
        /// Gets or sets the query (solr querystring=q).
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; private set; }

        /// <summary>
        /// Gets or sets the request handler (solr querystring=qt).
        /// </summary>
        /// <value>
        /// The request handler.
        /// </value>
        public string RequestHandler { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether echo parameters (solr querystring=echoParams - default none).
        /// </summary>
        /// <value>
        ///   <c>true</c> if echo parameters; otherwise, <c>false</c>.
        /// </value>
        public bool EchoParams { get; set; }
        
        /// <summary>
        /// Gets or sets the shard parameters.
        /// </summary>
        /// <value>
        /// The shard parameters.
        /// </value>
        public ShardParameters ShardParameters { get; set; }

        /// <summary>
        /// Gets or sets the start offset (solr querystring=start).
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int? Start { get; set; }

        /// <summary>
        /// Gets or sets the rows (solr querystring=rows).
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Gets or sets the query operator (solr querystring=q.op).
        /// </summary>
        /// <value>
        /// The query operator.
        /// </value>
        public string QueryOperator { get; set; }

        /// <summary>
        /// Gets or sets the default field (solr querystring=df).
        /// </summary>
        /// <value>
        /// The default field.
        /// </value>
        public string DefaultField { get; set; }

        /// <summary>
        /// Gets or sets the query parser (solr querystring=defType).
        /// </summary>
        /// <value>
        /// The query parser.
        /// </value>
        public string QueryParser { get; set; }

        /// <summary>
        /// Gets or sets the query fields (solr querystring=qf).
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<QueryField> QueryFields { get; set; }

        /// <summary>
        /// Gets or sets the fields to retrieve (solr querystring=fl).
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> Fields { get; set; }

        /// <summary>
        /// Gets or sets the filter queries (solr querystring=fq).
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<ISolrQuery> FilterQueries { get; set; }

        /// <summary>
        /// Gets or sets the facet.
        /// </summary>
        /// <value>
        /// The facet.
        /// </value>
        public FacetParameters Facet { get; set; }

        /// <summary>
        /// Gets or sets the order by.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// This parameter can be used to collapse - or group - documents by the unique values of a specified field. Included in the results are the number of
        /// records by document key and by field value
        /// </summary>
        public GroupingParameters Grouping { get; set; }

        /// <summary>
        /// Gets or sets the result collapsing.
        /// </summary>
        /// <value>
        /// The result collapsing.
        /// </value>
        public ResultCollapsingParameters ResultCollapsing { get; set; }

        /// <summary>
        /// Gets or sets the result expanding.
        /// </summary>
        /// <value>
        /// The result expanding.
        /// </value>
        public ResultExpandingParameters ResultExpanding { get; set; }

        /// <summary>
        /// Gets or sets the spellchecking.
        /// </summary>
        /// <value>
        /// The spellchecking.
        /// </value>
        public SpellcheckParameters Spellchecking { get; set; }

        /// <summary>
        /// Gets or sets the highlighting.
        /// </summary>
        /// <value>
        /// The highlighting.
        /// </value>
        public HighlightingParameters Highlighting { get; set; }

        /// <summary>
        /// Gets or sets the extra arbitrary parameters to be passed in the request querystring.
        /// </summary>
        /// <value>
        /// The extra parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> ExtraParams { get; set; }

        /// <summary>
        /// Gets or sets the extra queries.
        /// </summary>
        /// <value>
        /// The extra queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, ISolrQuery>> ExtraQueries { get; set; }

        /// <summary>
        /// Gets or sets the excluded filter queries (solr querystring=li.nofq).
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<ISolrQuery> ExcludedFilterQueries { get; set; }

        /// <summary>
        /// Gets or sets the caller (solr querystring=li.caller).
        /// </summary>
        /// <value>
        /// The caller.
        /// </value>
        public string Caller { get; set; }

        /// <summary>
        /// Gets or sets the solr custom fields.
        /// </summary>
        /// <value>
        /// The solr custom fields.
        /// </value>
        public ICollection<SolrField> SolrCustomFields { get; }

        /// <summary>
        /// Gets or sets the more like this parameters.
        /// </summary>
        /// <value>
        /// The more like this.
        /// </value>
        public MoreLikeThisParameters MoreLikeThis { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets the query.
        /// </summary>
        /// <param name="query">The query.</param>
        public void ResetQuery(ISolrQuery query)
        {
            Query = query;
        }

        #endregion
    }
}
