using LI.SolrClient.Core.DataType;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Formattable field serializer class
    /// </summary>
    public class FormattableFieldSerializer : ISolrFieldSerializer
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
            return typeof(IFormattable).IsAssignableFrom(fieldType);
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
            var v = (IFormattable)value;
            yield return new PropertyField
            {
                FieldValue = v.ToString(null, CultureInfo.InvariantCulture)
            };
        }

        #endregion

    }
}
