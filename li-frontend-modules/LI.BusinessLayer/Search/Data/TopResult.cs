using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Top result class
    /// </summary>
    public class TopResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopResult"/> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <exception cref="ArgumentNullException">value</exception>
        public TopResult(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(nameof(value));
            }
            SetValue(value);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified document is match.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Returns true if top result match with document; otherwise false.</returns>
        public bool IsMatch(SolrDocument document)
        {
            if (string.IsNullOrWhiteSpace(Field) || string.IsNullOrWhiteSpace(Value) || document == null)
            {
                return false;
            }
            var field = document.Find(Field);
            return field != null && (field.IsMultivalued ? ((IEnumerable<object>)field.Value).Any(item => string.Equals(item.ToString(), Value, StringComparison.OrdinalIgnoreCase)) : string.Equals(Value, field.Value.ToString(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        private void SetValue(string value)
        {
            var index = value.IndexOf(":", StringComparison.Ordinal);
            if (index == -1) return;
            Field = value.Substring(0, index);
            Value = value.Substring(index + 1);
        }

        #endregion
    }
}
