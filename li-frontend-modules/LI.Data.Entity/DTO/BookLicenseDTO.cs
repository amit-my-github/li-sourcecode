using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Book license dto class
    /// </summary>
    /// <seealso cref="BookLicense" />
    [Serializable]
    public class BookLicenseDTO : BookLicense
    {
        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the purchased date.
        /// </summary>
        /// <value>
        /// The purchased date.
        /// </value>
        public DateTime PurchasedDate { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is exclude.
        /// </summary>
        /// <value>
        ///  true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }
    }
}
