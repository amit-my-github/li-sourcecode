using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;

namespace LI.BusinessLayer.Test.Common
{
    /// <summary>
    /// Query serializer class
    /// </summary>
    public static class QuerySerializer
    {
        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns string conversion of query</returns>
        public static string Serialize(object query)
        {
            var serializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            return serializer.Serialize(query);
        }
    }
}
