using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// More like this parameters class see: https://lucene.apache.org/solr/guide/6_6/morelikethis.html
    /// </summary>
    public class MoreLikeThisParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoreLikeThisParameters"/> class.
        /// </summary>
        public MoreLikeThisParameters()
        {
            Fields = new List<string>();
            QueryFields = new List<QueryField>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the fields. (solr querystring = mlt.fl)
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<string> Fields { get; private set; }

        /// <summary>
        /// Gets or sets the minimum term frequency. (solr querystring = mlt.mintf)
        /// </summary>
        /// <value>
        /// The minimum term frequency.
        /// </value>
        public int? MinimumTermFrequency { get; set; }

        /// <summary>
        /// Gets or sets the minimum document frequency. (solr querystring = mlt.mindf)
        /// </summary>
        /// <value>
        /// The minimum document frequency.
        /// </value>
        public int? MinimumDocumentFrequency { get; set; }

        /// <summary>
        /// Gets or sets the maximum document frequency. (solr querystring = mlt.maxdf)
        /// </summary>
        /// <value>
        /// The maximum document frequency.
        /// </value>
        public int? MaximumDocumentFrequency { get; set; }

        /// <summary>
        /// Gets or sets the minimum length of the word. (solr querystring = mlt.minwl)
        /// </summary>
        /// <value>
        /// The minimum length of the word.
        /// </value>
        public int? MinimumWordLength { get; set; }

        /// <summary>
        /// Gets or sets the maximum length of the word. (solr querystring = mlt.maxwl)
        /// </summary>
        /// <value>
        /// The maximum length of the word.
        /// </value>
        public int? MaximumWordLength { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of query terms. (solr querystring = mlt.maxqt)
        /// </summary>
        /// <value>
        /// The maximum number of query terms.
        /// </value>
        public int? MaximumNumberOfQueryTerms { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of tokens to parse. (solr querystring = mlt.maxntp)
        /// </summary>
        /// <value>
        /// The maximum number of tokens to parse.
        /// </value>
        public int? MaximumNumberOfTokensToParse { get; set; }

        /// <summary>
        /// Gets or sets the boost. (solr querystring = mlt.boost)
        /// </summary>
        /// <value>
        /// The boost.
        /// </value>
        public bool? Boost { get; set; }

        /// <summary>
        /// Gets or sets the query fields. These fields must also be specified in mlt.fl. (solr querystring = mlt.qf).
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        public ICollection<QueryField> QueryFields { get; private set; }

        /// <summary>
        /// Gets or sets the include match. (solr querystring = mlt.match.include).
        /// </summary>
        /// <value>
        /// The include match.
        /// </value>
        public bool? IncludeMatch { get; set; }

        /// <summary>
        /// Gets or sets the match offset. (solr querystring = mlt.match.offset).
        /// </summary>
        /// <value>
        /// The match offset.
        /// </value>
        public int? MatchOffset { get; set; }

        /// <summary>
        /// Gets or sets the interesting terms.(solr querystring = mlt.interestingTerms).
        /// </summary>
        /// <value>
        /// The interesting terms.
        /// </value>
        public string InterestingTerms { get; set; }

        #endregion
    }
}
