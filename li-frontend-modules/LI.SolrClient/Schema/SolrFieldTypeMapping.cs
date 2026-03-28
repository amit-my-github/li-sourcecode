using System;
using System.Collections.Generic;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr field type mapping class
    /// </summary>
    public static class SolrFieldTypeMapping
    {
        #region Member variables

        /// <summary>
        /// The field types
        /// </summary>
        private static readonly IDictionary<string, Tuple<Type, Type>> FieldTypes = new Dictionary<string, Tuple<Type, Type>>
        {
            {SolrBaseFieldType.BoolField, new Tuple<Type, Type>(typeof (bool[]), typeof (bool?))},
            {SolrBaseFieldType.SortableIntField, new Tuple<Type, Type>(typeof (int[]), typeof (int?))},
            {SolrBaseFieldType.IntField, new Tuple<Type, Type>(typeof (int[]), typeof (int?))},
            {SolrBaseFieldType.TrieIntField, new Tuple<Type, Type>(typeof (int[]), typeof (int?))},
            {SolrBaseFieldType.IntPointField, new Tuple<Type, Type>(typeof (int[]), typeof (int?))},
            {SolrBaseFieldType.SortableLongField, new Tuple<Type, Type>(typeof (long[]), typeof (long?))},
            {SolrBaseFieldType.LongField, new Tuple<Type, Type>(typeof (long[]), typeof (long?))},
            {SolrBaseFieldType.TrieLongField, new Tuple<Type, Type>(typeof (long[]), typeof (long?))},
            {SolrBaseFieldType.LongPointField, new Tuple<Type, Type>(typeof (long[]), typeof (long?))},
            {SolrBaseFieldType.SortableFloatField, new Tuple<Type, Type>(typeof (float[]), typeof (float?))},
            {SolrBaseFieldType.FloatField, new Tuple<Type, Type>(typeof (float[]), typeof (float?))},
            {SolrBaseFieldType.TrieFloatField, new Tuple<Type, Type>(typeof (float[]), typeof (float?))},
            {SolrBaseFieldType.FloatPointField, new Tuple<Type, Type>(typeof (float[]), typeof (float?))},
            {SolrBaseFieldType.SortableDoubleField, new Tuple<Type, Type>(typeof (double[]), typeof (double?))},
            {SolrBaseFieldType.DoubleField, new Tuple<Type, Type>(typeof (double[]), typeof (double?))},
            {SolrBaseFieldType.TrieDoubleField, new Tuple<Type, Type>(typeof (double[]), typeof (double?))},
            {SolrBaseFieldType.DoublePointField, new Tuple<Type, Type>(typeof (double[]), typeof (double?))},
            {SolrBaseFieldType.DateField, new Tuple<Type, Type>(typeof (DateTime[]), typeof (DateTime?))},
            {SolrBaseFieldType.TrieDateField, new Tuple<Type, Type>(typeof (DateTime[]), typeof (DateTime?))},
            {SolrBaseFieldType.DatePointField, new Tuple<Type, Type>(typeof (DateTime[]), typeof (DateTime?))}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the type of the mapped.
        /// </summary>
        /// <param name="solrFieldType">Type of the solr field.</param>
        /// <param name="isMultivalued">if set to <c>true</c> if multivalued.</param>
        /// <returns>Returns type of solr field</returns>
        public static Type GetNativeType(string solrFieldType, bool isMultivalued)
        {
            if (FieldTypes.ContainsKey(solrFieldType))
            {
                var type = FieldTypes[solrFieldType];
                return isMultivalued ? type.Item1 : type.Item2;
            }
            return isMultivalued ? typeof(string[]) : typeof(string);
        }

        #endregion
    }
}
