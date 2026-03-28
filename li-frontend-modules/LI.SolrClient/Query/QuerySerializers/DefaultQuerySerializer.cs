using LI.SolrClient.Query.FieldSerializers;
using System;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Default query serializer class
    /// </summary>
    public class DefaultQuerySerializer : ISolrQuerySerializer
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly AggregateQuerySerializer _serializer;

        #endregion
        
        #region Constructors & Finalizers

        #endregion
        
        #region Methods

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultQuerySerializer"/> class.
        /// </summary>
        /// <param name="fieldSerializer">The field serializer.</param>
        public DefaultQuerySerializer(ISolrFieldSerializer fieldSerializer)
        {
            _serializer = new AggregateQuerySerializer(new ISolrQuerySerializer[] {
                new FieldQuerySerializer(),
                new RegexFieldQuerySerializer(), 
                new StartWithQuerySerializer(),
                new ContainQuerySerializer(),
                new LocalParamsQuerySerializer(this), 
                new FunctionQuerySerializer(this), 
                new JoinQuerySerializer(this), 
                new BoostQuerySerializer(this),
                new NotQuerySerializer(this),
                new HasValueQuerySerializer(this),
                new MultipleValueFieldQuerySerializer(this),
                new NullableSolrDateRangeQuerySerializer(fieldSerializer),
                new SolrDateRangeQuerySerializer(fieldSerializer), 
                new RangeQuerySerializer(fieldSerializer),
                new MultipleCriteriaQuerySerializer(this), 
                new RawQuerySerializer(),
                new NoCacheQuerySerializer(this),
                new TagQuerySerializer(this)
            });
        }

        #endregion

        /// <summary>
        /// Determines whether this instance can handle the specified query type.
        /// </summary>
        /// <param name="queryType">Type of the query.</param>
        /// <returns>
        /// Returns true if handle; otherwise false
        /// </returns>
        public bool CanHandleType(Type queryType)
        {
            return _serializer.CanHandleType(queryType);
        }

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Return query in string format
        /// </returns>
        public string Serialize(object query)
        {
            return _serializer.Serialize(query);
        }
    }
}
