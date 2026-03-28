using System;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Publication title contract period class
    /// </summary>
    public class PublicationTitleContractPeriod
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the contract start date.
        /// </summary>
        /// <value>
        /// The contract start date.
        /// </value>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public DateTime? EndDate { get; set; }

        #endregion
    }
}
