using LI.SolrClient.Core.DataType;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Default field serializer class
    /// </summary>
    public class DefaultFieldSerializer : ISolrFieldSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly AggregateFieldSerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultFieldSerializer"/> class.
        /// </summary>
        public DefaultFieldSerializer()
        {
            _serializer = new AggregateFieldSerializer(new ISolrFieldSerializer[] {
                new CollectionFieldSerializer(this),
                new NullableFieldSerializer(new BoolFieldSerializer()),
                new NullableFieldSerializer(new SolrDateFieldSerializer()),
                new NullableFieldSerializer(new DateTimeFieldSerializer()),
                new FormattableFieldSerializer(), 
                new TypeConvertingFieldSerializer()
            });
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
            return _serializer.CanHandleType(fieldType);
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
            return _serializer.Serialize(value);
        }

        #endregion

    }
}
