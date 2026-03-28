using LI.SolrClient.Core.DataType;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Query.FieldSerializers
{
    /// <summary>
    /// Date time field serializer class
    /// </summary>
    public class DateTimeFieldSerializer : BaseFieldSerializer<DateTime>
    {
        #region Methods

        /// <summary>
        /// Parses the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return parsed solr date format</returns>
        public override IEnumerable<PropertyField> Parse(DateTime value)
        {
            yield return new PropertyField
            {
                FieldValue = SerializeDate(value),
            };
        }

        /// <summary>
        /// Serializes the date.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialize date
        /// </returns>
        private static string SerializeDate(DateTime value)
        {
            return new SolrDate(value).ToString();
        }

        #endregion

    }
}
