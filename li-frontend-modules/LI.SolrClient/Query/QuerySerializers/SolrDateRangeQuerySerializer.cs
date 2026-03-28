using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query.FieldSerializers;
using System.Linq;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Solr date range query serializer class
    /// </summary>
    public class SolrDateRangeQuerySerializer : BaseSolrQuerySerializer<SolrRangeQuery<SolrDate>>
    {
        #region Member variables

        /// <summary>
        /// The field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _fieldSerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrDateRangeQuerySerializer"/> class.
        /// </summary>
        /// <param name="fieldSerializer">The field serializer.</param>
        public SolrDateRangeQuerySerializer(ISolrFieldSerializer fieldSerializer)
        {
            _fieldSerializer = fieldSerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns query</returns>
        public override string Serialize(SolrRangeQuery<SolrDate> query)
        {
            return query != null ? RangeQuerySerializer.BuildRange(query.FieldName, SerializeSingle(query.From), SerializeSingle(query.To), query.InclusiveFrom, query.InclusiveTo) : string.Empty;
        }

        /// <summary>
        /// Serializes the single.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <returns>
        /// Returns serialize value
        /// </returns>
        private string SerializeSingle(object o)
        {
            return _fieldSerializer.Serialize(o).First().FieldValue;
        }

        #endregion
    }
}
