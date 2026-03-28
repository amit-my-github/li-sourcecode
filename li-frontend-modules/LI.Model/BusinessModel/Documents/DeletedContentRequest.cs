using System;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Search deleted document request class
    /// </summary>
    public class DeletedContentRequest
    {
        #region Properties
        
        /// <summary>
        /// Start position. Default value: 0. Value must be greater than or equals to 0.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Rows. Default value: 20. Value must be less than or equal to 1000.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int Rows { get; set; }

        /// <summary>
        /// Gets or sets from date.
        /// </summary>
        /// <value>
        /// From date.
        /// </value>
        public DateTime FromDate { get; set; }

        /// <summary>
        /// Converts to date.
        /// </summary>
        /// <value>
        /// To date.
        /// </value>
        public DateTime ToDate { get; set; }

        #endregion
    }
}