using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Decaf metadata class
    /// </summary>
    public class DecafMetadata
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafMetadata"/> class.
        /// </summary>
        public DecafMetadata()
        {
            DecafDetail = new List<DecafDetail>();
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the outcome.
        /// </summary>
        /// <value>
        /// The outcome.
        /// </value>
        public string Outcome { get; set; }

        /// <summary>
        /// Gets the legal grounds.
        /// </summary>
        /// <value>
        /// The legal grounds.
        /// </value>
        public ICollection<DecafDetail> DecafDetail { get; private set; }

        #endregion
    }
}