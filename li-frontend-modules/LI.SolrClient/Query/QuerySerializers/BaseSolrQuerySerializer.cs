using System;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Base solr query serializer class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseSolrQuerySerializer<T> : ISolrQuerySerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified query type.
        /// </summary>
        /// <param name="queryType">Type of the query.</param>
        /// <returns>
        /// Returns true if handle; otherwise false
        /// </returns>
        public bool CanHandleType(Type queryType)
        {
            return queryType == typeof(T);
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
            return Serialize((T)query);
        }

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public abstract string Serialize(T query);

        #endregion

    }
}
