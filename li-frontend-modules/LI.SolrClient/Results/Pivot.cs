using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Pivot class
    /// </summary>
    public class Pivot
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Pivot"/> class.
        /// </summary>
        public Pivot()
        {
            HasChildPivots = false;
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
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the child pivots.
        /// </summary>
        /// <value>
        /// The child pivots.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<Pivot> ChildPivots { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has child pivots.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has child pivots; otherwise, <c>false</c>.
        /// </value>
        public bool HasChildPivots { get; set; }

        #endregion
    }
}
