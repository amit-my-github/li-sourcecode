using System;
using System.Globalization;

namespace LI.SolrClient.Core.DataType
{
    /// <summary>
    /// Solr date struct
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes")]
    public struct SolrDate
    {
        #region Member variables

        /// <summary>
        /// The value
        /// </summary>
        private readonly DateTime _value;

        /// <summary>
        /// The is universal time
        /// </summary>
        private readonly bool _isUniversalTime;

        private const string DateFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrDate"/> struct.
        /// </summary>
        /// <param name="value">The value.</param>
        public SolrDate(DateTime value)
        {
            _value = value;
            _isUniversalTime = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrDate"/> struct.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="isUniversalTime">if set to <c>true</c> [is universal time].</param>
        public SolrDate(DateTime value, bool isUniversalTime)
        {
            _value = value;
            _isUniversalTime = isUniversalTime;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public DateTime Value { get { return _value; } }

        /// <summary>
        /// Gets a value indicating whether this instance is universal time.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is universal time; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversalTime { get { return _isUniversalTime; } }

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
            return IsUniversalTime ? Value.ToString(DateFormat, CultureInfo.InvariantCulture) : Value.ToUniversalTime().ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
