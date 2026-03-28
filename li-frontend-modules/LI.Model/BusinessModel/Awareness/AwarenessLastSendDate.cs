using System;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness last send date class
    /// </summary>
    public class AwarenessLastSendDate
    {
        #region Properties

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the last send date.
        /// </summary>
        /// <value>
        /// The last send date.
        /// </value>
        public DateTime LastSendDate { get; set; }

        #endregion
    }
}