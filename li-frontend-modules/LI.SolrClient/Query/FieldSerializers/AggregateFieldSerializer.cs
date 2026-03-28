using LI.SolrClient.Core.DataType;
using LI.SolrClient.Exceptions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Aggregate field serializer class
    /// </summary>
    public class AggregateFieldSerializer : ISolrFieldSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializers
        /// </summary>
        private readonly IEnumerable<ISolrFieldSerializer> _serializers;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateFieldSerializer"/> class.
        /// </summary>
        /// <param name="serializers">The serializers.</param>
        public AggregateFieldSerializer(IEnumerable<ISolrFieldSerializer> serializers)
        {
            _serializers = serializers;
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
            return _serializers.Any(s => s.CanHandleType(fieldType));
        }

        /// <summary>
        /// Serializes the specified object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialized string
        /// </returns>
        /// <exception cref="SolrClientException"></exception>
        public IEnumerable<PropertyField> Serialize(object value)
        {
            if (value == null)
                return new List<PropertyField>();
            var type = value.GetType();
            foreach (var s in _serializers)
                if (s.CanHandleType(type))
                    return s.Serialize(value);
            throw new SolrClientException(string.Format(CultureInfo.InvariantCulture, "Couldn't serialize type '{0}'", type));
        }

        #endregion
        
    }
}
