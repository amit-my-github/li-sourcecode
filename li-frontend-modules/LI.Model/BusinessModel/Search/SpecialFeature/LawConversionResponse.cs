using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion response class
    /// </summary>
    public class LawConversionResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionResponse"/> class.
        /// </summary>
        public LawConversionResponse()
        {
            LawConversions = new List<LawConversion>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the law conversion text.
        /// </summary>
        /// <value>
        /// The law conversion text.
        /// </value>
        public string LawConversionText { get; set; }

        /// <summary>
        /// Gets or sets the law conversions.
        /// </summary>
        /// <value>
        /// The law conversions.
        /// </value>
        public ICollection<LawConversion> LawConversions { get; private set; }

        /// <summary>
        /// Gets or sets the to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        public string ToLawName { get; set; }

        #endregion
    }
}
