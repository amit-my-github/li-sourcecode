using System.Collections.Generic;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Law conversion response class
    /// </summary>
    public class LawConversionResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionResponse"/> class.
        /// </summary>
        public LawConversionResponse()
        {
            LawConversions = new List<LawConversion>();
        }

        #region Properties

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <value>
        /// The law conversions.
        /// </value>
        public ICollection<LawConversion> LawConversions { get; private set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

        #endregion
    }
}