using System.Globalization;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Query field class
    /// </summary>
    public class QueryField
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryField"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public QueryField(string name)
            : this(name, null)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryField"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="boost">The boost.</param>
        public QueryField(string name, double? boost)
        {
            Name = name;
            Boost = boost;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the boost.
        /// </summary>
        /// <value>
        /// The boost.
        /// </value>
        public double? Boost { get; private set; }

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
            return Boost.HasValue && Boost.Value > 0 ? string.Format(CultureInfo.InvariantCulture, "{0}^{1}", Name, Boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat)) : Name;
        }

        #endregion
    }
}
