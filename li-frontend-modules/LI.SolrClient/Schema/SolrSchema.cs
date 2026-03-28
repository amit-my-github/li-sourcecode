using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr schema class
    /// </summary>
    public class SolrSchema
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrSchema"/> class.
        /// </summary>
        public SolrSchema()
        {
            SolrFieldTypes = new List<SolrFieldType>();
            SolrFields = new List<SolrField>();
            SolrDynamicFields = new List<SolrField>();
            SolrCopyFields = new List<SolrCopyField>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the unique key.
        /// </summary>
        /// <value>
        /// The unique key.
        /// </value>
        public string UniqueKey { get; set; }

        /// <summary>
        /// Gets or sets the default operator.
        /// </summary>
        /// <value>
        /// The default operator.
        /// </value>
        public string DefaultOperator { get; set; }

        /// <summary>
        /// Gets or sets the default search field.
        /// </summary>
        /// <value>
        /// The default search field.
        /// </value>
        public string DefaultSearchField { get; set; }

        /// <summary>
        /// Gets or sets the solr field types.
        /// </summary>
        /// <value>
        /// The solr field types.
        /// </value>
        public ICollection<SolrFieldType> SolrFieldTypes { get; }

        /// <summary>
        /// Gets or sets the solr fields.
        /// </summary>
        /// <value>
        /// The solr fields.
        /// </value>
        public ICollection<SolrField> SolrFields { get; }

        /// <summary>
        /// Gets or sets the solr dynamic fields.
        /// </summary>
        /// <value>
        /// The solr dynamic fields.
        /// </value>
        public ICollection<SolrField> SolrDynamicFields { get; }

        /// <summary>
        /// Gets or sets the solr copy fields.
        /// </summary>
        /// <value>
        /// The solr copy fields.
        /// </value>
        public ICollection<SolrCopyField> SolrCopyFields { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Finds the solr field by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns solr field</returns>
        public SolrField FindSolrFieldByName(string name)
        {
            foreach (var field in SolrFields)
            {
                if (string.Equals(field.Name, name, StringComparison.Ordinal))
                    return field;
            }

            foreach (var field in SolrDynamicFields)
            {
                var matchPattern = "^" + field.Name.Replace("*", ".*") + "$";
                if (Regex.IsMatch(name, matchPattern, RegexOptions.None, TimeSpan.FromSeconds(60)))
                    return field;
            }
            return null;
        }

        /// <summary>
        /// Finds the solr field type by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns solr field type</returns>
        public SolrFieldType FindSolrFieldTypeByName(string name)
        {
            return SolrFieldTypes.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.Ordinal));
        }

        /// <summary>
        /// Adds the custom fields.
        /// </summary>
        /// <param name="fields">The fields.</param>
        public void AddCustomFields(ICollection<SolrField> fields)
        {
            if (fields != null && fields.Count > 0)
            {
                foreach (var field in fields)
                {
                    if (FindSolrFieldByName(field.Name) == null)
                    {
                        SolrFields.Add(field);
                        if (FindSolrFieldTypeByName(field.FieldType.Name) == null)
                        {
                            SolrFieldTypes.Add(field.FieldType);
                        }
                    }
                }
            }
        }

        #endregion

    }
}
