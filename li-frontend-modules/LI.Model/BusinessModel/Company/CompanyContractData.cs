using System;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company contract data class
    /// </summary>
    public class CompanyContractData
    {
        /// <summary>
        /// Gets or sets the contract start date.
        /// </summary>
        /// <value>
        /// The contract start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public DateTime? EndDate { get; set; }
    }
}
