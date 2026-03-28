using System;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Publication access detail class
    /// </summary>
    public class PublicationAccessDetail
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the publisher contract.
        /// </summary>
        /// <value>
        /// The publisher contract.
        /// </value>
        public string PublisherContract { get; set; }

        /// <summary>
        /// Gets or sets the name of the publication title.
        /// </summary>
        /// <value>
        /// The name of the publication title.
        /// </value>
        public string PublicationTitleName { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the contract.
        /// </summary>
        /// <value>
        /// The contract.
        /// </value>
        public string Contract { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the access.
        /// </summary>
        /// <value>
        /// The access.
        /// </value>
        public string Access { get; set; }

        /// <summary>
        /// Gets or sets the publisher contract end date.
        /// </summary>
        /// <value>
        /// The publisher contract end date.
        /// </value>
        public DateTime? PublisherContractEndDate { get; set; } 

        #endregion
    }
}
