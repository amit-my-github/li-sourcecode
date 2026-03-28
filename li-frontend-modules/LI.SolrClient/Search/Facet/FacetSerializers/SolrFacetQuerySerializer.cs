using LI.SolrClient.Query.QuerySerializers;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Solr facet query serializer class
    /// </summary>
    public class SolrFacetQuerySerializer : BaseFacetSerializer<SolrFacetQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFacetQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public SolrFacetQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetQuery facet)
        {
            yield return new KeyValuePair<string, string>(QueryStringParameter.FacetQuery, GetFacetQuery(facet));
        }

        /// <summary>
        /// Gets the facet query.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns facet query
        /// </returns>
        private string GetFacetQuery(SolrFacetQuery facet)
        {
            var facetParameters = string.Empty;
            if (!string.IsNullOrWhiteSpace(facet.Key))
            {
                var parameters = new StringBuilder();
                if (facet.ExcludedTags.Any())
                {   
                    parameters.Append(string.Format(CultureInfo.InvariantCulture, "ex={0} ", string.Join(",",facet.ExcludedTags)));
                }
                parameters.Append(string.Format(CultureInfo.InvariantCulture, "key=\"{0}\"", facet.Key));
                facetParameters = string.Format(CultureInfo.InvariantCulture, "{{!{0}}}", parameters.ToString());
            }
            return (!string.IsNullOrWhiteSpace(facetParameters) ? facetParameters : string.Empty) + _serializer.Serialize(facet.Query);
        }

        #endregion

    }
}
