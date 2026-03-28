using LI.SolrClient.Core.DataType;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Bool field serializer class
    /// </summary>
    public class BoolFieldSerializer : BaseFieldSerializer<bool>
    {
        #region Methods

        /// <summary>
        /// Parses the specified object.
        /// </summary>
        /// <param name="value">if set to <c>true</c> [value].</param>
        /// <returns>Return parsed string</returns>
        public override IEnumerable<PropertyField> Parse(bool value)
        {
            yield return new PropertyField
            {
                FieldValue = value.ToString().ToLowerInvariant()
            };
        }

        #endregion
        
    }
}
