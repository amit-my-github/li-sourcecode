using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Decaf data class
    /// </summary>
    public class DecafData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafData"/> class.
        /// </summary>
        public DecafData()
        {
            DecafDetails = new List<DecafDetails>();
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
        /// Gets the decaf details.
        /// </summary>
        /// <value>
        /// The decaf details.
        /// </value>
        public ICollection<DecafDetails> DecafDetails { get; private set; }

        #endregion
    }
}
