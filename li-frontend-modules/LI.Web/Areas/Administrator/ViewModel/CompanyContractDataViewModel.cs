namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company contract data view model class
    /// </summary>
    public class CompanyContractDataViewModel
    {
        /// <summary>
        /// Gets or sets the contract start date.
        /// </summary>
        /// <value>
        /// The contract start date.
        /// </value>
        public string ContractStartDate { get; set; }

        /// <summary>
        /// Gets or sets the contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public string ContractEndDate { get; set; }

        /// <summary>
        /// Gets or sets the contract start date label.
        /// </summary>
        /// <value>
        /// The contract start date label.
        /// </value>
        public string ContractStartDateLabel { get; set; }

        /// <summary>
        /// Gets or sets the contract end date label.
        /// </summary>
        /// <value>
        /// The contract end date label.
        /// </value>
        public string ContractEndDateLabel { get; set; }
    }
}