using System.Globalization;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Sort order class
    /// </summary>
    public class SortOrder
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SortOrder"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        public SortOrder(string fieldName)
            : this(fieldName, SortingDirection.Asc)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SortOrder"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="order">The order.</param>
        public SortOrder(string fieldName, SortingDirection order)
        {
            FieldName = fieldName;
            Order = order;
        }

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
        /// Gets the order.
        /// </summary>
        /// <value>
        /// The order.
        /// </value>
        public SortingDirection Order { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Returns a <see cref="string" /> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.CurrentCulture, "{0} {1}", FieldName, Order.ToString().ToLower(CultureInfo.CurrentCulture));
        }

        #endregion
    }
}
