using LI.SolrClient.Core;
using System;
using System.Collections.Generic;
using LI.SolrClient.Core.DataType;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Nullable field serializer class
    /// </summary>
    public class NullableFieldSerializer : ISolrFieldSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrFieldSerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NullableFieldSerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public NullableFieldSerializer(ISolrFieldSerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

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
            return _serializer.CanHandleType(fieldType) || _serializer.CanHandleType(TypeHelper.GetUnderlyingNullableType(fieldType));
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
            foreach (var i in _serializer.Serialize(value))
                yield return i;
        }

        #endregion


    }
}
