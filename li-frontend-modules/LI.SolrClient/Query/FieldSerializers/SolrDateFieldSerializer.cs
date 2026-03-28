using LI.SolrClient.Core.DataType;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Solr date field serializer class
    /// </summary>
    public class SolrDateFieldSerializer : BaseFieldSerializer<SolrDate>
    {
        #region Methods

        /// <summary>
        /// Parses the specified object.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return parsed solr date format</returns>
        public override IEnumerable<PropertyField> Parse(SolrDate value)
        {
            yield return new PropertyField
            {
                FieldValue = value.ToString(),
            };
        }

        #endregion
    }
}
