using LI.SolrClient.Exceptions;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
  /// <summary>
  /// Aggregate facet serializer class
  /// </summary>
  public class AggregateFacetSerializer : ISolrFacetSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializers
        /// </summary>
        private readonly ISolrFacetSerializer[] _serializers;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateFacetSerializer"/> class.
        /// </summary>
        /// <param name="serializers">The serializers.</param>
        public AggregateFacetSerializer(ISolrFacetSerializer[] serializers)
        {
            _serializers = serializers;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified facet type.
        /// </summary>
        /// <param name="facetType">Type of the facet.</param>
        /// <returns>
        /// Returns true if handle; otherwise false
        /// </returns>
        public bool CanHandleType(Type facetType)
        {
            return Array.Exists(_serializers, s => s.CanHandleType(facetType));
        }

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Return serialize form of facet
        /// </returns>
        /// <exception cref="SolrClientException"></exception>
        public IEnumerable<KeyValuePair<string, string>> Serialize(object facet)
        {
            if (facet == null)
                yield break;
            var t = facet.GetType();
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
            foreach (var s in _serializers)
                if (s.CanHandleType(t))
                {
                    foreach (var k in s.Serialize(facet))
                        yield return k;
                    yield break;
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            throw new SolrClientException(string.Format("Couldn't serialize facet '{0}' of type '{1}'", facet, t));
        }

        #endregion
    }
}
