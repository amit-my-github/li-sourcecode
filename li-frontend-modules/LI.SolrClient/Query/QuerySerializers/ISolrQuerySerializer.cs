using System;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Interface for the solr query serializer.
    /// </summary>
    public interface ISolrQuerySerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified query type.
        /// </summary>
        /// <param name="queryType">Type of the query.</param>
        /// <returns>Returns true if handle; otherwise false</returns>
        bool CanHandleType(Type queryType);

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        string Serialize(object query);

        #endregion
    }
}
