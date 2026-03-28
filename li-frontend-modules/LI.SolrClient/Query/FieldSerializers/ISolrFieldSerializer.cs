using LI.SolrClient.Core.DataType;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Interface for the solr field serializer.
    /// </summary>
    public interface ISolrFieldSerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified fieldType.
        /// </summary>
        /// <param name="fieldType">The field type.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool CanHandleType(Type fieldType);

        /// <summary>
        /// Serializes the specified object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns serialized string</returns>
        IEnumerable<PropertyField> Serialize(object value);

        #endregion
    }
}
