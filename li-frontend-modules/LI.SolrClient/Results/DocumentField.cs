using System;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Document field class
    /// </summary>
    public class DocumentField
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentField"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        public DocumentField(string name, object value)
            :this(name, value, value?.GetType())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentField"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        /// <param name="fieldType">Type of the field.</param>
        /// <exception cref="ArgumentNullException">
        /// name
        /// or
        /// value
        /// or
        /// fieldType
        /// </exception>
        public DocumentField(string name, object value, Type fieldType)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Value = value ?? throw new ArgumentNullException(nameof(value));
            FieldType = fieldType ?? throw new ArgumentNullException(nameof(fieldType));
            IsMultivalued = fieldType.IsArray;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Field name
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; private set; }

        /// <summary>
        /// Field value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public object Value { get; private set; }

        /// <summary>
        /// Field type
        /// </summary>
        /// <value>The type.</value>
        public Type FieldType { get; private set; }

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
        public bool IsMultivalued { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is unique.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is unique; otherwise, <c>false</c>.
        /// </value>
        public bool IsUnique { get; set; }

        /// <summary>
        /// Gets or sets the boost.
        /// </summary>
        /// <value>
        /// The boost.
        /// </value>
        public double? Boost { get; set; }

        /// <summary>
        /// Gets or sets the field update mode ("add" | "set" | "inc") for update document 
        /// </summary>
        /// <value>
        /// The field update mode.
        /// </value>
        public string FieldUpdateMode { get; set; }

        #endregion
    }
}
