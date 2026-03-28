using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Extensions
{
    /// <summary>
    /// Solr document extensions class
    /// </summary>
    public static class SolrDocumentExtensions
    {
        #region Methods

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T">Value type</typeparam>
        /// <param name="document">The document.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        /// <exception cref="ArgumentNullException">fieldName</exception>
        /// <exception cref="InvalidCastException">Not nullable type casting not supported
        /// or
        /// Invalid casting type</exception>
        public static T GetValue<T>(this SolrDocument document, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                throw new ArgumentNullException(nameof(fieldName));
            }
            if (!Core.TypeHelper.IsNullSupportedByType(typeof(T)))
            {
                throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "{0} type casting not supported. Type must support null value. Field={1}", typeof(T).FullName, fieldName));
            }
            if (document != null && document.Fields != null)
            {
                var field = document.Fields.FirstOrDefault(f => string.Equals(fieldName, f.Name, StringComparison.OrdinalIgnoreCase));
                if (field != null)
                {
                    return field.FieldType != typeof(T) && !(Core.TypeHelper.IsNullableType(typeof(T)) && Core.TypeHelper.GetUnderlyingNullableType(typeof(T)) == field.FieldType)
                        ? throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "Invalid casting type for {0} field. Use {1} type for casting.", field.Name, field.FieldType.FullName))
                        : (T)field.Value;
                }
            }
            return default;
        }

        /// <summary>
        /// Determines whether the specified field name has field.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns true if field exist; otherwise false
        /// </returns>
        public static bool HasField(this SolrDocument document, string fieldName)
        {
            return document.Find(fieldName) != null;
        }

        /// <summary>
        /// Finds the specified field.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>Returns field</returns>
        public static DocumentField Find(this SolrDocument document, string fieldName)
        {
            return document?.Fields?.FirstOrDefault(field => string.Equals(fieldName, field.Name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Finds the specified field.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="document">The document.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="value">The value.</param>
        /// <returns>Returns field</returns>
        public static DocumentField Find<T>(this SolrDocument document, string fieldName, T value)
        {
            return document?.Fields?.FirstOrDefault(field => string.Equals(fieldName, field.Name, StringComparison.OrdinalIgnoreCase) && field.Value != null && IsMatchObject(field, value));
        }

        /// <summary>
        /// Finds the specified documents.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="documents">The documents.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="value">The value.</param>
        /// <returns>Return document which match criteria</returns>
        public static IList<SolrDocument> Find<T>(this IList<SolrDocument> documents, string fieldName, T value)
        {
            return documents?.Where(doc => doc.Fields != null && doc.Fields.Any(field => string.Equals(field.Name, fieldName, StringComparison.OrdinalIgnoreCase) && field.Value != null && IsMatchObject(field, value))).Select(doc => doc).ToList();
        }

        /// <summary>
        /// Converts to dictionary.
        /// </summary>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <param name="documents">The documents.</param>
        /// <param name="keyFieldName">Name of the key field.</param>
        /// <returns>
        /// Returns dictionary
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Deprecated in new version of .NET")]
        public static IDictionary<TKey, IList<SolrDocument>> ConvertToDictionaryNullable<TKey>(this IList<SolrDocument> documents, string keyFieldName) where TKey : struct
        {
            var data = new Dictionary<TKey, IList<SolrDocument>>();
            if (documents != null && !string.IsNullOrWhiteSpace(keyFieldName))
            {
                foreach (var document in documents)
                {
                    var value = document.GetValue<TKey?>(keyFieldName);
                    if (value.HasValue && value is TKey)
                    {
                        if (!data.ContainsKey(value.Value))
                        {
                            data.Add(value.Value, new List<SolrDocument> { document });
                        }
                        else
                        {
                            data[value.Value].Add(document);
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Converts to dictionary.
        /// </summary>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <param name="documents">The documents.</param>
        /// <param name="keyFieldName">Name of the key field.</param>
        /// <returns>
        /// Returns dictionary
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Deprecated in new version of .NET")]
        public static IDictionary<TKey, IList<SolrDocument>> ConvertToDictionary<TKey>(this IList<SolrDocument> documents, string keyFieldName) where TKey : class
        {
            var data = new Dictionary<TKey, IList<SolrDocument>>();
            if (documents != null && !string.IsNullOrWhiteSpace(keyFieldName))
            {
                foreach (var document in documents)
                {

                    var value = document.GetValue<TKey>(keyFieldName);
                    if (value != null)
                    {
                        if (!data.ContainsKey(value))
                        {
                            data.Add(value, new List<SolrDocument> { document });
                        }
                        else
                        {
                            data[value].Add(document);
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Converts to dictionary multivalued.
        /// </summary>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <param name="documents">The documents.</param>
        /// <param name="keyFieldName">Name of the key field.</param>
        /// <returns>
        /// Returns dictionary
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Deprecated in new version of .NET")]
        public static IDictionary<TKey, IList<SolrDocument>> ConvertToDictionaryMultivalued<TKey>(this IList<SolrDocument> documents, string keyFieldName)
        {
            var data = new Dictionary<TKey, IList<SolrDocument>>();
            if (documents != null && !string.IsNullOrWhiteSpace(keyFieldName))
            {
                foreach (var document in documents)
                {
                    var values = document.GetValue<TKey[]>(keyFieldName);
                    if (values != null)
                    {
                        foreach (var value in values)
                        {
                            if (!data.ContainsKey(value))
                            {
                                data.Add(value, new List<SolrDocument> { document });
                            }
                            else
                            {
                                data[value].Add(document);
                            }
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Determines whether object match specified field's value.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        /// <returns>Returns true if match; otherwise false</returns>
        private static bool IsMatchObject<T>(DocumentField field, T value)
        {
            return field.FieldType.IsArray && (field.FieldType == typeof(string[]) || field.FieldType == typeof(int[]) || field.FieldType == typeof(double[]) || field.FieldType == typeof(float[]) || field.FieldType == typeof(DateTime[]))
                ? ((IEnumerable<T>)field.Value).Any(item => Equals(item, value))
                : (field.FieldType == typeof(T) || (Core.TypeHelper.IsNullableType(field.FieldType) && Core.TypeHelper.GetUnderlyingNullableType(field.FieldType) == typeof(T))) && Equals((T)field.Value, value);
        }

        #endregion
    }
}
