using LI.SolrClient.Core.DataType;
using System.Collections.Generic;

namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr multiple value field query class
    /// </summary>
    public class SolrMultipleValueFieldQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleValueFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="values">The values.</param>
        public SolrMultipleValueFieldQuery(string fieldName, IEnumerable<string> values)
        {
            FieldName = fieldName;
            FieldValues = values;
            Quoted = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleValueFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="values">The values.</param>
        public SolrMultipleValueFieldQuery(string fieldName, IEnumerable<FieldValue> values)
        {
            FieldName = fieldName;
            FieldValueObjects = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleValueFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="values">The values.</param>
        public SolrMultipleValueFieldQuery(string fieldName, IEnumerable<ISolrQuery> values)
        {
            FieldName = fieldName;
            Queries = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleValueFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="values">The values.</param>
        public SolrMultipleValueFieldQuery(string fieldName, params string[] values) : this(fieldName, (IEnumerable<string>)values) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleValueFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="values">The values.</param>
        public SolrMultipleValueFieldQuery(string fieldName, params FieldValue[] values) : this(fieldName, (IEnumerable<FieldValue>)values) { }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName { get; private set; }
        
        /// <summary>
        /// Gets the field values.
        /// </summary>
        /// <value>
        /// The field values.
        /// </value>
        public IEnumerable<string> FieldValues { get; private set; }

        /// <summary>
        /// Gets or sets the field value objects.
        /// </summary>
        /// <value>
        /// The field value objects.
        /// </value>
        public IEnumerable<FieldValue> FieldValueObjects { get; private set; }

        /// <summary>
        /// Gets the queries.
        /// </summary>
        /// <value>
        /// The queries.
        /// </value>
        public IEnumerable<ISolrQuery> Queries { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether query <see cref="SolrFieldQuery"/> is quoted. Default true.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        public bool Quoted { get; set; }

        /// <summary>
        /// Gets the operator.
        /// </summary>
        /// <value>
        /// The operator.
        /// </value>
        public string Operator { get; set; }
        
        #endregion
    }
}
