using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Raw filter class
    /// </summary>
    public class RawFilter
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RawFilter" /> class.
        /// </summary>
        /// <param name="field">The field.</param>
        public RawFilter(string field)
        {
            Field = field;
            Values = new List<string>();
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
        /// Gets the values.
        /// </summary>
        /// <value>
        /// The values.
        /// </value>
        public ICollection<string> Values { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is negative.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is negative; otherwise, <c>false</c>.
        /// </value>
        public bool IsNegative { get; set; }

        #endregion
    }
}
