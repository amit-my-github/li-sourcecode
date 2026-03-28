using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Boost query serializer class
    /// </summary>
    public class BoostQuerySerializer : BaseSolrQuerySerializer<SolrQueryBoost>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BoostQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public BoostQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public override string Serialize(SolrQueryBoost query)
        {
            return query != null ? string.Format(CultureInfo.InvariantCulture, "({0})^{1}", _serializer.Serialize(query.Query), query.Factor.ToString(CultureInfo.InvariantCulture.NumberFormat)) : string.Empty;
        }

        #endregion

        
    }
}
