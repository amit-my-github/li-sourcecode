using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Query parameter v2 class
    /// </summary>
    public class QueryParameterV2
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryParameterV2"/> class.
        /// </summary>
        public QueryParameterV2()
        {
            Languages = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        
        /// <summary>
        /// The value
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the function.
        /// </summary>
        /// <value>
        /// The function.
        /// </value>
        public string Function { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether escape value or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if escape; otherwise, <c>false</c>.
        /// </value>
        public bool Escape { get; set; }

        /// <summary>
        /// Gets or sets the languages.
        /// </summary>
        /// <value>
        /// The languages.
        /// </value>
        public ICollection<string> Languages { get; private set; }

        #endregion
    }
}
