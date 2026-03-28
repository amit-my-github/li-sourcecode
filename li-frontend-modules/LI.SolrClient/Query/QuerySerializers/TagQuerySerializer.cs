using System.Collections.Generic;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Tag query serializer class
    /// </summary>
    public class TagQuerySerializer : BaseSolrQuerySerializer<SolrTagQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TagQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public TagQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Return query in string format
        /// </returns>
        public override string Serialize(SolrTagQuery query)
        {
            return query != null ? _serializer.Serialize(new SolrLocalParamsQuery(query.Query, GetTagLocalParameter(query.Tags))) : string.Empty;
        }

        /// <summary>
        /// Gets the tag local parameter.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetTagLocalParameter(ICollection<string> tags)
        {
            return tags != null && tags.Count > 0 ? string.Format(CultureInfo.InvariantCulture, "{{!tag={0}}}", string.Join(",", tags)) : string.Empty;
        }

        #endregion
    }
}
