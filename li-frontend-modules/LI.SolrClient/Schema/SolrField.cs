using System;
using static System.FormattableString;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr field class
    /// </summary>
    public class SolrField
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrField" /> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="type">The type.</param>
        /// <param name="isMultivalued">if set to <c>true</c> then multivalued field.</param>
        /// <exception cref="ArgumentNullException">name
        /// or
        /// type</exception>
        public SolrField(string name, SolrFieldType type, bool isMultivalued)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));
            if (type == null)
                throw new ArgumentNullException(nameof(type));
            Name = name;
            FieldType = type;
            IsMultivalued = isMultivalued;
            NativeType = SolrFieldTypeMapping.GetNativeType(type.SolrType, isMultivalued);
        }
        
        #endregion

        #region Properties
        
        /// <summary>
        /// Field name
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is required.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is required; otherwise, <c>false</c>.
        /// </value>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is multi valued.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is multi valued; otherwise, <c>false</c>.
        /// </value>
        public bool IsMultivalued { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is indexed.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is indexed; otherwise, <c>false</c>.
        /// </value>
        public bool IsIndexed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is stored.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is stored; otherwise, <c>false</c>.
        /// </value>
        public bool IsStored { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is docValues.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is docValues; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocValues { get; set; }

        /// <summary>
        /// Field type
        /// </summary>
        /// <value>The type.</value>
        public SolrFieldType FieldType { get; private set; }

        /// <summary>
        /// Gets the type of the native.
        /// </summary>
        /// <value>
        /// The type of the native.
        /// </value>
        public Type NativeType { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Creates the field.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="solrFieldType">Type of the solr field.</param>
        /// <param name="isMultivalued">if set to <c>true</c> then multivalued field.</param>
        /// <returns>Returns solr field</returns>
        public static SolrField CreateField(string name, string solrFieldType, bool isMultivalued)
        {
            return new SolrField(name, new SolrFieldType(Invariant($"{name}_type"), solrFieldType), isMultivalued);
        }

        #endregion
    }
}
