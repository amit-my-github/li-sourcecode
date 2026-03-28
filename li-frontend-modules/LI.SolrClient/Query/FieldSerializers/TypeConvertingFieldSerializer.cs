using LI.SolrClient.Core.DataType;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Type converting field serializer class
    /// </summary>
    public class TypeConvertingFieldSerializer : ISolrFieldSerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified fieldType.
        /// </summary>
        /// <param name="fieldType">The field type.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool CanHandleType(Type fieldType)
        {
            var converter = TypeDescriptor.GetConverter(fieldType);
            return converter.CanConvertTo(typeof(string));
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
            if (value == null)
                yield break;
            var converter = TypeDescriptor.GetConverter(value.GetType());
            yield return new PropertyField
            {
                FieldValue = converter.ConvertToInvariantString(value)
            };
        }

        #endregion
    }
}
