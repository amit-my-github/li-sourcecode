using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Default facet serializer class
    /// </summary>
    public class DefaultFacetSerializer : ISolrFacetSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializers
        /// </summary>
        private readonly AggregateFacetSerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultFacetSerializer" /> class.
        /// </summary>
        /// <param name="querySerializer">The query serializer.</param>
        /// <param name="fieldSerializer">The field serializer.</param>
        public DefaultFacetSerializer(ISolrQuerySerializer querySerializer, ISolrFieldSerializer fieldSerializer)
        {
            _serializer = new AggregateFacetSerializer(new ISolrFacetSerializer[] {
                new SolrFacetQuerySerializer(querySerializer),
                new SolrFacetFieldSerializer(),
                new SolrFacetPivotSerializer(),
                new SolrJsonFacetSerializer(fieldSerializer, querySerializer),
                new SolrFacetRangeSerializer(fieldSerializer)
            });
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
            return _serializer.CanHandleType(facetType);
        }

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Return serialize form of facet
        /// </returns>
        public IEnumerable<KeyValuePair<string, string>> Serialize(object facet)
        {
            return _serializer.Serialize(facet);
        }

        #endregion
    }
}
