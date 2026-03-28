using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using System;
using System.Collections;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Collection field serializer class
    /// </summary>
    public class CollectionFieldSerializer : ISolrFieldSerializer
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrFieldSerializer _valueSerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionFieldSerializer"/> class.
        /// </summary>
        /// <param name="valueSerializer">The value serializer.</param>
        public CollectionFieldSerializer(ISolrFieldSerializer valueSerializer)
        {
            _valueSerializer = valueSerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether this instance can handle the specified fieldType.
        /// </summary>
        /// <param name="fieldType">The field type.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool CanHandleType(Type fieldType)
        {
            return fieldType != typeof(string) &&
                   typeof(IEnumerable).IsAssignableFrom(fieldType) &&
                   !typeof(IDictionary).IsAssignableFrom(fieldType) &&
                   !TypeHelper.IsGenericAssignableFrom(typeof(IDictionary<,>), fieldType);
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
            foreach (var o in (IEnumerable)value)
            {
                var e = _valueSerializer.Serialize(o);
                if (e == null)
                    yield return new PropertyField();
                else
                    foreach (var n in e)
                        yield return n;
            }
        }

        #endregion
        
    }
}
