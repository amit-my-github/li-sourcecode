using System;
using System.Collections.Generic;
using LI.SolrClient.Core.DataType;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Base field serializer class
    /// </summary>
    /// <typeparam name="T">Field type</typeparam>
    public abstract class BaseFieldSerializer<T> : ISolrFieldSerializer
    {
        #region Methods

        /// <summary>
        /// Parses the specified object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return parsed result</returns>
        public abstract IEnumerable<PropertyField> Parse(T value);

        /// <summary>
        /// Determines whether this instance [can handle type] the specified fieldType.
        /// </summary>
        /// <param name="fieldType">The field type.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool CanHandleType(Type fieldType)
        {
            return fieldType == typeof(T);
        }

        /// <summary>
        /// Serializes the specified object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialized string
        /// </returns>
        public IEnumerable<PropertyField> Serialize(object value)
        {
            return Parse((T)value);
        }

        #endregion
        
    }
}
