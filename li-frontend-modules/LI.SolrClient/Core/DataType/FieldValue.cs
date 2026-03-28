namespace LI.SolrClient.Core.DataType
{
    /// <summary>
    /// Field value class
    /// </summary>
    public class FieldValue
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldValue"/> class.
        /// </summary>
        /// <param name="value">The value.</param>
        public FieldValue(string value)
            :this(value, true)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldValue"/> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="quoted">if set to <c>true</c> [quoted].</param>
        public FieldValue(string value, bool quoted)
        {
            Value = value;
            Quoted = quoted;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this <see cref="FieldValue"/> is quoted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        public bool Quoted { get; private set; }

        /// <summary>
        /// Gets the factor.
        /// </summary>
        /// <value>
        /// The factor.
        /// </value>
        public double? Factor { get; set; }

        /// <summary>
        /// Gets or sets the type of the escape.
        /// </summary>
        /// <value>
        /// The type of the escape.
        /// </value>
        public SpecialCharacterEscapeType? EscapeType { get; set; }

        #endregion
    }
}
